using System;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void SaveTimerChange(TimerEntry timer)
    {
        TimerManager.NoteEdited(timer);
        _save();
    }

    private void DrawTimerTiming(TimerEntry timer)
    {
        if (timer.Schedule == TimerSchedule.Interval)
        {
            const float gap = 18f;
            var columns = Math.Clamp((int)((ImGui.GetContentRegionAvail().X + gap) / (TimerTimeInput.Width + gap)), 1, 3);
            var rowHeight = ImGui.GetFrameHeight() + 5f + TimerTimeInput.Height + 9f;
            var origin = ImGui.GetCursorPos();
            ImGui.BeginGroup();
            for (var index = 0; index < 3; index++)
            {
                var x = index % columns * (TimerTimeInput.Width + gap);
                var y = index / columns * rowHeight;
                ImGui.SetCursorPos(origin + new Vector2(x, y));
                if (index == 0)
                {
                    ImGui.TextUnformatted("Interval:");
                    if (timer.IntervalSeconds < 10)
                    {
                        ImGui.SameLine();
                        ImGui.TextColored(new Vector4(1f, .7f, .15f, 1f), "!");
                        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Interval below 10 seconds");
                    }
                }
                else
                {
                    if (index == 1)
                    {
                        if (ImGui.Checkbox("##fit_to", ref timer.FitToEnabled)) SaveTimerChange(timer);
                        ImGui.SameLine(); ImGui.TextUnformatted("Fit to:");
                    }
                    else
                    {
                        if (ImGui.Checkbox("##window_enabled", ref timer.WindowEnabled)) SaveTimerChange(timer);
                        ImGui.SameLine(); ImGui.TextUnformatted("Window (+/-):");
                    }
                }

                ImGui.SetCursorPos(origin + new Vector2(x, y + ImGui.GetFrameHeight() + 5f));
                if (index == 0)
                {
                    if (TimerTimeInput.Draw("interval", ref timer.IntervalSeconds, 1, 86400 * 30))
                    {
                        SaveTimerChange(timer);
                    }
                }
                else if (index == 1)
                {
                    if (TimerTimeInput.Draw("fit_to", ref timer.RoundSeconds, 1, 86400 * 30, !timer.FitToEnabled)) SaveTimerChange(timer);
                }
                else if (TimerTimeInput.Draw("window", ref timer.WindowSeconds, 0, 86400, !timer.WindowEnabled)) SaveTimerChange(timer);
            }
            ImGui.EndGroup();
            return;
        }

        if (timer.Schedule == TimerSchedule.SpecificTime)
        {
            timer.SpecificTimes ??= new();
            ImGui.TextUnformatted("Times:");
            ImGui.SameLine();
            if (ImGui.SmallButton("+##specific_time")) { timer.SpecificTimes.Add(12 * 3600); SaveTimerChange(timer); }
            for (var index = 0; index < timer.SpecificTimes.Count; index++)
            {
                ImGui.PushID(index);
                ImGui.TextUnformatted($"Time {index + 1}:");
                ImGui.SameLine();
                if (TimerDeleteButton("specific_time"))
                {
                    timer.SpecificTimes.RemoveAt(index);
                    SaveTimerChange(timer);
                    ImGui.PopID();
                    break;
                }
                var seconds = timer.SpecificTimes[index];
                if (TimerTimeInput.Draw("time", ref seconds, 0, 86399))
                {
                    timer.SpecificTimes[index] = seconds;
                    SaveTimerChange(timer);
                }
                ImGui.PopID();
            }
            return;
        }

        TimerCombo("Event", ref timer.Situation, timer);
        if (timer.Situation == TimerSituation.PlayerCount)
        {
            ImGui.TextUnformatted("Group player count:");
            ImGui.SameLine();
            if (TimerTimeInput.DrawNumber("group_player_count", ref timer.PlayerCount, 62f)) SaveTimerChange(timer);
        }
        ImGui.TextUnformatted("Delay:");
        if (TimerTimeInput.Draw("delay", ref timer.DelaySeconds, 0, 86400)) SaveTimerChange(timer);
        ImGui.TextDisabled("<s_t> = affected player, <s_a> = accumulated Gil or count");
    }

    private void DrawTimerActiveTimes(TimerEntry timer)
    {
        TimerManager.EnsureActiveTimes(timer);
        ImGui.Spacing();
        ImGui.TextUnformatted("Active times:");
        ImGui.SameLine();
        if (ImGui.SmallButton("+##active_time"))
        {
            timer.ActiveTimes.Add(new TimerActiveRange());
            SaveTimerChange(timer);
        }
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
                var caption = $"From {FormatTimerTime(range.FromSeconds)} for {FormatTimerTime(range.DurationSeconds)}";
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
            if (open)
            {
                ImGui.BeginGroup();
                ImGui.TextUnformatted("Start:");
                if (TimerTimeInput.Draw("active_start", ref range.FromSeconds, 0, 86399)) SaveTimerChange(timer);
                ImGui.EndGroup();
                if (ImGui.GetContentRegionAvail().X >= TimerTimeInput.Width + 22f)
                    ImGui.SameLine(0f, 22f);
                ImGui.BeginGroup();
                ImGui.TextUnformatted("Duration:");
                if (TimerTimeInput.Draw("active_duration", ref range.DurationSeconds, 1, 86400)) SaveTimerChange(timer);
                ImGui.EndGroup();
            }
            ImGui.PopID();
        }
    }

    private static string FormatTimerTime(int seconds)
    {
        seconds = Math.Clamp(seconds, 0, 86400);
        return $"{seconds / 3600:D2}:{seconds / 60 % 60:D2}:{seconds % 60:D2}";
    }

    private static bool TimerDeleteButton(string id)
    {
        var locked = !ImGui.GetIO().KeyCtrl;
        if (locked) ImGui.BeginDisabled();
        var clicked = ImGui.Button($"D##{id}", new Vector2(ImGui.GetFrameHeight(), 0));
        if (locked) ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(locked ? "Hold Ctrl to delete" : "Delete");
        return clicked && !locked;
    }

    private void DrawTimerRules(TimerEntry timer)
    {
        TimerManager.EnsureRules(timer);
        ImGui.Spacing();
        ImGui.TextUnformatted("Settings:");
        if (!ImGui.BeginTable("timer_rules", 3, ImGuiTableFlags.SizingFixedFit)) return;
        ImGui.TableSetupColumn("Condition", ImGuiTableColumnFlags.WidthFixed, 165f);
        ImGui.TableSetupColumn("Value", ImGuiTableColumnFlags.WidthFixed, 280f);
        ImGui.TableSetupColumn("Effect", ImGuiTableColumnFlags.WidthFixed, 245f);

        ImGui.TableNextRow();
        ImGui.TableNextColumn(); ImGui.TextUnformatted("If table is");
        ImGui.TableNextColumn();
        if (RuleChoice("open", timer.TableStateOpen, 86f)) { timer.TableStateOpen = true; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("closed", !timer.TableStateOpen, 86f)) { timer.TableStateOpen = false; SaveTimerChange(timer); }
        ImGui.TableNextColumn(); DrawRuleMode(timer, ref timer.TableRule, "table");

        ImGui.TableNextRow();
        ImGui.TableNextColumn(); ImGui.TextUnformatted("If players count is");
        ImGui.TableNextColumn();
        if (RuleChoice("less than", timer.PlayersComparison == TimerCountComparison.LessThan, 86f))
        { timer.PlayersComparison = TimerCountComparison.LessThan; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("more than", timer.PlayersComparison == TimerCountComparison.MoreThan, 86f))
        { timer.PlayersComparison = TimerCountComparison.MoreThan; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (TimerTimeInput.DrawNumber("player_threshold", ref timer.PlayersThreshold, 62f)) SaveTimerChange(timer);
        ImGui.TableNextColumn(); DrawRuleMode(timer, ref timer.PlayersRule, "players");

        ImGui.TableNextRow();
        ImGui.TableNextColumn(); ImGui.TextUnformatted("If stats are");
        ImGui.TableNextColumn();
        if (RuleChoice("started", timer.StatsStateStarted, 86f)) { timer.StatsStateStarted = true; SaveTimerChange(timer); }
        ImGui.SameLine();
        if (RuleChoice("not started", !timer.StatsStateStarted, 86f)) { timer.StatsStateStarted = false; SaveTimerChange(timer); }
        ImGui.TableNextColumn(); DrawRuleMode(timer, ref timer.StatsRule, "stats");
        ImGui.EndTable();
    }

    private static bool RuleChoice(string label, bool selected, float width)
    {
        if (selected) ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(.16f, .43f, .62f, 1f));
        var clicked = ImGui.Button(label, new Vector2(width, 0));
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
