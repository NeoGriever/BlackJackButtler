using System;
using System.Collections.Generic;
using System.Linq;
using BlackJackButtler.Windows;

namespace BlackJackButtler;

public static partial class TimerManager
{
    private sealed class ScheduleState
    {
        public string Signature = "";
        public DateTime LastObserved;
        public DateTime LastCenter;
        public int Revision;
    }

    private static readonly Dictionary<string, ScheduleState> ScheduleStates = new(StringComparer.Ordinal);

    private static string ScheduleSignature(TimerEntry timer)
    {
        EnsureActiveTimes(timer);
        EnsureRules(timer);
        return string.Join("|",
            timer.Enabled, timer.AddressEnabled, timer.HousingAddress, timer.ActivateOnEntry,
            timer.Schedule, timer.IntervalSeconds, timer.Anchor.Ticks,
            timer.FitToEnabled, timer.RoundSeconds, timer.WindowEnabled, timer.WindowSeconds,
            string.Join(",", timer.SpecificTimes ?? new List<int>()),
            string.Join(",", timer.ActiveTimes.Select(range =>
                $"{range.Id}:{range.Enabled}:{range.FromSeconds}:{range.DurationSeconds}")),
            timer.TableRule, timer.TableStateOpen, timer.PlayersRule, timer.PlayersComparison,
            timer.PlayersThreshold, timer.StatsRule, timer.StatsStateStarted,
            timer.Situation, timer.DelaySeconds, timer.PlayerCount,
            string.Join("", timer.Actions.Select(step => $"{(int)step.Action}:{step.Value?.Length}:{step.Value}")));
    }

    private static ScheduleState Observe(TimerEntry timer, DateTime now, out DateTime previous, out bool changed)
    {
        var signature = ScheduleSignature(timer);
        lock (Gate)
        {
            if (!ScheduleStates.TryGetValue(timer.Id, out var state))
            {
                state = new ScheduleState { Signature = signature, LastObserved = now, Revision = 1 };
                ScheduleStates[timer.Id] = state;
                previous = now;
                changed = true;
                return state;
            }
            previous = state.LastObserved;
            changed = state.Signature != signature;
            if (changed)
            {
                state.Signature = signature;
                state.Revision++;
                previous = now;
                foreach (var key in Pending.Keys.Where(key => key.StartsWith(timer.Id + ":", StringComparison.Ordinal)).ToArray())
                { Pending.Remove(key); LatestEventVersion.Remove(key); }
            }
            state.LastObserved = now;
            return state;
        }
    }

    internal static bool OnHousingAddressChanged(IEnumerable<TimerEntry> timers, string previous, string current)
    {
        bool changed = false;
        foreach (var timer in timers)
        {
            if (!timer.AddressEnabled) continue;
            bool matches = timer.MatchesAddress(current);
            if (matches == timer.MatchesAddress(previous)) continue;
            if (matches && timer.ActivateOnEntry && !timer.Enabled)
            {
                timer.Enabled = true;
                changed = true;
            }
            // Drop old events and queued actions, even if the player returns before the next tick.
            NoteEdited(timer);
        }
        return changed;
    }

    // Called at the edit site so a queued action cannot run between an edit and the next framework tick.
    public static void NoteEdited(TimerEntry timer)
    {
        var signature = ScheduleSignature(timer);
        lock (Gate)
        {
            if (ScheduleStates.TryGetValue(timer.Id, out var state))
            {
                state.Signature = signature;
                state.Revision++;
                state.LastObserved = DateTime.Now;
            }
            foreach (var key in Pending.Keys.Where(key => key.StartsWith(timer.Id + ":", StringComparison.Ordinal)).ToArray())
            { Pending.Remove(key); LatestEventVersion.Remove(key); }
        }
    }

    private static bool IsRevisionCurrent(string id, int revision)
    {
        lock (Gate)
            return ScheduleStates.TryGetValue(id, out var state) && state.Revision == revision;
    }

