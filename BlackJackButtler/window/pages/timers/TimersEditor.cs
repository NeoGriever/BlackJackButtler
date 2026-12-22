using System;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void SaveTimerChange(TimerEntry timer)
    {
        _timelineRows.Remove(timer);
        TimerManager.NoteEdited(timer);
        _save();
    }

    private static float TimerIndent => ImGui.GetTextLineHeight();
    private static float TimerLabelWidth => ImGui.CalcTextSize("Minutes before opening").X + 6f;

    private static bool BeginTimerFields(string id)
    {
        if (!ImGui.BeginTable(id, 2, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.RowBg)) return false;
        ImGui.TableSetupColumn("Setting", ImGuiTableColumnFlags.WidthFixed, TimerLabelWidth);
        ImGui.TableSetupColumn("Value", ImGuiTableColumnFlags.WidthStretch);
        return true;
    }

    private static void TimerField(string label, bool nested = false)
    {
        ImGui.TableNextRow();
        ImGui.TableNextColumn();
        if (nested) ImGui.Indent(TimerIndent);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(label);
        if (nested) ImGui.Unindent(TimerIndent);
        ImGui.TableNextColumn();
    }

    private static void TimerSection(string label)
    {
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(label);
    }

    private void DrawTimerLocation(TimerEntry timer, bool guided)
    {
        ImGui.BeginGroup();
        DrawAddressBinding(timer, AddressInputWidth());
        if (guided) _tutorial.Mark(Tour.TimerEntrySwitch);
        ImGui.EndGroup();
        if (guided) _tutorial.Mark(Tour.TimerLocation);
        if (!timer.AddressEnabled) ImGui.TextDisabled("Any location");
        else if (string.IsNullOrWhiteSpace(timer.HousingAddress)) ImGui.TextDisabled("Paused until an address is set");
        else if (!timer.IsAvailableAt(TimerHousingAddress)) ImGui.TextDisabled("Paused outside this location");
        else ImGui.TextDisabled("Current location matches");
    }

    private void DrawTimerTiming(TimerEntry timer, bool guided)
    {
        var specific = timer.Schedule == TimerSchedule.SpecificTime;
        if (guided && specific) ImGui.BeginGroup();
        TimerSection(timer.Schedule == TimerSchedule.Situation ? "Trigger" : "Times");
        if (specific)
        {
            timer.SpecificTimes ??= new();
            ImGui.SameLine();
            if (BJBGui.Button("+ Add time")) { timer.SpecificTimes.Add(12 * 3600); SaveTimerChange(timer); }
        }
        ImGui.Indent(TimerIndent);
        if (BeginTimerFields("timer_timing"))
        {
            if (timer.Schedule == TimerSchedule.Interval)
            {
                TimerField("Interval");
                if (TimerTimeInput.Draw("interval", ref timer.IntervalSeconds, 1, 30 * 1440)) SaveTimerChange(timer);
                if (guided) _tutorial.Mark(Tour.TimerInterval);
                DrawOptionalTimerTime(timer, "Fit to", ref timer.FitToEnabled, ref timer.RoundSeconds, 1, 30 * 1440);
                if (guided) _tutorial.Mark(Tour.TimerFit);
                DrawOptionalTimerTime(timer, "Window (+/-)", ref timer.WindowEnabled, ref timer.WindowSeconds, 0, 1440);
                if (guided) _tutorial.Mark(Tour.TimerWindow);
            }
            else if (specific)
            {
                for (var index = 0; index < timer.SpecificTimes.Count; index++)
                {
                    ImGui.PushID(index);
                    TimerField($"Time {index + 1}");
                    var seconds = timer.SpecificTimes[index];
                    if (TimerTimeInput.Draw("time", ref seconds, 0, 1439))
                    {
                        timer.SpecificTimes[index] = seconds;
                        SaveTimerChange(timer);
                    }
                    ImGui.SameLine();
                    bool remove = TimerDeleteButton("specific_time");
                    ImGui.PopID();
                    if (remove)
                    {
                        timer.SpecificTimes.RemoveAt(index);
                        SaveTimerChange(timer);
                        break;
                    }
                }
            }
            else
            {
                TimerField("Event");
                TimerCombo("##event", ref timer.Situation, timer);
                if (guided) _tutorial.Mark(Tour.TimerEvent);
                if (timer.Situation == TimerSituation.PlayerCount)
                {
                    TimerField("Group player count");
                    if (TimerTimeInput.DrawNumber("group_player_count", ref timer.PlayerCount, 62f)) SaveTimerChange(timer);
                    if (guided) _tutorial.Mark(Tour.TimerGroupCount);
                }
                TimerField("Delay");
                if (TimerTimeInput.Draw("delay", ref timer.DelaySeconds, 0, 1440)) SaveTimerChange(timer);
                if (guided) _tutorial.Mark(Tour.TimerDelay);
                ImGui.TextDisabled("<s_t> = affected player, <s_a> = accumulated Gil or count");
            }
            ImGui.EndTable();
        }
        ImGui.Unindent(TimerIndent);
        if (guided && specific)
        {
            ImGui.EndGroup();
            _tutorial.Mark(Tour.TimerFixed);
        }
    }

    private void DrawOptionalTimerTime(TimerEntry timer, string label, ref bool enabled, ref int seconds, int min, int max)
    {
        TimerField(label);
        ImGui.PushID(label);
        ImGui.BeginGroup();
        if (TimerTimeInput.Draw("time", ref seconds, min, max, !enabled)) SaveTimerChange(timer);
        ImGui.SameLine();
        if (ImGui.Checkbox("##enabled", ref enabled)) SaveTimerChange(timer);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip($"Enable {label}");
        ImGui.EndGroup();
        ImGui.PopID();
    }

    private void DrawTimerActiveTimes(TimerEntry timer, bool guided)
    {
        TimerManager.EnsureActiveTimes(timer);
        TimerSection("Active times");
        ImGui.SameLine();
        if (BJBGui.Button("+ Add range"))
        {
            timer.ActiveTimes.Add(new TimerActiveRange());
            SaveTimerChange(timer);
        }
        if (guided) _tutorial.Mark(Tour.TimerHours);
        ImGui.Indent(TimerIndent);
        foreach (var range in timer.ActiveTimes.ToArray())
        {
            ImGui.PushID(range.Id);
            var open = false;
            var remove = false;
            if (ImGui.BeginTable("active_time_header", 3, ImGuiTableFlags.SizingStretchProp))
            {
                ImGui.TableSetupColumn("Enable", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
                ImGui.TableSetupColumn("Range", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("Delete", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                if (ImGui.Checkbox("##active", ref range.Enabled)) SaveTimerChange(timer);
                if (ImGui.IsItemHovered()) ImGui.SetTooltip("Enable active time");
                ImGui.TableNextColumn();
                var caption = FormatTimerRange(range.FromSeconds, range.DurationSeconds);
                if (guided) ImGui.SetNextItemOpen(true, ImGuiCond.Always);
                open = ImGui.CollapsingHeader($"{caption}###active_time_header");
                ImGui.TableNextColumn();
                remove = TimerDeleteButton("active_time");
                ImGui.EndTable();
            }
            if (remove)
            {
                timer.ActiveTimes.Remove(range);
                SaveTimerChange(timer);
                ImGui.PopID();
                continue;
            }
            if (open || guided)
            {
                if (guided) ImGui.BeginGroup();
                ImGui.Indent(TimerIndent);
                if (BeginTimerFields("range_fields"))
                {
                    TimerField("Start");
                    if (TimerTimeInput.Draw("active_start", ref range.FromSeconds, 0, 1439)) SaveTimerChange(timer);
                    TimerField("Duration");
                    if (TimerTimeInput.Draw("active_duration", ref range.DurationSeconds, 1, 1440)) SaveTimerChange(timer);
                    ImGui.EndTable();
                }
                ImGui.Unindent(TimerIndent);
                if (guided)
                {
                    ImGui.EndGroup();
                    _tutorial.Mark(Tour.TimerRange);
                }
            }
            ImGui.PopID();
        }
        ImGui.Unindent(TimerIndent);
    }

    private static string FormatTimerRange(int start, int duration)
    {
        var end = start + duration;
        var day = end >= 86400 ? " the next day" : "";
        return $"{FormatTimerTime(start)} to {FormatTimerTime(end % 86400)}{day} ({FormatTimerTime(duration)})";
    }

    private static string FormatTimerTime(int seconds)
    {
        seconds = Math.Clamp(seconds, 0, 86400);
        return $"{seconds / 3600:D2}:{seconds / 60 % 60:D2}";
    }

    private static bool TimerDeleteButton(string id)
    {
        var locked = !ImGui.GetIO().KeyCtrl;
        if (locked) ImGui.BeginDisabled();
        var clicked = BJBGui.Button($"X##{id}", new Vector2(ImGui.GetFrameHeight(), 0));
        if (locked) ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(locked ? "Hold Ctrl to delete" : "Delete");
        return clicked && !locked;
    }

    private void DrawTimerRules(TimerEntry timer, bool guided)
    {
        TimerManager.EnsureRules(timer);
        TimerSection("Conditions");
        ImGui.Indent(TimerIndent);
        DrawTimerRuleTable(timer, guided);
        ImGui.Unindent(TimerIndent);
    }

    private void DrawTimerRuleTable(TimerEntry timer, bool guided)
    {
        if (!ImGui.BeginTable("timer_rules", 3, ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.RowBg)) return;
        ImGui.TableSetupColumn("Condition", ImGuiTableColumnFlags.WidthFixed, TimerLabelWidth);
        ImGui.TableSetupColumn("Value", ImGuiTableColumnFlags.WidthFixed, 280f);
        ImGui.TableSetupColumn("Effect", ImGuiTableColumnFlags.WidthFixed, 245f);

        ImGui.TableNextRow();
        ImGui.TableNextColumn(); ImGui.TextUnformatted("If table is");
        var tableStart = ImGui.GetItemRectMin();
        ImGui.TableNextColumn();
        if (RuleChoice("open", timer.TableStateOpen, 86f)) { timer.TableStateOpen = true; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("closed", !timer.TableStateOpen, 86f)) { timer.TableStateOpen = false; SaveTimerChange(timer); }
        ImGui.TableNextColumn(); DrawRuleMode(timer, ref timer.TableRule, "table");
        var tableEnd = ImGui.GetItemRectMax();

        ImGui.TableNextRow();
        ImGui.TableNextColumn(); ImGui.TextUnformatted("If player count is");
        var playersStart = ImGui.GetItemRectMin();
        ImGui.TableNextColumn();
        if (RuleChoice("less than", timer.PlayersComparison == TimerCountComparison.LessThan, 86f))
        { timer.PlayersComparison = TimerCountComparison.LessThan; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("more than", timer.PlayersComparison == TimerCountComparison.MoreThan, 86f))
        { timer.PlayersComparison = TimerCountComparison.MoreThan; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (TimerTimeInput.DrawNumber("player_threshold", ref timer.PlayersThreshold, 62f)) SaveTimerChange(timer);
        ImGui.TableNextColumn(); DrawRuleMode(timer, ref timer.PlayersRule, "players");
        var playersEnd = ImGui.GetItemRectMax();

        ImGui.TableNextRow();
        ImGui.TableNextColumn(); ImGui.TextUnformatted("If stats are");
        var statsStart = ImGui.GetItemRectMin();
        ImGui.TableNextColumn();
        if (RuleChoice("started", timer.StatsStateStarted, 86f)) { timer.StatsStateStarted = true; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("not started", !timer.StatsStateStarted, 86f)) { timer.StatsStateStarted = false; SaveTimerChange(timer); }
        ImGui.TableNextColumn(); DrawRuleMode(timer, ref timer.StatsRule, "stats");
        var statsEnd = ImGui.GetItemRectMax();
        ImGui.EndTable();
        if (guided)
        {
            _tutorial.Mark(Tour.TimerTableRule, tableStart, tableEnd);
            _tutorial.Mark(Tour.TimerPlayersRule, playersStart, playersEnd);
            _tutorial.Mark(Tour.TimerStatsRule, statsStart, statsEnd);
        }
    }

    private static bool RuleChoice(string label, bool selected, float width)
    {
        if (selected) ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(.16f, .43f, .62f, 1f));
        var clicked = BJBGui.Button(label, new Vector2(width, 0));
        if (selected) ImGui.PopStyleColor();
        return clicked;
    }

    private void DrawRuleMode(TimerEntry timer, ref TimerRuleMode mode, string id)
    {
        ImGui.PushID(id);
        if (RuleChoice("---", mode == TimerRuleMode.Ignore, 62f)) { mode = TimerRuleMode.Ignore; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("Active", mode == TimerRuleMode.Active, 74f)) { mode = TimerRuleMode.Active; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("Inactive", mode == TimerRuleMode.Inactive, 78f)) { mode = TimerRuleMode.Inactive; SaveTimerChange(timer); }
        ImGui.PopID();
    }
}
