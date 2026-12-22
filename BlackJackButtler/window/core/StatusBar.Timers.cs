using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private readonly ConditionalWeakTable<TimerEntry, TimerTimelineRow> _timelineRows = new();
    private readonly List<TimerEntry> _statusTimers = new();

    private void DrawTimerStrip(float width, float height)
    {
        var now = DateTime.Now;
        var start = now.Date.AddHours(now.Hour / 8 * 8);
        var origin = ImGui.GetCursorScreenPos();
        var next = TimerManager.NextDue(_config, this, now);
        if (next is { } upcoming)
        {
            var seconds = Math.Max(0L, (long)Math.Ceiling((upcoming.Due - now).TotalSeconds));
            var time = $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
            var label = $"{time} - {upcoming.Timer.Name}";
            var scale = height / ImGui.GetTextLineHeight();
            var timeWidth = MathF.Ceiling(ImGui.CalcTextSize(time).X * scale);
            var labelWidth = MathF.Ceiling(ImGui.CalcTextSize(label).X * scale);
            var showName = labelWidth <= width * .35f;
            var textWidth = showName ? labelWidth : timeWidth;
            var gap = ImGui.GetStyle().ItemSpacing.X;
            if (width > textWidth + gap + 24f)
            {
                ImGui.GetWindowDrawList().AddText(ImGui.GetFont(), height, origin,
                    ImGui.GetColorU32(upcoming.Timer.Color), showName ? label : time, 0f);
                ImGui.Dummy(new Vector2(textWidth, height));
                if (ImGui.IsItemHovered()) ImGui.SetTooltip(label);
                ImGui.SameLine(0, gap);
                width -= textWidth + gap;
            }
        }

        _statusTimers.Clear();
        if (_config.Timers != null)
            foreach (var timer in _config.Timers)
                if (timer.Enabled && timer.IsAvailableAt(TimerHousingAddress))
                    _statusTimers.Add(timer);

        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize, 8f);
        if (ImGui.BeginChild("##timer_strip", new Vector2(width, height), false))
            DrawTimerTimeline(start, now, height);
        ImGui.EndChild();
        ImGui.PopStyleVar(2);
        if (_page == Page.Timers)
            _tutorial.Mark(Tour.Timeline, origin, ImGui.GetItemRectMax());
    }

    private void DrawTimerTimeline(DateTime start, DateTime now, float height)
    {
        var available = Math.Max(1f, ImGui.GetContentRegionAvail().X);
        var keyWidth = _statusTimers.Count > 0 && available > 24f ? 6f : 0f;
        var pos = ImGui.GetWindowPos() + new Vector2(keyWidth, 0);
        var width = available - keyWidth;
        var draw = ImGui.GetWindowDrawList();
        var even = ImGui.GetColorU32(new Vector4(.14f, .18f, .23f, 1));
        var odd = ImGui.GetColorU32(new Vector4(.10f, .13f, .17f, 1));
        for (int hour = 0; hour < 24; hour++)
            draw.AddRectFilled(pos + new Vector2(width * hour / 24, 0),
                pos + new Vector2(width * (hour + 1) / 24, height), hour % 2 == 0 ? even : odd);

        var rowHeight = Math.Max(3f, height / Math.Max(1, _statusTimers.Count));
        var top = ImGui.GetCursorScreenPos();
        ImGui.Dummy(new Vector2(available, Math.Max(height, rowHeight * _statusTimers.Count)));
        var hovered = ImGui.IsItemHovered();
        var mouse = ImGui.GetMousePos();
        string? hoveredName = null;
        for (int i = 0; i < _statusTimers.Count; i++)
        {
            var y = MathF.Round(top.Y + i * rowHeight);
            var bottom = MathF.Round(top.Y + (i + 1) * rowHeight);
            if (bottom <= pos.Y || y >= pos.Y + height) continue;

            var timer = _statusTimers[i];
            if (hovered && mouse.Y >= y && mouse.Y < bottom) hoveredName = timer.Name;
            var row = _timelineRows.GetOrCreateValue(timer);
            row.Update(timer, start, width);
            var color = ImGui.GetColorU32(timer.Color);
            // Event timers can have no scheduled marks at all.
            if (keyWidth > 0)
                draw.AddRectFilled(new Vector2(top.X, y), new Vector2(pos.X - 2, bottom), color);
            var tint = ImGui.GetColorU32(timer.Color with { W = timer.Color.W * .25f });
            foreach (var (left, right) in row.Bands)
                draw.AddRectFilled(new Vector2(pos.X + left, y), new Vector2(pos.X + right, bottom), row.Dense ? color : tint);
            foreach (var mark in row.Marks)
                draw.AddRectFilled(new Vector2(pos.X + mark, y), new Vector2(pos.X + mark + 1f, bottom), color);
        }

        var current = pos.X + (float)((now - start).TotalDays * width);
        draw.AddLine(new Vector2(current, pos.Y), new Vector2(current, pos.Y + height),
            ImGui.GetColorU32(new Vector4(1f, .5f, .12f, 1f)), 2f);
        if (hovered)
        {
            var time = start.AddDays(Math.Clamp((mouse.X - pos.X) / width, 0f, 1f));
            var name = hoveredName ?? "No active timers here";
            ImGui.SetTooltip(mouse.X < pos.X ? name : $"{name}   {time:HH:mm}");
        }
    }
}