    public static (TimerEntry Timer, DateTime Due)? NextDue(Configuration config, BlackJackButtlerWindow window, DateTime now)
    {
        (TimerEntry Timer, DateTime Due)? next = null;
        foreach (var timer in (config.Timers ?? new List<TimerEntry>()).ToArray())
        {
            if (!MatchesCurrentRules(timer, window)) continue;
            DateTime? due = null;
            if (timer.Schedule == TimerSchedule.Situation)
            {
                lock (Gate)
                    foreach (var pending in Pending.Where(pair => pair.Key.StartsWith(timer.Id + ":", StringComparison.Ordinal)).Select(pair => pair.Value))
                    {
                        if (pending.QueuedVersion == pending.Version) continue;
                        var candidate = pending.Due > pending.RetryAt ? pending.Due : pending.RetryAt;
                        if (candidate < now) candidate = now;
                        if (IsWithinHours(timer, candidate) && (!due.HasValue || candidate < due)) due = candidate;
                    }
            }
            else if (timer.Schedule == TimerSchedule.SpecificTime)
            {
                for (var day = 0; day <= 1; day++)
                    foreach (var second in timer.SpecificTimes ?? new List<int>())
                    {
                        var candidate = now.Date.AddDays(day).AddSeconds(Math.Clamp(second, 0, 86399));
                        if (candidate <= now || !IsWithinHours(timer, candidate)) continue;
                        if (!due.HasValue || candidate < due) due = candidate;
                    }
            }
            else
            {
                EnsureActiveTimes(timer);
                if (timer.ActiveTimes.Count == 0)
                {
                    if (timer.Anchor != default) due = NextIntervalCenter(timer, timer.Anchor, null, now);
                }
                else
                {
                    foreach (var range in timer.ActiveTimes.Where(range => range.Enabled))
                        for (var day = -1; day <= 1; day++)
                        {
                            var start = now.Date.AddDays(day).AddSeconds(Math.Clamp(range.FromSeconds, 0, 86399));
                            var end = start.AddSeconds(Math.Clamp(range.DurationSeconds, 0, 86400));
                            if (end <= now) continue;
                            var candidate = NextIntervalCenter(timer, start, end, now);
                            if (candidate.HasValue && (!due.HasValue || candidate < due)) due = candidate;
                        }
                }
            }
            if (due.HasValue && (!next.HasValue || due.Value < next.Value.Due)) next = (timer, due.Value);
        }
        return next;
    }

    private static DateTime? NextIntervalCenter(TimerEntry timer, DateTime anchor, DateTime? end, DateTime now)
    {
        var interval = Math.Max(1, timer.IntervalSeconds);
        var first = Math.Max(0, (long)Math.Floor((now - anchor).TotalSeconds / interval) - 1);
        DateTime lastCenter = DateTime.MinValue;
        lock (Gate)
            if (ScheduleStates.TryGetValue(timer.Id, out var state))
                lastCenter = state.LastCenter;
        for (long slot = first; slot < first + 4096; slot++)
        {
            var nominal = anchor.AddSeconds(slot * (double)interval);
            if (end.HasValue && nominal >= end.Value.AddSeconds(Math.Max(1, timer.RoundSeconds))) break;
            var center = ProjectCenter(timer, nominal);
            if (center <= now || center <= lastCenter || center < anchor || (end.HasValue && center >= end.Value)
                || !IsWithinHours(timer, center)) continue;
            return center;
        }
        return null;
    }

    internal static DateTime ProjectCenter(TimerEntry timer, DateTime nominal)
    {
        if (!timer.FitToEnabled) return nominal;
        var round = Math.Max(1, timer.RoundSeconds);
        var rounded = nominal.Date.AddSeconds(
            Math.Round(nominal.TimeOfDay.TotalSeconds / round, MidpointRounding.AwayFromZero) * round);
        return !timer.WindowEnabled || Math.Abs((rounded - nominal).TotalSeconds) <= timer.WindowSeconds
            ? rounded : nominal;
    }

    private static IEnumerable<DateTime> IntervalAnchors(TimerEntry timer, DateTime now)
    {
        EnsureActiveTimes(timer);
        if (timer.ActiveTimes.Count == 0)
        {
            if (timer.Anchor != default) yield return timer.Anchor;
            yield break;
        }
        foreach (var range in timer.ActiveTimes.Where(range => range.Enabled))
        {
            var duration = Math.Clamp(range.DurationSeconds, 0, 86400);
            var today = now.Date.AddSeconds(Math.Clamp(range.FromSeconds, 0, 86399));
            if (now >= today && now < today.AddSeconds(duration)) yield return today;
            else
            {
                var yesterday = today.AddDays(-1);
                if (now >= yesterday && now < yesterday.AddSeconds(duration)) yield return yesterday;
            }
        }
    }

    private static IEnumerable<DateTime> CrossedCenters(TimerEntry timer, DateTime previous, DateTime now)
    {
        if (timer.Schedule == TimerSchedule.SpecificTime)
        {
            foreach (var second in timer.SpecificTimes ?? new List<int>())
            {
                var today = now.Date.AddSeconds(Math.Clamp(second, 0, 86399));
                if (today > previous && today <= now) yield return today;
                var yesterday = today.AddDays(-1);
                if (yesterday > previous && yesterday <= now) yield return yesterday;
            }
            yield break;
        }

        var interval = Math.Max(1, timer.IntervalSeconds);
        foreach (var anchor in IntervalAnchors(timer, now))
        {
            var index = (long)Math.Floor((now - anchor).TotalSeconds / interval);
            for (var offset = -1; offset <= 1; offset++)
            {
                var slot = index + offset;
                if (slot < 0) continue;
                var nominal = anchor.AddSeconds(slot * (double)interval);
                var center = ProjectCenter(timer, nominal);
                if (center > previous && center <= now && IsWithinHours(timer, center)) yield return center;
            }
        }
    }
}
