using System;
using System.Numerics;
using System.Linq;
using Dalamud.Bindings.ImGui;
using BlackJackButtler.Regex;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private string _filterRegex = string.Empty;

    private void DrawRegexPage()
    {
        ImGui.TextUnformatted("Regular Expressions");
        ImGui.Separator();
        var io = ImGui.GetIO();

        var standardIndices = _config.UserRegexes
            .Select((entry, index) => (entry, index))
            .Where(x => IsStandardRegex(x.entry.Name))
            .Select(x => x.index)
            .ToList();
        var customIndices = _config.UserRegexes
            .Select((entry, index) => (entry, index))
            .Where(x => !IsStandardRegex(x.entry.Name))
            .Select(x => x.index)
            .ToList();

        if (ImGui.BeginTabBar("##regex_entry_tabs"))
        {
            if (ImGui.BeginTabItem("Standard", _tutorial.TabFlags(Tour.Patterns)))
            {
                BJBGui.DrawFilterBar("regex_standard", ref _filterRegex, "Search regex name or pattern...");
                _tutorial.Mark(Tour.Patterns);
                ImGui.SameLine();
                DrawRegexHardResetButton(io.KeyCtrl && io.KeyShift);
                DrawAllowEditingStandardRegex();
                ImGui.Spacing();
                foreach (var index in standardIndices)
                {
                    if (DrawRegexEntry(index, true, -1, customIndices))
                        break;
                }
                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem("Custom", _tutorial.TabFlags(Tour.FindPattern)))
            {
                BJBGui.DrawFilterBar("regex_custom", ref _filterRegex, "Search regex name or pattern...");
                _tutorial.Mark(Tour.FindPattern);
                ImGui.SameLine();
                if (BJBGui.Button("+ Add Custom Regex Entry"))
                {
                    _config.UserRegexes.Add(new UserRegexEntry { Name = "New User Regex" });
                    _save();
                }
                _tutorial.Mark(Tour.NewPattern);
                ImGui.Spacing();
                DrawRegexTutorialExample();
                if (customIndices.Count == 0)
                {
                    if (!_tutorial.Guides(Tour.CustomSource)) ImGui.TextDisabled("No custom regex entries.");
                }
                else
                {
                    for (int orderIndex = 0; orderIndex < customIndices.Count; orderIndex++)
                    {
                        var index = customIndices[orderIndex];
                        if (DrawRegexEntry(index, false, orderIndex, customIndices))
                            break;
                    }
                }
                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }

        DrawRegexHardResetPopup();
        DrawRegexWarningPopup();
    }

    private void DrawAllowEditingStandardRegex()
    {
        var allow = _config.AllowEditingStandardRegex;
        var changed = ImGui.Checkbox("Allow editing standard", ref allow);
        _tutorial.Mark(Tour.EditPatterns);
        if (!changed) return;

        if (allow && !_config.AllowEditingStandardRegex)
        {
            _showRegexWarningPopup = true;
            ImGui.OpenPopup("bjb.regex.warning");
        }
        else if (!allow && _config.AllowEditingStandardRegex)
        {
            _config.AllowEditingStandardRegex = false;
            _save();
        }
    }

    private void DrawRegexHardResetButton(bool unlocked)
    {
        if (!unlocked) ImGui.BeginDisabled();
        if (unlocked) ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.6f, 0f, 0f, 1f));

        if (BJBGui.Button("Hard Reset Trade-Regex##regex_hard_reset"))
        {
            _openRegexResetPopup = true;
            ImGui.OpenPopup("bjb.regex.hardreset.confirm");
        }

        if (unlocked) ImGui.PopStyleColor();
        if (!unlocked)
        {
            ImGui.EndDisabled();
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip("Hold CTRL + SHIFT to unlock this reset button.");
        }
    }

    private void DrawRegexHardResetPopup()
    {
        if (!ImGui.BeginPopupModal("bjb.regex.hardreset.confirm", ref _openRegexResetPopup, ImGuiWindowFlags.AlwaysAutoResize))
            return;

        ImGui.TextColored(new Vector4(1, 0, 0, 1), "WARNING: HARD RESET REGEX");
        ImGui.TextUnformatted("This will delete all standard trade-related regex entries and recreate them from defaults.");
        ImGui.TextUnformatted("Your custom manually created regex entries will not be affected.");
        ImGui.Spacing();

        if (BJBGui.Button("Yes", new Vector2(180, 0)))
        {
            _config.ForceResetStandardRegexes();
            _save();
            _openRegexResetPopup = false;
            ImGui.CloseCurrentPopup();
        }
        ImGui.SameLine();
        if (BJBGui.Button("Cancel", new Vector2(120, 0)))
        {
            _openRegexResetPopup = false;
            ImGui.CloseCurrentPopup();
        }
        ImGui.EndPopup();
    }

    private bool DrawRegexEntry(int i, bool isStd, int customOrderIndex, System.Collections.Generic.List<int> customIndices, UserRegexEntry? example = null)
    {
        var e = example ?? _config.UserRegexes[i];
        bool inbound = isStd && e.Name.Equals("Trade: Inbound", StringComparison.OrdinalIgnoreCase) && _tutorial.Guides(Tour.Inbound);
        if (!inbound && example == null && !BJBGui.MatchesFilter(_filterRegex, e.Name, e.Patterns)) return false;

        ImGui.PushID(i);

        if (!isStd)
        {
            bool isFirst = customOrderIndex <= 0;
            bool isLast = customOrderIndex >= customIndices.Count - 1;

            if (isFirst) ImGui.BeginDisabled();
            if (BJBGui.SmallButton("^##regex_order_up"))
            {
                int prevIndex = customIndices[customOrderIndex - 1];
                (_config.UserRegexes[prevIndex], _config.UserRegexes[i]) = (_config.UserRegexes[i], _config.UserRegexes[prevIndex]);
                RegexEngine.InvalidateCache();
                _save();
                ImGui.PopID();
                return true;
            }
            if (isFirst) ImGui.EndDisabled();

            ImGui.SameLine();
            if (isLast) ImGui.BeginDisabled();
            if (BJBGui.SmallButton("v##regex_order_down"))
            {
                int nextIndex = customIndices[customOrderIndex + 1];
                (_config.UserRegexes[nextIndex], _config.UserRegexes[i]) = (_config.UserRegexes[i], _config.UserRegexes[nextIndex]);
                RegexEngine.InvalidateCache();
                _save();
                ImGui.PopID();
                return true;
            }
            if (isLast) ImGui.EndDisabled();

            ImGui.SameLine();
        }

        if (isStd) ImGui.PushStyleColor(ImGuiCol.Header, new Vector4(0.1f, 0.3f, 0.1f, 1f));

        var headerLabel = isStd ? $"● {e.Name}" : e.Name;
        if (string.IsNullOrWhiteSpace(e.Name)) headerLabel = $"Entry {i + 1}";

        if (!string.IsNullOrEmpty(_filterRegex))
            ImGui.SetNextItemOpen(true, ImGuiCond.Always);

        bool open = _tutorial.Header($"{headerLabel}###regex_{i}", inbound ? Tour.Inbound : example != null ? Tour.CustomSource : null);

        if (isStd) ImGui.PopStyleColor();

        if (open)
        {
            bool disableEditing = isStd && !_config.AllowEditingStandardRegex;
            if (disableEditing) ImGui.BeginDisabled();

            if (ImGui.Checkbox("##enabled", ref e.Enabled)) _save();
            if (inbound) _tutorial.Mark(Tour.RegexEnable);

            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip("Enabled");

            ImGui.SameLine();

            if (ImGui.Checkbox("##caseSensitive", ref e.CaseSensitive)) { RegexEngine.InvalidateCache(); _save(); }

            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip("Case sensitive");

            ImGui.SameLine();
            DrawRegexSourceCheckbox(e, RegexChatSource.Party, "Party");
            if (example != null) _tutorial.Mark(Tour.CustomSource);
            ImGui.SameLine();
            DrawRegexSourceCheckbox(e, RegexChatSource.Tell, "Tell");
            ImGui.SameLine();
            DrawRegexSourceCheckbox(e, RegexChatSource.Say, "Say");
            ImGui.SameLine();
            DrawRegexSourceCheckbox(e, RegexChatSource.System, "System");
            if (inbound) _tutorial.Mark(Tour.RegexChannel);

            ImGui.SameLine();
            var entryName = e.Name ?? "";
            ImGui.SetNextItemWidth(300f);

            if (isStd) ImGui.BeginDisabled();
            if (ImGui.InputText("##entryName", ref entryName, 64))
            {
                e.Name = entryName;
                _save();
            }
            if (isStd) ImGui.EndDisabled();

            int modeInt = (int)e.Mode;
            ImGui.SameLine();
            ImGui.SetNextItemWidth(250f);
            if (BJBGui.Combo("##opMode", ref modeInt, "Regex-To-Variable\0Regex-Trigger\0"))
            {
                e.Mode = (RegexEntryMode)modeInt;
                _save();
            }

            if (inbound) _tutorial.Mark(Tour.RegexMode);
            ImGui.Separator();

            for (int pIdx = 0; pIdx < e.Patterns.Count; pIdx++)
            {
                ImGui.PushID(pIdx);
                var pStr = e.Patterns[pIdx] ?? "";

                ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - 70f);
                if (ImGui.InputText("##pat", ref pStr, 512))
                {
                    e.Patterns[pIdx] = pStr;
                    RegexEngine.InvalidateCache();
                    _save();
                }

                if (pIdx == 0 && (inbound || example != null)) _tutorial.Mark(inbound ? Tour.RegexPattern : Tour.CustomPattern);
                ImGui.SameLine();
                if (BJBGui.Button("+"))
                {
                    e.Patterns.Insert(pIdx + 1, "");
                    _save();
                }

                ImGui.SameLine();

                bool canDeletePattern = e.Patterns.Count > 1;
                if (!canDeletePattern) ImGui.BeginDisabled();
                if (BJBGui.Button("X"))
                {
                    e.Patterns.RemoveAt(pIdx);
                    RegexEngine.InvalidateCache();
                    _save();
                    ImGui.PopID();
                    break;
                }
                if (!canDeletePattern) ImGui.EndDisabled();

                ImGui.PopID();
            }

            ImGui.Spacing();

            if (e.Mode == RegexEntryMode.Trigger)
            {
                ImGui.TextColored(new Vector4(0.4f, 1f, 0.4f, 1f), "Action Settings");
                if (inbound) _tutorial.Mark(Tour.RegexAction);
                if (example != null) _tutorial.Mark(Tour.CustomAction);
                // Keep persisted enum values stable when the Nearby action is hidden.
                const int invite = (int)RegexAction.InviteNearby;
                var action = (int)e.Action;
                if (!_config.NearbyFeatureEnabled && action >= invite)
                    action = action == invite ? -1 : action - 1;
                if (BJBGui.Combo(
                    "Trigger Action",
                    ref action,
                    "None\0" +
                    "BetChange\0" +
                    "Auto Hit\0" +
                    "Auto Stand\0" +
                    "Auto DD\0" +
                    "Auto Split\0" +
                    "BankOut\0" +
                    "TradePartner\0" +
                    "TradeGilIn\0" +
                    "TradeGilOut\0" +
                    "TradeCommit\0" +
                    "TradeCancel\0" +
                    "TakeBatch\0" +
                    "DiceRollValue\0" +
                    "HighlightBet\0" +
                    "HighlightPayout\0" +
                    "HighlightAlias\0" +
                    "HighlightPause\0" +
                    "HighlightLeave\0" +
                    "HighlightJoin\0" +
                    "Highlight Hit\0" +
                    "Highlight Stand\0" +
                    "Highlight DD\0" +
                    "Highlight Split\0" +
                    "NextRound\0" +
                    "BankTell\0" +
                    "Own Button\0" +
                    "SetBet\0" +
                    (_config.NearbyFeatureEnabled ? "Invite Nearby\0" : "") +
                    "Payout\0" +
                    "Withdraw\0" +
                    "Auto Triple Down\0" +
                    "Bank Transfer\0"
                ))
                {
                    if (!_config.NearbyFeatureEnabled && action >= invite) action++;
                    e.Action = (RegexAction)action;
                    _save();
                }

                if (e.Action == RegexAction.TakeBatch)
                {
                    var param = e.ActionParam ?? "";
                    if (ImGui.InputText("Target Batch Name", ref param, 64))
                    {
                        e.ActionParam = param;
                        _save();
                    }
                }

                if (e.Action == RegexAction.ExecuteOwnButton)
                {
                    var groupNames = _config.CustomCommandGroups
                        .Select(g => g.Name)
                        .Append("Payout")
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                        .ToArray();
                    if (groupNames.Length > 0)
                    {
                        int selectedIdx = Array.FindIndex(groupNames, n => n.Equals(e.ActionParam, StringComparison.OrdinalIgnoreCase));
                        if (selectedIdx < 0) selectedIdx = 0;
                        ImGui.SetNextItemWidth(300f);
                        if (BJBGui.Combo("Target Button##ownbtn_combo", ref selectedIdx, groupNames, groupNames.Length))
                        {
                            e.ActionParam = groupNames[selectedIdx];
                            _save();
                        }
                    }
                }
            }

            if (disableEditing) ImGui.EndDisabled();

            if (!isStd)
            {
                ImGui.Spacing();
                ImGui.Separator();
                if (ImGui.GetIO().KeyCtrl)
                {
                    if (BJBGui.Button("Delete Entry", new Vector2(-1, 0)))
                    {
                        _config.UserRegexes.RemoveAt(i);
                        RegexEngine.InvalidateCache();
                        _save();
                        ImGui.PopID();
                        return true;
                    }
                }
                else
                {
                    ImGui.BeginDisabled();
                    BJBGui.Button("Delete (Hold CTRL)", new Vector2(-1, 0));
                    ImGui.EndDisabled();
                }
            }
        }
        ImGui.PopID();
        return false;
    }

    private void DrawRegexSourceCheckbox(UserRegexEntry entry, RegexChatSource source, string label)
    {
        var enabled = entry.Sources.HasFlag(source) || (source == RegexChatSource.Tell && entry.ApplyToTells);
        if (ImGui.Checkbox($"{label}##src_{label}", ref enabled))
        {
            if (enabled)
                entry.Sources |= source;
            else
                entry.Sources &= ~source;

            if (source == RegexChatSource.Tell)
                entry.ApplyToTells = enabled;

            if (entry.Sources == 0)
                entry.Sources = RegexChatSource.Party;

            _save();
        }

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip($"Allow this regex to read {label} messages");
    }

    private bool IsStandardRegex(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        return Configuration.StandardRegexNames.Contains(name, StringComparer.OrdinalIgnoreCase);
    }

    private void DrawRegexWarningPopup()
    {
        if (ImGui.BeginPopupModal("bjb.regex.warning", ref _showRegexWarningPopup, ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.TextColored(new Vector4(1, 0, 0, 1), "WARNING: ADVANCED EDITING");
            ImGui.TextUnformatted("Its strongly recommended to leave the standard regex entries untouched. Only unlock the edit mode on it, if you know, what you're doing!");
            ImGui.Spacing();

            if (BJBGui.Button("Unlock Edit Mode", new Vector2(170, 0)))
            {
                _config.AllowEditingStandardRegex = true;
                _save();
                ImGui.CloseCurrentPopup();
            }
            ImGui.SameLine();
            if (BJBGui.Button("Cancel", new Vector2(170, 0)))
            {
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }
    }
}
