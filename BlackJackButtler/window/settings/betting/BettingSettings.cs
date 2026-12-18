using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using BlackJackButtler.Regex;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawBettingSettings()
    {
        if (_config.EnsureBetLimitEntriesMigration()) _save();

        if (ImGui.BeginTable("bjb_bet_entries_v3", 6, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg))
        {
            ImGui.TableSetupColumn("Active", ImGuiTableColumnFlags.WidthFixed, 96f);
            ImGui.TableSetupColumn("Kind", ImGuiTableColumnFlags.WidthFixed, 100f);
            ImGui.TableSetupColumn("VIP", ImGuiTableColumnFlags.WidthFixed, 116f);
            ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthFixed, 200f);
            ImGui.TableSetupColumn("Amount", ImGuiTableColumnFlags.WidthStretch, 1f);
            ImGui.TableSetupColumn(string.Empty, ImGuiTableColumnFlags.WidthFixed, 17f);
            ImGui.TableHeadersRow();

            for (var i = 0; i < _config.BetLimitEntries.Count; i++)
            {
                var entry = _config.BetLimitEntries[i];
                ImGui.PushID($"v3_bet_entry_{i}");
                ImGui.TableNextRow();

                ImGui.TableNextColumn();
                if (BJBOnOffSwitch.Draw("active", ref entry.Active, 48f)) CommitBetEntries();

                ImGui.TableNextColumn();
                if (entry.Kind == BetLimitEntryKind.MinBet)
                {
                    ImGui.TextDisabled("Minimum");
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
                            entry.VipLevel = GetNextVipLevel(_config.BetLimitEntries);
                            if (string.IsNullOrWhiteSpace(entry.Name)
                                || entry.Name.Equals("Max", StringComparison.OrdinalIgnoreCase))
                                entry.Name = GetDefaultVipName(entry.VipLevel);
                        }
                        CommitBetEntries();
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
                        CommitBetEntries();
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
                    CommitBetEntries();
                }

                ImGui.TableNextColumn();
                var ringOptions = GetMoneyRingOptions();
                ImGui.SetNextItemWidth(
                    ringOptions.Length > 0 ? Math.Max(32f, ImGui.GetContentRegionAvail().X - 18f - ImGui.GetStyle().ItemSpacing.X) : -1f
                );
                if (BJBGui.InputLongFormatted("##amount", ref entry.Amount))
                {
                    entry.Amount = Math.Clamp(entry.Amount, 1, 1_000_000_000);
                    CommitBetEntries();
                }
                if (ringOptions.Length > 0)
                {
                    ImGui.SameLine();
                    var selection = _moneyRing.Draw($"bet_limit_{i}", ringOptions);
                    if (selection.HasValue)
                    {
                        entry.Amount = Math.Clamp(selection.Value.ApplyTo(entry.Amount), 1, 1_000_000_000);
                        CommitBetEntries();
                    }
                }

                ImGui.TableNextColumn();
                if (entry.Kind == BetLimitEntryKind.MinBet) ImGui.BeginDisabled();
                if (BJBGui.SmallButton("X##delete"))
                {
                    _config.BetLimitEntries.RemoveAt(i);
                    CommitBetEntries();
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
            _config.BetLimitEntries.Add(CreateNextBetLimitEntry(_config.BetLimitEntries));
            CommitBetEntries();
        }

        Header("Betting Presets");
        foreach (var preset in _config.BettingPresets.ToList())
            DrawBettingPreset(preset);

        if (BJBGui.Button("Save as preset##v3_save_bet_preset"))
        {
            var preset = new BettingPreset { Name = GetNextBettingPresetName(), AddressEnabled = false };
            _config.BettingPresets.Add(preset);
            UpdateBettingPreset(preset);
        }
    }

    private readonly ConditionalWeakTable<BettingPreset, string> _betPresetNameDrafts = new();

    private void DrawBettingPreset(BettingPreset preset)
    {
        ImGui.PushID(RuntimeHelpers.GetHashCode(preset));
        if (DrawBettingPresetHeader(preset))
        {
            ImGui.Indent();
            DrawBettingPresetEditor(preset);
            ImGui.Unindent();
            ImGui.Spacing();
        }
        ImGui.PopID();
    }

    private static bool DrawBettingPresetHeader(BettingPreset preset)
    {
        if (preset.Color is { } color)
            ImGui.PushStyleColor(ImGuiCol.Header, color);
        var open = ImGui.CollapsingHeader($"{preset.Name}###bet_preset_header");
        if (preset.Color.HasValue) ImGui.PopStyleColor();

        if (!string.IsNullOrWhiteSpace(preset.HousingAddress))
        {
            var label = $"( {preset.HousingAddress} )";
            var size = ImGui.CalcTextSize(label);
            var min = ImGui.GetItemRectMin();
            var max = ImGui.GetItemRectMax();
            var x = max.X - size.X - ImGui.GetStyle().FramePadding.X;
            if (x >= min.X + ImGui.GetTreeNodeToLabelSpacing() + ImGui.CalcTextSize(preset.Name).X + 12f)
                ImGui.GetWindowDrawList().AddText(new Vector2(x, (min.Y + max.Y - size.Y) * 0.5f),
                    ImGui.GetColorU32(ImGuiCol.Text), label);
        }
        if (ImGui.IsItemHovered())
        {
            var values = FormatBettingPreset(preset);
            ImGui.SetTooltip(string.IsNullOrWhiteSpace(preset.HousingAddress) ? values : $"{preset.HousingAddress}\n{values}");
        }
        return open;
    }

    private void DrawBettingPresetEditor(BettingPreset preset)
    {
        if (BJBGui.Button("Activate"))
            ApplyBettingPreset(preset);
        ImGui.SameLine();
        if (BJBGui.Button("Update"))
            UpdateBettingPreset(preset);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Overwrite this preset with the current betting limits.");
        ImGui.SameLine();
        var ctrl = ImGui.GetIO().KeyCtrl;
        ImGui.BeginDisabled(!ctrl);
        var remove = BJBGui.Button("Remove");
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip("Hold CTRL to remove this preset.");
        if (ctrl && remove)
        {
            if (_pendingBetPresetEdit == preset) _pendingBetPresetEdit = null;
            _config.BettingPresets.Remove(preset);
            _save();
            return;
        }

        ImGui.SameLine();
        var color = preset.Color ?? ImGui.GetStyle().Colors[(int)ImGuiCol.Header];
        if (ImGui.ColorEdit4("##color", ref color, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.NoAlpha))
        {
            color.W = 1f;
            preset.Color = color;
            _save();
        }

        var spacing = ImGui.GetStyle().ItemSpacing.X;
        var checkbox = ImGui.GetFrameHeight();
        var button = ImGui.CalcTextSize("Set from current").X + 2f * ImGui.GetStyle().FramePadding.X;
        var inputWidth = Math.Clamp(ImGui.GetContentRegionAvail().X - button - 2f * checkbox - 3f * spacing, 80f, 340f);
        var name = _betPresetNameDrafts.TryGetValue(preset, out var draft) ? draft : preset.Name;
        ImGui.SetNextItemWidth(inputWidth + checkbox + spacing);
        if (ImGui.InputText("##name", ref name, 64))
            _betPresetNameDrafts.AddOrUpdate(preset, name);
        ImGui.SameLine();
        ImGui.BeginDisabled(string.IsNullOrWhiteSpace(name));
        if (BJBGui.Button("Set name"))
        {
            preset.Name = name.Trim();
            _betPresetNameDrafts.Remove(preset);
            _save();
        }
        ImGui.EndDisabled();

        DrawBettingPresetAddress(preset, inputWidth);
    }

    private void DrawBettingPresetAddress(BettingPreset preset, float inputWidth)
    {
        if (ImGui.Checkbox("##address_enabled", ref preset.AddressEnabled))
            _save();
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Enable address binding");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(inputWidth);
        if (ImGui.InputText("##address", ref preset.HousingAddress, 128))
            _pendingBetPresetEdit = preset;

        ImGui.SameLine();
        ImGui.BeginDisabled(_housingAddress.Length == 0);
        if (BJBGui.Button("Set from current"))
        {
            preset.HousingAddress = _housingAddress;
            _save();
        }
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(_housingAddress.Length == 0 ? "No housing address detected" : _housingAddress);

        ImGui.SameLine();
        if (ImGui.Checkbox("##activate_on_entry", ref preset.ActivateOnEntry))
            _save();
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Activate on entry");

        if (preset.CanActivateOnEntry() && FindBettingPresetForAddress(preset.HousingAddress) is { } first && first != preset)
            ImGui.TextColored(new Vector4(1f, 0.65f, 0.2f, 1f), $"'{first.Name}' takes priority at this address.");
    }

    private BettingPreset? _pendingBetPresetEdit;

    private void SavePendingBetPresetEdit()
    {
        if (_pendingBetPresetEdit is not { } preset) return;
        _pendingBetPresetEdit = null;
        preset.HousingAddress = preset.HousingAddress.Trim();
        if (preset.HousingAddress.Length == 0) preset.ActivateOnEntry = false;
        _save();
    }

    private BettingPreset? FindBettingPresetForAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address)) return null;
        address = address.Trim();
        return _config.BettingPresets.FirstOrDefault(p => p.CanActivateOnEntry()
            && string.Equals(p.HousingAddress.Trim(), address, StringComparison.OrdinalIgnoreCase));
    }

    private void UpdateBettingPreset(BettingPreset preset)
    {
        preset.Entries = _config.BetLimitEntries.Select(CloneBetEntry).ToList();
        _save();
    }

    private void ApplyBettingPreset(BettingPreset preset)
    {
        _config.BetLimitEntries = preset.Entries.Select(CloneBetEntry).ToList();
        _config.BetLimitEntriesMigrated = true;
        CommitBetEntries();
    }

    private void CommitBetEntries()
    {
        _config.EnsureBetLimitEntriesMigration();
        var minimum = _config.BetLimitEntries.FirstOrDefault(entry => entry.Kind == BetLimitEntryKind.MinBet);
        if (minimum == null)
        {
            minimum = new BetLimitEntry { Active = true, Kind = BetLimitEntryKind.MinBet, Name = "Min", Amount = _config.MinBet };
            _config.BetLimitEntries.Insert(0, minimum);
        }
        minimum.VipLevel = 0;
        minimum.Name = string.IsNullOrWhiteSpace(minimum.Name) ? "Min" : minimum.Name;
        _config.MinBet = Math.Max(1, minimum.Amount);

        var normal = _config.BetLimitEntries.LastOrDefault(entry => entry.Kind == BetLimitEntryKind.Normal);
        if (normal != null)
        {
            normal.VipLevel = 0;
            normal.Name = string.IsNullOrWhiteSpace(normal.Name) ? "Max" : normal.Name;
            _config.MaxBet = Math.Max(1, normal.Amount);
        }

        _config.VipBetTiers = _config.BetLimitEntries
            .Where(entry => entry.Active && entry.Kind == BetLimitEntryKind.Vip && entry.VipLevel > 0)
            .GroupBy(entry => entry.VipLevel)
            .OrderBy(group => group.Key)
            .Select(
                group =>
                {
                    var entry = group.Last();
                    return new VipBetTier { Name = string.IsNullOrWhiteSpace(entry.Name) ? "VIP" : entry.Name, MaxBet = entry.Amount };
                }
            )
            .ToList();
        _config.BetLimitEntriesMigrated = true;
        _betDraftEntries = null;
        _save();
    }

    private BetLimitEntry CreateNextBetLimitEntry(IReadOnlyCollection<BetLimitEntry> entries)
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
                Amount = _config.MaxBet,
            };
        }

        var nextVipLevel = GetNextVipLevel(entries);
        return new BetLimitEntry
        {
            Active = false,
            Kind = BetLimitEntryKind.Vip,
            VipLevel = nextVipLevel,
            Name = GetDefaultVipName(nextVipLevel),
            Amount = _config.MaxBet,
        };
    }

    private static int GetNextVipLevel(IEnumerable<BetLimitEntry> entries) => Math.Max(
        1,
        entries
            .Where(entry => entry.Kind == BetLimitEntryKind.Vip)
            .Select(entry => entry.VipLevel)
            .DefaultIfEmpty(0)
            .Max() + 1
    );

    private string GetNextBettingPresetName()
    {
        const string root = "New Preset";
        if (_config.BettingPresets.All(preset => !preset.Name.Equals(root, StringComparison.OrdinalIgnoreCase)))
            return root;
        for (var suffix = 2; ; suffix++)
        {
            var candidate = $"{root} {suffix}";
            if (_config.BettingPresets.All(preset => !preset.Name.Equals(candidate, StringComparison.OrdinalIgnoreCase)))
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
