using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackJackButtler;

public static class PresetStorage
{
    private static string _presetsPath = "";
    private static string _configDir = "";

    public static void Initialize(string configDir)
    {
        _configDir = configDir;
        _presetsPath = Path.Combine(configDir, "presets.json");
    }

    public static bool LegacyBetting { get; private set; }
    internal static readonly string[] BetFields =
        ["MinBet", "MaxBet", "ShortBetFormat", "VipBetTiers", "BetLimitEntries", "BetLimitEntriesMigrated"];

    // Compare the user's saved limits, ignoring built-in examples, display names and formatting.
    private static JToken? BetValues(JObject snapshot)
    {
        var entries = snapshot["BetLimitEntries"] as JArray;
        if (entries is not { Count: > 0 } && snapshot["MinBet"] == null && snapshot["MaxBet"] == null)
            return null;
        return JToken.FromObject(new
        {
            Minimum = snapshot["MinBet"], Maximum = snapshot["MaxBet"],
            Limits = entries?.OfType<JObject>().Select(e => new
            {
                Kind = e["Kind"], Level = e["VipLevel"], Active = e["Active"], Amount = e["Amount"]
            }),
            Tiers = entries is { Count: > 0 } ? null : snapshot["VipBetTiers"]?.OfType<JObject>().Select(t => t["MaxBet"])
        });
    }

    internal static void UpgradeDrawLogicUnits(JObject data)
    {
        if (data[nameof(Configuration.DrawLogicUsesYalms)]?.Value<bool>() == true) return;
        foreach (var key in new[] { nameof(Configuration.DrawLogicOffsetX), nameof(Configuration.DrawLogicOffsetY),
                     nameof(Configuration.DrawLogicOffsetZ), nameof(Configuration.DrawLogicHandSpacing) })
        {
            if (data[key] is not { Type: JTokenType.Float or JTokenType.Integer } value) continue;
            data[key] = value.Value<float>() / 100f;
            data[nameof(Configuration.DrawLogicUsesYalms)] = true;
        }
    }

    internal static void Sanitize(JObject snapshot, bool keepBets)
    {
        UpgradeDrawLogicUnits(snapshot);
        snapshot.Remove(nameof(Configuration.Timers));
        snapshot.Remove(nameof(Configuration.BettingPresets));
        snapshot.Remove(nameof(Configuration.DefaultBettingPreset));
        snapshot.Remove(nameof(Configuration.NearbyFeatureEnabled));
        if (!keepBets)
            foreach (var field in BetFields) snapshot.Remove(field);
    }

    internal static bool Prepare(IEnumerable<PresetEntry> presets)
    {
        var changed = false;
        var snapshots = new List<(PresetEntry Preset, JObject Data, bool BuiltIn)>();
        JToken? first = null;
        LegacyBetting = false;
        foreach (var preset in presets)
        {
            JObject data;
            try { data = JObject.Parse(preset.SnapshotJson); }
            catch (JsonException) { continue; }
            bool builtIn = preset.Name is "Standard Message Preset" or "Fast Message Preset" or "QuickPlay";
            snapshots.Add((preset, data, builtIn));
            if (builtIn || BetValues(data) is not { } values) continue;
            first ??= values;
            if (!JToken.DeepEquals(first, values)) LegacyBetting = true;
        }

        foreach (var (preset, data, builtIn) in snapshots)
        {
            bool keep = LegacyBetting && (!builtIn || preset.ApplySettingsBetting);
            DrawLogicScriptManager.UpgradeSnapshot(data);
            Sanitize(data, keep);
            if (preset.ApplySettingsBetting && (!keep || BetValues(data) == null))
            {
                preset.ApplySettingsBetting = false;
                changed = true;
            }
            var json = data.ToString(Formatting.None);
            changed |= json != preset.SnapshotJson;
            preset.SnapshotJson = json;
        }
        return changed;
    }

    public static bool PresetsFileExists() => File.Exists(_presetsPath);

    public static List<PresetEntry> Load()
    {
        if (!File.Exists(_presetsPath)) return new List<PresetEntry>();
        try
        {
            var json = File.ReadAllText(_presetsPath);
            var presets = JsonConvert.DeserializeObject<List<PresetEntry>>(json) ?? new List<PresetEntry>();
            if (Prepare(presets) || json.Contains("\"ApplyTimers\""))
            {
                // Keep the original snapshots available even after removing old timer data.
                try
                {
                    var backup = Path.Combine(_configDir, "presets.before-independent-limits.json");
                    if (!File.Exists(backup)) File.Copy(_presetsPath, backup);
                    Write(presets);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    Plugin.Log.Warning(ex, "Could not persist the preset migration.");
                }
            }
            return presets;
        }
        catch
        {
            return new List<PresetEntry>();
        }
    }

    public static void Save(List<PresetEntry> presets)
    {
        Prepare(presets);
        Write(presets);
    }

    private static void Write(List<PresetEntry> presets)
    {
        var temp = _presetsPath + ".tmp";
        File.WriteAllText(temp, JsonConvert.SerializeObject(presets, Formatting.Indented));
        File.Move(temp, _presetsPath, overwrite: true);
    }

    public static string WriteBackup(Configuration config)
    {
        int n = 1;
        string path;
        var date = DateTime.Now.ToString("dd-MM-yyyy");
        do
        {
            path = Path.Combine(_configDir, $"BACKUP-{date}-{n:D4}.json");
            n++;
        }
        while (File.Exists(path));

        var json = JsonConvert.SerializeObject(config, Formatting.Indented);
        File.WriteAllText(path, json);
        return path;
    }

    public static bool VerifyMigration(List<PresetEntry> original, List<PresetEntry> loaded)
    {
        if (original.Count != loaded.Count) return false;
        foreach (var orig in original)
        {
            var match = loaded.FirstOrDefault(l => l.PresetId == orig.PresetId);
            if (match == null) return false;
            if (match.Name != orig.Name) return false;
            if (match.SnapshotJson != orig.SnapshotJson) return false;
        }
        return true;
    }
}
