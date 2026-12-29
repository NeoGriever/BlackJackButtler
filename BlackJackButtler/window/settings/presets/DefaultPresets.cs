using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private const string StandardMessagePresetName = "Old Style";
    private const string FastMessagePresetName = "Fast Message Preset";
    private const string QuickPlayPresetName = "QuickPlay";
    private bool HasPreset(string name) =>
        _config.Presets.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    private bool HasAllDefaultPresets() =>
        HasPreset(StandardMessagePresetName) && HasPreset(FastMessagePresetName) && HasPreset(QuickPlayPresetName);

    internal void InitializePresets(bool fresh)
    {
        CreateMissingDefaultPresets();
        EnsureTripleDownPartsInDefaultPresets();
        if (fresh) ApplyPreset(_config.Presets.First(p => p.Name == FastMessagePresetName));
    }

    private void CreateMissingDefaultPresets()
    {
        if (HasAllDefaultPresets()) return;
        foreach (var name in new[] { FastMessagePresetName, QuickPlayPresetName, StandardMessagePresetName })
        {
            if (HasPreset(name)) continue;
            var preset = NewStyle(name);
            preset.SortOrder = _config.Presets.Select(p => p.SortOrder).DefaultIfEmpty(-1).Max() + 1;
            _config.Presets.Add(preset);
        }
        _config.PresetsMigrated = true;
        PresetStorage.Save(_config.Presets);
        _save();
    }

    private static PresetEntry NewStyle(string name)
    {
        JObject snapshot;
        if (name == StandardMessagePresetName)
        {
            snapshot = JObject.FromObject(new
            {
                CommandGroups = DefaultsManager.GetDefaultCommands(),
                MessageBatches = DefaultsManager.GetDefaultMessages(),
                UserRegexes = DefaultsManager.GetDefaultRegex()
            });
        }
        else
        {
            var resource = name == FastMessagePresetName ? "FastMessagePreset" : "QuickPlayPreset";
            using var stream = typeof(BlackJackButtlerWindow).Assembly
                .GetManifestResourceStream($"BlackJackButtler.{resource}.json")!;
            using var reader = new StreamReader(stream);
            snapshot = (JObject)JArray.Parse(reader.ReadToEnd())[0]["Snapshot"]!;
        }

        return new PresetEntry
        {
            Name = name, PresetId = Guid.NewGuid().ToString("N"),
            ApplySettings = false, ApplySettingsGeneral = false, ApplySettingsAutomation = false,
            ApplySettingsRules = false, ApplySettingsBetting = false, ApplySettingsTimeDelay = false,
            ApplySettingsMessageSettings = false, ApplySettingsVisual = false,
            ApplyStandardCommands = true, ApplyOwnButtons = true, ApplyRegexes = true,
            ApplyMessagesDefault = true, ApplyMessagesCustom = true,
            CommandsCheckboxMigrated = true, SettingsCategoryMigrated = true, MessagesCategoryMigrated = true,
            SnapshotJson = snapshot.ToString(Formatting.None)
        };
    }

    private void EnsureTripleDownPartsInDefaultPresets()
    {
        var defaults = new Configuration
        {
            CommandGroups = DefaultsManager.GetDefaultCommands(),
            MessageBatches = DefaultsManager.GetDefaultMessages(),
            UserRegexes = DefaultsManager.GetDefaultRegex(),
        };

        var commandNames = TripleDownStateSupport.PresetCommandNames;
        var messageNames = TripleDownStateSupport.PresetMessageNames;
        var changed = false;

        foreach (var preset in _config.Presets.Where(
            p =>
                         p.Name.Equals(StandardMessagePresetName, StringComparison.OrdinalIgnoreCase)
                         || p.Name.Equals(QuickPlayPresetName, StringComparison.OrdinalIgnoreCase)
                         || p.Name.Equals(FastMessagePresetName, StringComparison.OrdinalIgnoreCase)
        ))
        {
            Configuration snapshot;
            try
            {
                snapshot = JsonConvert.DeserializeObject<Configuration>(preset.SnapshotJson) ?? new Configuration();
            }
            catch
            {
                continue;
            }

            var presetChanged = false;
            foreach (var name in commandNames)
            {
                if (snapshot.CommandGroups.Any(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) continue;
                var source = defaults.CommandGroups.FirstOrDefault(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (source == null) continue;
                snapshot.CommandGroups.Add(TripleDownStateSupport.Clone(source));
                presetChanged = true;
            }

            foreach (var name in messageNames)
            {
                if (snapshot.MessageBatches.Any(b => b.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) continue;
                var source = defaults.MessageBatches.FirstOrDefault(b => b.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (source == null) continue;
                snapshot.MessageBatches.Add(TripleDownStateSupport.Clone(source));
                presetChanged = true;
            }

            if (!snapshot.UserRegexes.Any(r => r.Name.Equals("Triple Down", StringComparison.OrdinalIgnoreCase)))
            {
                var source = defaults.UserRegexes.FirstOrDefault(r => r.Name.Equals("Triple Down", StringComparison.OrdinalIgnoreCase));
                if (source != null)
                {
                    snapshot.UserRegexes.Add(TripleDownStateSupport.Clone(source));
                    presetChanged = true;
                }
            }

            if (!presetChanged) continue;
            var updated = JObject.FromObject(snapshot);
            updated.Remove(nameof(Configuration.Tutorial));
            preset.SnapshotJson = updated.ToString(Formatting.None);
            preset.UpdatedAt = DateTime.UtcNow;
            changed = true;
        }

        if (!changed) return;
        PresetStorage.Save(_config.Presets);
        _save();
    }
}
