using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BlackJackButtler.Windows;
using BlackJackButtler.Chat;

namespace BlackJackButtler;

public enum TimerSchedule { Interval, SpecificTime, Situation }
public enum TimerSituation { PlayerCount, PlayerJoined, PlayerAction, Trade, Withdraw, PlayerLeft }
public enum TimerAction { Command, CustomButton, SystemEvent, PayoutAll, Chat }
public enum TimerRuleMode { Ignore, Active, Inactive }
public enum TimerCountComparison { LessThan, MoreThan }

[Serializable]
public sealed class TimerActiveRange
{
    public string Id = Guid.NewGuid().ToString("N");
    public bool Enabled = true;
    public int FromSeconds;
    public int DurationSeconds = 3600;
}

[Serializable]
public sealed class TimerEntry
{
    public string Id = Guid.NewGuid().ToString("N");
    public string Name = "New Timer";
    public bool Enabled = true;
    public System.Numerics.Vector4 Color = new(0.35f, 0.7f, 1f, 1f);
    public TimerSchedule Schedule;
    public TimerSituation Situation;
    public TimerAction Action = TimerAction.Chat;
    public string ActionValue = "/echo Timer event";
    public int IntervalSeconds = 1800;
    public DateTime Anchor = DateTime.Now;
    public bool FitToEnabled = true;
    public int RoundSeconds = 1800;
    public bool WindowEnabled = true;
    public int WindowSeconds = 300;
    public List<int> SpecificTimes = new() { 12 * 3600 };
    public int DelaySeconds = 3;
    public int PlayerCount = 1;
    public bool RestrictHours;
    public int ActiveFromSeconds;
    // -1 preserves the former start/end setting when loading existing timers.
    public int ActiveDurationSeconds = -1;
    public bool ActiveDurationIsExclusive;
    public int ActiveUntilSeconds = 86399;
    public List<TimerActiveRange> ActiveTimes = new();
    public bool ActiveTimesMigrated;
    public int TableCondition; // 0 any, 1 open, 2 closed
    public int PlayersCondition; // 0 any, 1 present, 2 absent
    public int StatsCondition; // 0 any, 1 running, 2 stopped
    public bool RulesMigrated;
    public bool TableStateOpen = true;
    public TimerRuleMode TableRule;
    public TimerCountComparison PlayersComparison = TimerCountComparison.MoreThan;
    public int PlayersThreshold;
    public TimerRuleMode PlayersRule;
    public bool StatsStateStarted = true;
    public TimerRuleMode StatsRule;
}

public static partial class TimerManager
{
    private sealed class PendingEvent
    {
        public DateTime Due;
        public DateTime RetryAt;
        public long Amount;
        public string Target = "";
        public int Version;
        public int QueuedVersion;
    }
    private static readonly object Gate = new();
    private static readonly Dictionary<string, PendingEvent> Pending = new();
    private static int _previousPlayerCount = -1;
    private static readonly AsyncLocal<(string Target, long Amount)?> Context = new();
    public static string ReplaceSituationTokens(string message) => message
        .Replace("<s_t>", Context.Value?.Target ?? "", StringComparison.OrdinalIgnoreCase)
        .Replace("<s_a>", Context.Value is { } current && current.Amount != 0 ? current.Amount.ToString() : "", StringComparison.OrdinalIgnoreCase);
    private static int _eventVersion;
    private static readonly Dictionary<string, int> LatestEventVersion = new();

    public static bool IsWithinHours(TimerEntry timer, DateTime now)
    {
        EnsureActiveTimes(timer);
        if (timer.ActiveTimes.Count == 0) return true;
        var second = (int)now.TimeOfDay.TotalSeconds;
        return timer.ActiveTimes.Any(range => range.Enabled
            && (second - Math.Clamp(range.FromSeconds, 0, 86399) + 86400) % 86400
               < Math.Clamp(range.DurationSeconds, 0, 86400));
    }

    public static void EnsureActiveTimes(TimerEntry timer)
    {
        timer.ActiveTimes ??= new List<TimerActiveRange>();
        if (timer.ActiveTimesMigrated) return;
        if (timer.RestrictHours && timer.ActiveTimes.Count == 0)
            timer.ActiveTimes.Add(new TimerActiveRange
            {
                FromSeconds = timer.ActiveFromSeconds,
                DurationSeconds = GetActiveDurationSeconds(timer),
            });
        timer.ActiveTimesMigrated = true;
    }

    public static void EnsureRules(TimerEntry timer)
    {
        if (timer.RulesMigrated) return;
        if (timer.TableCondition != 0)
        {
            timer.TableStateOpen = timer.TableCondition == 1;
            timer.TableRule = TimerRuleMode.Active;
        }
        if (timer.PlayersCondition != 0)
        {
            timer.PlayersComparison = TimerCountComparison.MoreThan;
            timer.PlayersThreshold = 0;
            timer.PlayersRule = timer.PlayersCondition == 1 ? TimerRuleMode.Active : TimerRuleMode.Inactive;
        }
        if (timer.StatsCondition != 0)
        {
            timer.StatsStateStarted = timer.StatsCondition == 1;
            timer.StatsRule = TimerRuleMode.Active;
        }
        timer.RulesMigrated = true;
    }

