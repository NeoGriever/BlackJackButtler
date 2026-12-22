using System;
using System.Collections.Generic;

namespace BlackJackButtler.Windows;

// The schedule stays fixed until an edit, resize or the next eight-hour block.
internal sealed class TimerTimelineRow
{
    private DateTime start;
    private float width;
    internal readonly List<(float Left, float Right)> Bands = new();
    internal readonly List<float> Marks = new();
    internal bool Dense { get; private set; }

    internal void Update(TimerEntry timer, DateTime firstHour, float pixels)
    {
        if (start == firstHour && width == pixels) return;
        start = firstHour;
        width = pixels;
        Bands.Clear();
        Marks.Clear();
        TimerManager.EnsureActiveTimes(timer);
        var end = start.AddDays(1);
        var interval = Math.Max(1, timer.IntervalSeconds);
        var alwaysRounded = timer.FitToEnabled && (!timer.WindowEnabled || timer.WindowSeconds * 2 >= timer.RoundSeconds);
        var spacing = alwaysRounded ? Math.Max(interval, timer.RoundSeconds) : interval;
        Dense = timer.Schedule == TimerSchedule.Interval && spacing * (double)width < 2 * 86400;

        float X(DateTime time) => (float)((time - start).TotalDays * width);

        void AddInterval(DateTime anchor, DateTime? until)
        {
            if (timer.Schedule != TimerSchedule.Interval || anchor == default || anchor >= end) return;
            if (Dense)
            {
                if (until == null) Bands.Add((Math.Max(0, X(anchor)), width));
                return;
            }

            var first = Math.Max(0L, (long)Math.Floor((start - anchor).TotalSeconds / interval) - 1);
            var count = 86400 / interval + 3;
            for (var slot = first; slot < first + count; slot++)
            {
                var nominal = anchor.AddSeconds((double)slot * interval);
                var center = TimerManager.ProjectCenter(timer, nominal);
                if (center < start || center >= end || center < anchor || center >= until) continue;
                var x = X(center);
                if (Marks.Count == 0 || Marks[^1] != x) Marks.Add(x);
            }
        }

        if (timer.ActiveTimes.Count == 0)
            AddInterval(timer.Anchor, null);
        foreach (var range in timer.ActiveTimes)
        {
            if (!range.Enabled || range.DurationSeconds <= 0) continue;
            for (var day = -1; day <= 1; day++)
            {
                var from = start.Date.AddDays(day).AddSeconds(Math.Clamp(range.FromSeconds, 0, 86399));
                var until = from.AddSeconds(Math.Min(range.DurationSeconds, 86400));
                if (from >= end || until <= start) continue;
                Bands.Add((Math.Max(0, X(from)), Math.Min(width, X(until))));
                AddInterval(from, until);
            }
        }

        if (timer.Schedule == TimerSchedule.SpecificTime && timer.SpecificTimes != null)
            foreach (var second in timer.SpecificTimes)
            {
                var time = start.Date.AddSeconds(Math.Clamp(second, 0, 86399));
                if (time < start) time = time.AddDays(1);
                if (TimerManager.IsWithinHours(timer, time)) Marks.Add(X(time));
            }
    }
}
