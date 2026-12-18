using System;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private string _timerFilter = "";

    private void DrawTimersPage()
    {
        _config.Timers ??= new();
        DrawTimerTimeline();
        ImGui.Separator();
        ImGui.TextUnformatted("Timers");
        ImGui.SameLine();
        ImGui.TextDisabled($"({_config.Timers.Count})");
        ImGui.SameLine();
        if (ImGui.Button("+ Create"))
        {
            _config.Timers.Add(new TimerEntry { Color = HsvToRgba(Random.Shared.NextSingle(), 0.65f, 0.9f) });
            _save();
        }
        const float filterWidth = 180f;
        ImGui.SameLine();
        var filterTotalWidth = filterWidth + ImGui.CalcTextSize("Filter").X + ImGui.GetStyle().ItemSpacing.X;
        var filterStartX = ImGui.GetWindowContentRegionMax().X - filterTotalWidth;
        if (ImGui.GetCursorPosX() > filterStartX)
            ImGui.NewLine();
        ImGui.SetCursorPosX(Math.Max(ImGui.GetCursorPosX(), filterStartX));
        ImGui.TextUnformatted("Filter");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(filterWidth);
        ImGui.InputText("##timer_filter", ref _timerFilter, 128);
        ImGui.Spacing();
        foreach (var timer in _config.Timers.ToArray())
        {
            if (!timer.Name.Contains(_timerFilter, StringComparison.OrdinalIgnoreCase)) continue;
            ImGui.PushID(timer.Id);
            var open = false;
            var deleteTimer = false;
            if (ImGui.BeginTable("timer_header", 4, ImGuiTableFlags.SizingStretchProp))
            {
                ImGui.TableSetupColumn("Color", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
                ImGui.TableSetupColumn("Enable", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
                ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("Delete", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                var color = timer.Color;
                if (ImGui.ColorEdit4("##timer_color", ref color, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.AlphaBar))
                { timer.Color = color; _save(); }
                ImGui.TableNextColumn();
                if (ImGui.Checkbox("##enabled", ref timer.Enabled)) SaveTimerChange(timer);
                if (ImGui.IsItemHovered()) ImGui.SetTooltip("Enable");
                ImGui.TableNextColumn();
                ImGui.PushStyleColor(ImGuiCol.Header, new Vector4(color.X * .45f, color.Y * .45f, color.Z * .45f, .9f));
                open = ImGui.CollapsingHeader($"{timer.Name}###header");
                ImGui.PopStyleColor();
                ImGui.TableNextColumn();
                deleteTimer = TimerDeleteButton("timer");
                ImGui.EndTable();
            }
            if (deleteTimer)
            {
                _config.Timers.Remove(timer);
                _save();
                ImGui.PopID();
                continue;
            }
            if (open)
            {
                if (ImGui.InputText("Name", ref timer.Name, 128)) _save();
                TimerCombo("Schedule", ref timer.Schedule, timer);
                DrawTimerTiming(timer);
                DrawTimerActiveTimes(timer);
                DrawTimerRules(timer);
                TimerCombo("Action", ref timer.Action, timer);
                if (timer.Action == TimerAction.Command || timer.Action == TimerAction.CustomButton || timer.Action == TimerAction.SystemEvent)
                {
                    var groups = timer.Action == TimerAction.CustomButton ? _config.CustomCommandGroups : _config.CommandGroups;
                    ImGui.SetNextItemWidth(220f);
                    if (ImGui.BeginCombo("Select", timer.ActionValue))
                    {
                        foreach (var group in groups)
                            if (ImGui.Selectable(group.Name, timer.ActionValue == group.Name)) { timer.ActionValue = group.Name; SaveTimerChange(timer); }
                        if (timer.Action == TimerAction.SystemEvent && ImGui.Selectable("Payout", timer.ActionValue == "Payout")) { timer.ActionValue = "Payout"; SaveTimerChange(timer); }
                        ImGui.EndCombo();
                    }
                }
                if (timer.Action == TimerAction.Chat || timer.Action == TimerAction.Command || timer.Action == TimerAction.SystemEvent)
                    if (ImGui.InputText("Text / name", ref timer.ActionValue, 512)) SaveTimerChange(timer);
                if (ImGui.Button("Try")) TimerManager.Try(_config, timer);
                ImGui.SameLine();
                var index = _config.Timers.IndexOf(timer);
                if (ImGui.Button("Up") && index > 0) { _config.Timers.RemoveAt(index); _config.Timers.Insert(index - 1, timer); _save(); }
                ImGui.SameLine();
                if (ImGui.Button("Down") && index < _config.Timers.Count - 1) { _config.Timers.RemoveAt(index); _config.Timers.Insert(index + 1, timer); _save(); }
            }
            ImGui.PopID();
        }
    }

    private void TimerCombo<T>(string label, ref T value, TimerEntry? timer = null) where T : struct, Enum
    {
        ImGui.SetNextItemWidth(220f);
        if (!ImGui.BeginCombo(label, value.ToString())) return;
        foreach (var option in Enum.GetValues<T>())
            if (ImGui.Selectable(option.ToString(), option.Equals(value)))
            { value = option; if (timer != null) SaveTimerChange(timer); else _save(); }
        ImGui.EndCombo();
    }

    private void DrawTimerTimeline()
    {
        var enabled = _config.Timers.Where(t => t.Enabled && t.Name.Contains(_timerFilter, StringComparison.OrdinalIgnoreCase)).ToArray();
        var now = DateTime.Now;
        var start = now.Date.AddHours(now.Hour / 8 * 8);
        const float rowHeight = 5f;
        var barsHeight = Math.Min(150f, enabled.Length * rowHeight);
        var hasScrollbar = enabled.Length * rowHeight > 150f;
        DrawTimerTimelineHeader(start, now, hasScrollbar);
        if (enabled.Length == 0) return;
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() - ImGui.GetStyle().ItemSpacing.Y);
        ImGui.BeginChild("timer_timeline_bars", new Vector2(0, barsHeight), false);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, Vector2.Zero);
        var width = Math.Max(1f, ImGui.GetContentRegionAvail().X);
        var draw = ImGui.GetWindowDrawList();
        foreach (var timer in enabled)
        {
            ImGui.PushID(timer.Id);
            var pos = ImGui.GetCursorScreenPos();
            var color = ImGui.ColorConvertFloat4ToU32(timer.Color);
            draw.AddRectFilled(pos, pos + new Vector2(width, 5), ImGui.ColorConvertFloat4ToU32(new Vector4(.18f, .18f, .18f, 1)));
            // The active range stays visible even when the marks are sparse.
            if (timer.RestrictHours)
            {
                var runStart = -1;
                var band = ImGui.ColorConvertFloat4ToU32(new Vector4(timer.Color.X, timer.Color.Y, timer.Color.Z, .24f));
                for (var x = 0; x <= (int)width; x++)
                {
                    var active = x < width && TimerManager.IsWithinHours(timer, start.AddSeconds((x + .5) * 86400d / width));
                    if (active && runStart < 0) runStart = x;
                    if (!active && runStart >= 0)
                    {
                        draw.AddRectFilled(pos + new Vector2(runStart, 0), pos + new Vector2(x, 5), band);
                        runStart = -1;
                    }
                }
            }
            if (timer.Schedule != TimerSchedule.Situation)
            {
                var step = timer.Schedule == TimerSchedule.SpecificTime ? 86400 : Math.Max(1, timer.IntervalSeconds);
                var pixelSeconds = 86400d / width;
                var allEventsFit = timer.Schedule == TimerSchedule.Interval && timer.FitToEnabled
                    && (!timer.WindowEnabled || timer.WindowSeconds * 2 >= timer.RoundSeconds);
                var visibleStep = allEventsFit ? Math.Max(step, Math.Max(1, timer.RoundSeconds)) : step;
                var dense = visibleStep < pixelSeconds * 2;
                if (dense)
                {
                    var runStart = -1;
                    for (var x = 0; x <= (int)width; x++)
                    {
                        var active = x < width && TimerManager.IsWithinHours(timer, start.AddSeconds((x + .5) * pixelSeconds));
                        if (active && runStart < 0) runStart = x;
                        if (!active && runStart >= 0)
                        {
                            draw.AddRectFilled(pos + new Vector2(runStart, 0), pos + new Vector2(x, 5), color);
                            runStart = -1;
                        }
                    }
                }
                else
                {
                    var origins = new System.Collections.Generic.List<(DateTime Start, DateTime? End)>();
                    if (timer.Schedule == TimerSchedule.SpecificTime)
                    {
                        foreach (var second in timer.SpecificTimes ?? new())
                            origins.Add((start.Date.AddSeconds(second), null));
                    }
                    else
                    {
                        TimerManager.EnsureActiveTimes(timer);
                        if (timer.ActiveTimes.Count == 0)
                        {
                            if (timer.Anchor != default) origins.Add((timer.Anchor, null));
                        }
                        else
                        {
                            foreach (var range in timer.ActiveTimes.Where(range => range.Enabled))
                                for (var day = -1; day <= 1; day++)
                                {
                                    var rangeStart = start.Date.AddDays(day).AddSeconds(Math.Clamp(range.FromSeconds, 0, 86399));
                                    var rangeEnd = rangeStart.AddSeconds(Math.Clamp(range.DurationSeconds, 0, 86400));
                                    if (rangeStart < start.AddDays(1) && rangeEnd > start)
                                        origins.Add((rangeStart, rangeEnd));
                                }
                        }
                    }
                    foreach (var (origin, rangeEnd) in origins)
                    {
                        var first = (int)Math.Floor((start - origin).TotalSeconds / step) - 1;
                        var count = Math.Min(86400 / step + 3, 86403);
                        for (var n = first; n < first + count; n++)
                        {
                            if (timer.Schedule == TimerSchedule.Interval && n < 0) continue;
                            var when = origin.AddSeconds((double)n * step);
                            if (timer.Schedule == TimerSchedule.Interval)
                            {
                                var rounded = when.Date.AddSeconds(Math.Round(when.TimeOfDay.TotalSeconds / Math.Max(1, timer.RoundSeconds), MidpointRounding.AwayFromZero) * Math.Max(1, timer.RoundSeconds));
                                if (timer.FitToEnabled
                                    && (!timer.WindowEnabled || Math.Abs((rounded - when).TotalSeconds) <= timer.WindowSeconds))
                                    when = rounded;
                            }
                            if (rangeEnd.HasValue && (when < origin || when >= rangeEnd.Value)) continue;
                            if (when < start || when >= start.AddDays(1) || !TimerManager.IsWithinHours(timer, when)) continue;
                            var x = (float)((when - start).TotalSeconds / 86400 * width);
                            draw.AddRectFilled(pos + new Vector2(x, 0), pos + new Vector2(Math.Min(width, x + 1), 5), color);
                        }
                    }
                }
            }
            ImGui.InvisibleButton("##timeline_bar", new Vector2(width, 5));
            if (ImGui.IsItemHovered()) ImGui.SetTooltip(timer.Name);
            ImGui.PopID();
        }
        ImGui.PopStyleVar();
        ImGui.EndChild();
    }

    private void DrawTimerTimelineHeader(DateTime start, DateTime now, bool hasScrollbar)
    {
        var bandHeight = ImGui.GetTextLineHeight() + 8f;
        var pos = ImGui.GetCursorScreenPos();
        var width = Math.Max(1f, ImGui.GetContentRegionAvail().X - (hasScrollbar ? ImGui.GetStyle().ScrollbarSize : 0f));
        var hourWidth = width / 24f;
        var labelEvery = Math.Max(1, (int)Math.Ceiling((ImGui.CalcTextSize("00").X + 6f) / hourWidth));
        var draw = ImGui.GetWindowDrawList();
        for (var hourIndex = 0; hourIndex < 24; hourIndex++)
        {
            var clockHour = (start.Hour + hourIndex) % 24;
            var firstHalf = clockHour < 12;
            var shade = hourIndex % 2 == 0;
            var fill = firstHalf
                ? (shade ? new Vector4(.17f, .29f, .43f, 1f) : new Vector4(.13f, .24f, .37f, 1f))
                : (shade ? new Vector4(.34f, .22f, .42f, 1f) : new Vector4(.28f, .18f, .36f, 1f));
            var left = pos.X + hourIndex * hourWidth;
            var right = pos.X + (hourIndex + 1) * hourWidth;
            draw.AddRectFilled(new Vector2(left, pos.Y), new Vector2(right, pos.Y + bandHeight), ImGui.ColorConvertFloat4ToU32(fill));
            if (clockHour == 0 || clockHour == 12)
                draw.AddLine(new Vector2(left, pos.Y), new Vector2(left, pos.Y + bandHeight), ImGui.ColorConvertFloat4ToU32(new Vector4(1f, .78f, .34f, 1f)), 2f);
            else
                draw.AddLine(new Vector2(left, pos.Y), new Vector2(left, pos.Y + bandHeight), ImGui.ColorConvertFloat4ToU32(new Vector4(1f, 1f, 1f, .18f)));
            if (clockHour % labelEvery == 0 || clockHour == 0 || clockHour == 12)
                draw.AddText(new Vector2(left + 3f, pos.Y + 4f), ImGui.ColorConvertFloat4ToU32(Vector4.One), $"{clockHour:00}");
        }
        var currentX = pos.X + (float)((now - start).TotalSeconds / 86400d * width);
        draw.AddLine(new Vector2(currentX, pos.Y), new Vector2(currentX, pos.Y + bandHeight), ImGui.ColorConvertFloat4ToU32(new Vector4(1f, .5f, .12f, 1f)), 2f);
        ImGui.Dummy(new Vector2(width, bandHeight));
    }
}