    public static int GetActiveDurationSeconds(TimerEntry timer)
    {
        if (timer.ActiveDurationSeconds >= 0)
        {
            var duration = Math.Clamp(timer.ActiveDurationSeconds, 0, 86400);
            // Earlier versions copied an inclusive end time into the duration field.
            if (!timer.ActiveDurationIsExclusive && timer.ActiveUntilSeconds != 86399
                && duration == GetLegacyInclusiveDuration(timer))
                duration--;
            return duration;
        }
        if (timer.ActiveFromSeconds == 0 && timer.ActiveUntilSeconds == 86399)
            return 86400;
        return Math.Max(0, GetLegacyInclusiveDuration(timer) - 1);
    }

    private static int GetLegacyInclusiveDuration(TimerEntry timer)
    {
        var from = Math.Clamp(timer.ActiveFromSeconds, 0, 86399);
        var until = Math.Clamp(timer.ActiveUntilSeconds, 0, 86399);
        return until >= from ? until - from + 1 : 86400 - from + until + 1;
    }

    private static bool CanRun(TimerEntry timer, BlackJackButtlerWindow window, DateTime now)
    {
        return MatchesCurrentRules(timer, window) && IsWithinHours(timer, now);
    }

    private static bool MatchesCurrentRules(TimerEntry timer, BlackJackButtlerWindow window)
    {
        EnsureRules(timer);
        var count = window.GetPlayers().Count(p => p.IsActivePlayer && !p.IsDealer);
        var tableMatch = window.IsRecognitionActive == timer.TableStateOpen;
        var playersMatch = timer.PlayersComparison == TimerCountComparison.LessThan
            ? count < timer.PlayersThreshold : count > timer.PlayersThreshold;
        var statsMatch = StatsManager.IsRunning == timer.StatsStateStarted;
        return timer.Enabled
            && MatchesRule(timer.TableRule, tableMatch)
            && MatchesRule(timer.PlayersRule, playersMatch)
            && MatchesRule(timer.StatsRule, statsMatch);
    }

    private static bool MatchesRule(TimerRuleMode rule, bool condition)
        => rule == TimerRuleMode.Ignore || (rule == TimerRuleMode.Active) == condition;

    public static void Tick(Configuration config, BlackJackButtlerWindow window)
    {
        var now = DateTime.Now;
        var timers = config.Timers ?? new List<TimerEntry>();
        var count = window.GetPlayers().Count(p => p.IsInParty && !p.IsDealer && !p.IsImaginaryPlayer);
        if (_previousPlayerCount >= 0 && count != _previousPlayerCount)
            Event(config, TimerSituation.PlayerCount, "", count);
        _previousPlayerCount = count;

        lock (Gate)
        {
            var activeIds = timers.Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
            foreach (var key in LatestEventVersion.Keys.Where(key => !activeIds.Contains(key.Split(':')[0])).ToArray())
            { LatestEventVersion.Remove(key); Pending.Remove(key); }
            foreach (var id in ScheduleStates.Keys.Where(id => !activeIds.Contains(id)).ToArray())
                ScheduleStates.Remove(id);
        }
        foreach (var timer in timers.ToArray())
        {
            var state = Observe(timer, now, out var previous, out var changed);
            if (!CanRun(timer, window, now))
            {
                lock (Gate)
                    foreach (var key in Pending.Keys.Where(k => k.StartsWith(timer.Id + ":", StringComparison.Ordinal)).ToArray())
                    { Pending.Remove(key); LatestEventVersion.Remove(key); }
                continue;
            }
            if (timer.Schedule == TimerSchedule.Situation)
            {
                var ready = new List<(string Key, string Target, long Amount, int Version)>();
                lock (Gate)
                {
                    foreach (var pair in Pending.Where(x => x.Key.StartsWith(timer.Id + ":", StringComparison.Ordinal)).ToArray())
                    {
                        if (now < pair.Value.Due || now < pair.Value.RetryAt
                            || pair.Value.QueuedVersion == pair.Value.Version) continue;
                        ready.Add((pair.Key, pair.Value.Target, pair.Value.Amount, pair.Value.Version));
                    }
                }
                foreach (var pending in ready)
                {
                    bool Claim()
                    {
                        lock (Gate)
                        {
                            if (!Pending.TryGetValue(pending.Key, out var current)
                                || current.Version != pending.Version) return false;
                            Pending.Remove(pending.Key);
                            LatestEventVersion.Remove(pending.Key);
                            return true;
                        }
                    }
                    void Completed()
                    {
                        lock (Gate)
                            if (Pending.TryGetValue(pending.Key, out var current)
                                && current.Version == pending.Version)
                                current.QueuedVersion = 0;
                    }
                    var accepted = Queue(config, window, timer, pending.Target, pending.Amount, DateTime.MaxValue,
                        () => { lock (Gate) return LatestEventVersion.TryGetValue(pending.Key, out var latest) && latest == pending.Version; },
                        claim: Claim, onCompleted: Completed);
                    lock (Gate)
                    {
                        if (!Pending.TryGetValue(pending.Key, out var current)
                            || current.Version != pending.Version) continue;
                        if (accepted) current.QueuedVersion = pending.Version;
                        else current.RetryAt = now.AddSeconds(1);
                    }
                }
                continue;
            }
            if (changed) continue;
            var tolerance = timer.Schedule == TimerSchedule.SpecificTime ? 2
                : timer.WindowEnabled ? Math.Max(1, timer.WindowSeconds) : 1;
            foreach (var center in CrossedCenters(timer, previous, now).Distinct().OrderBy(x => x))
            {
                if (now > center.AddSeconds(tolerance)) continue;
                if (state.LastCenter >= center) continue;
                state.LastCenter = center;
                var revision = state.Revision;
                Queue(config, window, timer, "", 0, center.AddSeconds(tolerance),
                    () => IsRevisionCurrent(timer.Id, revision));
            }
        }
    }

