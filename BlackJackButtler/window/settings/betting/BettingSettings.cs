using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawBettingSettings()
    {
        if (BJBGui.Button("Add new Preset"))
            AddBettingPreset(BettingLimits.Effective(_config), duplicate: false);
        _tutorial.Mark(Tour.BetPreset);
        ImGui.Spacing();
        foreach (var preset in _config.BettingPresets.ToArray())
            DrawBettingPreset(preset);
        DrawBettingPreset(_config.DefaultBettingPreset);
    }

    private void AddBettingPreset(BettingPreset source, bool duplicate)
    {
        var name = duplicate ? $"{source.Name} (Copy)" : "New Preset";
        _config.BettingPresets.Insert(0, new BettingPreset
        {
            Name = GetNextBettingPresetName(_config.BettingPresets, name),
            Color = duplicate ? source.Color : RandomTimerColor(),
            Entries = BettingLimits.Copy(source.Entries),
            AddressEnabled = duplicate && source.AddressEnabled,
            HousingAddress = duplicate ? source.HousingAddress : "",
            ActivateOnEntry = false
        });
        _save();
    }

    private bool DrawBetLimitEditor(List<BetLimitEntry> entries, bool club = false, bool guided = false)
    {
        var changed = false;
        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg;
        var compact = club && ImGui.GetContentRegionAvail().X < 720f;
        if (ImGui.BeginTable("bjb_bet_entries_v3", 6, flags))
        {
            ImGui.TableSetupColumn("Active", ImGuiTableColumnFlags.WidthFixed, 96f);
            ImGui.TableSetupColumn("Kind", ImGuiTableColumnFlags.WidthFixed, compact ? 86f : 100f);
            ImGui.TableSetupColumn("VIP", ImGuiTableColumnFlags.WidthFixed, compact ? 76f : 116f);
            ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthFixed, compact ? 100f : 200f);
            ImGui.TableSetupColumn("Amount", ImGuiTableColumnFlags.WidthStretch, 1f);
            ImGui.TableSetupColumn(string.Empty, ImGuiTableColumnFlags.WidthFixed, 17f);
            ImGui.TableHeadersRow();

            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                ImGui.PushID($"v3_bet_entry_{i}");
                ImGui.TableNextRow();

                ImGui.TableNextColumn();
                if (BJBOnOffSwitch.Draw("active", ref entry.Active, 48f)) changed = true;

                ImGui.TableNextColumn();
                if (entry.Kind == BetLimitEntryKind.MinBet)
                {
                    ImGui.TextDisabled("Minimum");
                    if (guided) _tutorial.Mark(Tour.Limits);
                }
                else
                {
                    var normal = entry.Kind == BetLimitEntryKind.Normal;
                    var previousVipLevel = entry.VipLevel;
                    if (BJBOnOffSwitch.Draw("kind", ref normal, "NRM", "VIP", 42f))
                    {
                        if (normal)
                        {
                            var previousDefault = GetDefaultVipName(previousVipLevel);
                            entry.Kind = BetLimitEntryKind.Normal;
                            entry.VipLevel = 0;
                            if (string.IsNullOrWhiteSpace(entry.Name)
                                || entry.Name.Equals("VIP", StringComparison.OrdinalIgnoreCase)
                                || entry.Name.Equals(previousDefault, StringComparison.OrdinalIgnoreCase))
                                entry.Name = "Max";
                        }
                        else
                        {
                            entry.Kind = BetLimitEntryKind.Vip;
                            entry.VipLevel = GetNextVipLevel(entries);
                            if (string.IsNullOrWhiteSpace(entry.Name)
                                || entry.Name.Equals("Max", StringComparison.OrdinalIgnoreCase))
                                entry.Name = GetDefaultVipName(entry.VipLevel);
                        }
                        changed = true;
                    }
                }

                ImGui.TableNextColumn();
                if (entry.Kind != BetLimitEntryKind.Vip)
                    ImGui.TextDisabled("-");
                else
                {
                    ImGui.SetNextItemWidth(-1f);
                    if (BJBGui.InputInt("##vip_level", ref entry.VipLevel, 1))
                    {
                        entry.VipLevel = Math.Clamp(entry.VipLevel, 1, 99);
                        changed = true;
                    }
                }

                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1f);
                if (ImGui.InputText("##name", ref entry.Name, 64))
                {
                    if (string.IsNullOrWhiteSpace(entry.Name))
                        entry.Name = entry.Kind switch
                        {
                            BetLimitEntryKind.MinBet => "Min",
                            BetLimitEntryKind.Normal => "Max",
                            _ => "VIP",
                        };
                    changed = true;
                }

                ImGui.TableNextColumn();
                var ringOptions = GetMoneyRingOptions();
                ImGui.SetNextItemWidth(
                    ringOptions.Length > 0 ? Math.Max(32f, ImGui.GetContentRegionAvail().X - 18f - ImGui.GetStyle().ItemSpacing.X) : -1f
                );
                if (BJBGui.InputLongFormatted("##amount", ref entry.Amount))
                {
                    entry.Amount = Math.Clamp(entry.Amount, 1, 1_000_000_000);
                    changed = true;
                }
                if (ringOptions.Length > 0)
                {
                    ImGui.SameLine();
                    var selection = _moneyRing.Draw($"bet_limit_{ImGui.GetID("##amount")}", ringOptions);
                    if (selection.HasValue)
                    {
                        entry.Amount = Math.Clamp(selection.Value.ApplyTo(entry.Amount), 1, 1_000_000_000);
                        changed = true;
                    }
                }

                ImGui.TableNextColumn();
                if (entry.Kind == BetLimitEntryKind.MinBet) ImGui.BeginDisabled();
                if (BJBGui.SmallButton("X##delete"))
                {
                    entries.RemoveAt(i);
                    changed = true;
                    ImGui.PopID();
                    break;
                }
                if (entry.Kind == BetLimitEntryKind.MinBet) ImGui.EndDisabled();

                ImGui.PopID();
            }
            ImGui.EndTable();
        }

        if (BJBGui.Button("Add Entry##v3_add_bet_entry"))
        {
            var max = entries.LastOrDefault(e => e.Kind == BetLimitEntryKind.Normal)?.Amount ?? 500_000;
            entries.Add(CreateNextBetLimitEntry(entries, max));
            changed = true;
        }

        if (guided) _tutorial.Mark(Tour.AddLimit);
        return changed;
    }

    private void DrawBettingPreset(BettingPreset preset)
    {
        var fallback = preset == _config.DefaultBettingPreset;
        var guided = fallback && _tutorial.Guides(Tour.Limits);
        ImGui.PushID(RuntimeHelpers.GetHashCode(preset));
        bool open = false, remove = false;
        if (ImGui.BeginTable("bet_header", 6, ImGuiTableFlags.SizingStretchProp))
        {
            var width = ImGui.GetFrameHeight();
            const float gap = 2f;
            ImGui.TableSetupColumn("Color", ImGuiTableColumnFlags.WidthFixed, width);
            ImGui.TableSetupColumn("Active", ImGuiTableColumnFlags.WidthFixed, width);
            ImGui.TableSetupColumn("Move", ImGuiTableColumnFlags.WidthFixed, 2 * width + gap);
            ImGui.TableSetupColumn("Preset", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Duplicate", ImGuiTableColumnFlags.WidthFixed, width);
            ImGui.TableSetupColumn("Delete", ImGuiTableColumnFlags.WidthFixed, width);
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            var color = preset.Color ?? ImGui.GetStyle().Colors[(int)ImGuiCol.HeaderActive];
            if (ImGui.ColorEdit4("##color", ref color, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.AlphaBar))
            {
                preset.Color = color;
                _save();
            }
            ImGui.TableNextColumn();
            var active = fallback || preset.Active;
            ImGui.BeginDisabled(fallback);
            if (ImGui.Checkbox("##active_preset", ref active))
                ApplyBettingPreset(active ? preset : _config.DefaultBettingPreset);
            ImGui.EndDisabled();
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip(fallback ? "Always used when no other preset is active." : "Use these limits instead of Default.");

            ImGui.TableNextColumn();
            if (!fallback)
            {
                var index = _config.BettingPresets.IndexOf(preset);
                ImGui.BeginDisabled(index == 0);
                if (ImGui.ArrowButton("##up", ImGuiDir.Up)) MoveBettingPreset(index, -1);
                ImGui.EndDisabled();
                ImGui.SameLine(0, gap);
                ImGui.BeginDisabled(index == _config.BettingPresets.Count - 1);
                if (ImGui.ArrowButton("##dn", ImGuiDir.Down)) MoveBettingPreset(index, 1);
                ImGui.EndDisabled();
            }

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Header, new Vector4(color.X * .45f, color.Y * .45f, color.Z * .45f, .9f));
            if (guided || (fallback && Seeking(Place.Bets))) ImGui.SetNextItemOpen(true, ImGuiCond.Always);
            open = ImGui.CollapsingHeader($"{preset.Name}###bet_preset_header");
            ImGui.PopStyleColor();
            if (fallback) Highlight(Place.Bets);
            DrawAddressLabel(preset.Name, preset.HousingAddress);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip(FormatBettingPreset(preset));

            ImGui.TableNextColumn();
            if (BJBGui.Button("D##duplicate", new Vector2(width, 0))) AddBettingPreset(preset, duplicate: true);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Duplicate with activation and automatic activation turned off.");
            ImGui.TableNextColumn();
            if (!fallback) remove = TimerDeleteButton("bet_preset");
            ImGui.EndTable();
        }
        if (remove)
        {
            if (_pendingAddressEdit == preset) _pendingAddressEdit = null;
            _config.BettingPresets.Remove(preset);
            if (preset.Active) ApplyBettingPreset(_config.DefaultBettingPreset);
            else _save();
        }
        else if (open || guided)
        {
            ImGui.Indent(TimerIndent * 2);
            if (!fallback) DrawBettingPresetSettings(preset);
            if (DrawBetLimitEditor(preset.Entries, guided: fallback))
            {
                if (preset == BettingLimits.Effective(_config)) ApplyBettingPreset(preset);
                else _save();
            }
            ImGui.Unindent(TimerIndent * 2);
            ImGui.Spacing();
        }
        ImGui.PopID();
    }

    private void DrawBettingPresetSettings(BettingPreset preset)
    {
        if (!BeginTimerFields("bet_settings")) return;
        TimerField("Name");
        ImGui.SetNextItemWidth(Math.Min(420f, ImGui.GetContentRegionAvail().X));
        if (ImGui.InputText("##name", ref preset.Name, 128)) _save();
        if (ImGui.IsItemDeactivatedAfterEdit() && (string.IsNullOrWhiteSpace(preset.Name)
            || preset.Name.Trim().Equals("Default", StringComparison.OrdinalIgnoreCase)))
        {
            preset.Name = GetNextBettingPresetName(_config.BettingPresets);
            _save();
        }
        TimerField("Location");
        DrawAddressBinding(preset, AddressInputWidth());
        if (preset.CanActivateOnEntry() && FindBettingPresetForAddress(preset.HousingAddress) is { } first && first != preset)
            ImGui.TextColored(new Vector4(1f, 0.65f, 0.2f, 1f), $"'{first.Name}' takes priority at this address.");
        ImGui.EndTable();
    }

    private void MoveBettingPreset(int index, int offset)
    {
        var presets = _config.BettingPresets;
        var target = index + offset;
        if (index < 0 || index >= presets.Count || target < 0 || target >= presets.Count) return;
        (presets[index], presets[target]) = (presets[target], presets[index]);
        _save();
    }

    private BettingPreset? FindBettingPresetForAddress(string address) =>
        _config.BettingPresets.FirstOrDefault(p => p.CanActivateOnEntry() && p.MatchesAddress(address));

    private void ApplyBettingPreset(BettingPreset preset)
    {
        BettingLimits.Select(_config, preset);
        _save();
    }

    private BetLimitEntry CreateNextBetLimitEntry(IReadOnlyCollection<BetLimitEntry> entries, long maxBet)
    {
        if (entries.Count == 0)
        {
            return new BetLimitEntry
            {
                Active = true,
                Kind = BetLimitEntryKind.MinBet,
                Name = "Min",
                Amount = _config.MinBet,
            };
        }

        if (entries.Count == 1)
        {
            return new BetLimitEntry
            {
                Active = false,
                Kind = BetLimitEntryKind.Normal,
                Name = "Max",
                Amount = maxBet,
            };
        }

        var nextVipLevel = GetNextVipLevel(entries);
        return new BetLimitEntry
        {
            Active = false,
            Kind = BetLimitEntryKind.Vip,
            VipLevel = nextVipLevel,
            Name = GetDefaultVipName(nextVipLevel),
            Amount = maxBet,
        };
    }

    private static string GetDefaultVipName(int level) => level <= 0 ? "VIP" : $"VIP {level}";

    private static int GetNextVipLevel(IEnumerable<BetLimitEntry> entries) => Math.Max(
        1,
        entries
            .Where(entry => entry.Kind == BetLimitEntryKind.Vip)
            .Select(entry => entry.VipLevel)
            .DefaultIfEmpty(0)
            .Max() + 1
    );

    private static string GetNextBettingPresetName(IReadOnlyList<BettingPreset> presets, string root = "New Preset")
    {
        if (!root.Equals("Default", StringComparison.OrdinalIgnoreCase)
            && presets.All(preset => !preset.Name.Equals(root, StringComparison.OrdinalIgnoreCase)))
            return root;
        for (var suffix = 2; ; suffix++)
        {
            var candidate = $"{root} {suffix}";
            if (presets.All(preset => !preset.Name.Equals(candidate, StringComparison.OrdinalIgnoreCase)))
                return candidate;
        }
    }

    private static string FormatBettingPreset(BettingPreset preset)
    {
        var entries = preset.Entries
            .OrderBy(entry => entry.Kind == BetLimitEntryKind.MinBet ? 0 : entry.Kind == BetLimitEntryKind.Normal ? 1 : 2)
            .ThenBy(entry => entry.VipLevel)
            .Select(entry => $"{(string.IsNullOrWhiteSpace(entry.Name) ? entry.Kind.ToString() : entry.Name)}: {entry.Amount}");
        return string.Join(", ", entries);
    }
}