    public static void Event(Configuration config, TimerSituation situation, string target, long amount = 0)
    {
        var now = DateTime.Now;
        var window = Plugin.Instance.GetMainWindow();
        foreach (var timer in (config.Timers ?? new List<TimerEntry>()).ToArray())
        {
            if (timer.Schedule != TimerSchedule.Situation || timer.Situation != situation || !CanRun(timer, window, now)) continue;
            if (situation == TimerSituation.PlayerCount && window.GetPlayers().Count(p => p.IsInParty && !p.IsDealer && !p.IsImaginaryPlayer) != timer.PlayerCount) continue;
            Observe(timer, now, out _, out _);
            var key = timer.Id + ":" + target.ToUpperInvariant();
            lock (Gate)
            {
                if (!Pending.TryGetValue(key, out var pending)) Pending[key] = pending = new PendingEvent();
                pending.Target = target;
                pending.Amount += amount;
                pending.Due = now.AddSeconds(Math.Max(0, timer.DelaySeconds));
                pending.RetryAt = DateTime.MinValue;
                pending.Version = ++_eventVersion;
                LatestEventVersion[key] = pending.Version;
            }
        }
    }

    public static void Try(Configuration config, TimerEntry timer) => Queue(config, Plugin.Instance.GetMainWindow(), timer, "", 0, DateTime.MaxValue, null, true);

    private static bool Queue(Configuration config, BlackJackButtlerWindow window, TimerEntry timer, string target, long amount,
        DateTime expires, Func<bool>? extraValid, bool force = false, Func<bool>? claim = null, Action? onCompleted = null)
    {
        var id = timer.Id;
        var queueKey = "Timer:" + id + (target.Length == 0 ? "" : ":" + target.ToUpperInvariant());
        var action = timer.Action;
        var value = timer.ActionValue ?? "";
        var chat = value.Replace("<s_t>", target, StringComparison.OrdinalIgnoreCase)
                        .Replace("<s_a>", amount == 0 ? "" : amount.ToString(), StringComparison.OrdinalIgnoreCase);
        return GameActionQueueManager.Enqueue("Timer:" + timer.Name, async () =>
        {
            if (claim != null && !claim()) return;
            var recipient = string.IsNullOrEmpty(target) ? window.GetDealer().DisplayName : target;
            switch (action)
            {
                case TimerAction.Command:
                case TimerAction.CustomButton:
                case TimerAction.SystemEvent:
                    var previous = Context.Value;
                    Context.Value = (target, amount);
                    try { await CommandExecutor.ExecuteGroup(value, recipient, config); }
                    finally { Context.Value = previous; }
                    break;
                case TimerAction.PayoutAll:
                    PayoutManagement.TryStartPayoutSequence(window.GetPlayers().Where(p => p.IsActivePlayer));
                    break;
                case TimerAction.Chat:
                    if (!string.IsNullOrWhiteSpace(chat)) await ChatCommandRouter.SendAsync(chat, config, "Timer:" + timer.Name);
                    break;
            }
            if (action == TimerAction.PayoutAll || (action == TimerAction.SystemEvent && value.Equals("Payout", StringComparison.OrdinalIgnoreCase)))
                while (PayoutManagement.IsActive) await Task.Delay(100);
        }, queueKey,
            () => (force || (config.Timers?.Any(t => t.Id == id && CanRun(t, window, DateTime.Now)) == true
                              && DateTime.Now <= expires)) && (extraValid?.Invoke() ?? true),
            onCompleted);
    }
}
