using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BlackJackButtler.Windows;
using BlackJackButtler.Chat;
using Newtonsoft.Json;

namespace BlackJackButtler;

public enum TimerSchedule { Interval, SpecificTime, Situation }
public enum TimerSituation { PlayerCount, PlayerJoined, PlayerAction, Trade, Withdraw, PlayerLeft }
public enum TimerAction { Command, CustomButton, SystemEvent, PayoutAll, Chat, TableOpen, PFOpen }
public enum TimerRuleMode { Ignore, Active, Inactive }
public enum TimerCountComparison { LessThan, MoreThan }

[Serializable]
public sealed record TimerActionStep
{
    public TimerAction Action = TimerAction.Chat;
    public string Value = "";
    internal bool IsOpening => Action is TimerAction.TableOpen or TimerAction.PFOpen;
}

[Serializable]
public sealed class TimerActiveRange
{
    public string Id = Guid.NewGuid().ToString("N");
    public bool Enabled = true;
    public int FromSeconds;
    public int DurationSeconds = 3600;
}

[Serializable]
public sealed class TimerEntry : HousingAddressBinding
{
    public string Id = Guid.NewGuid().ToString("N");
    public string Name = "New Timer";
    public bool Enabled = true;
    public System.Numerics.Vector4 Color = new(0.35f, 0.7f, 1f, 1f);
    public TimerSchedule Schedule;
    public TimerSituation Situation;
    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace, NullValueHandling = NullValueHandling.Ignore)]
    public List<TimerActionStep> Actions = [new() { Value = "/echo Timer event" }];

    // Older configurations and presets store one action directly on the timer.
    [JsonProperty("Action")]
    private TimerAction LegacyAction { set => Actions[0].Action = value; }
    [JsonProperty("ActionValue")]
    private string? LegacyValue { set => Actions[0].Value = value ?? ""; }
    public int IntervalSeconds = 1800;
    public DateTime Anchor = DateTime.Now;
    public bool FitToEnabled = true;
    public int RoundSeconds = 1800;
    public bool WindowEnabled = true;
    public int WindowSeconds = 300;
    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<int> SpecificTimes = new() { 12 * 3600 };
    public int DelaySeconds;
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

    public bool IsAvailableAt(string address) => !AddressEnabled || MatchesAddress(address);
    internal bool HasOpeningAction => Actions.Exists(step => step.IsOpening);

    internal TimerEntry Duplicate()
    {
        var copy = (TimerEntry)MemberwiseClone();
        copy.Id = Guid.NewGuid().ToString("N");
        copy.Name = Name + " (Copy)";
        copy.Enabled = false;
        copy.ActivateOnEntry = false;
        copy.Actions = Actions.ConvertAll(step => step with { });
        copy.SpecificTimes = [.. SpecificTimes ?? []];
        copy.ActiveTimes = ActiveTimes?.ConvertAll(range => new TimerActiveRange
        {
            Enabled = range.Enabled,
            FromSeconds = range.FromSeconds,
            DurationSeconds = range.DurationSeconds
        }) ?? [];
        return copy;
    }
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
        if (!timer.Enabled || timer.Actions.Count == 0 || !timer.IsAvailableAt(window.TimerHousingAddress)) return false;
        EnsureRules(timer);
        var count = window.GetPlayers().Count(p => p.IsActivePlayer && !p.IsDealer);
        var tableMatch = window.IsRecognitionActive == timer.TableStateOpen;
        var playersMatch = timer.PlayersComparison == TimerCountComparison.LessThan
            ? count < timer.PlayersThreshold : count > timer.PlayersThreshold;
        var statsMatch = StatsManager.IsRunning == timer.StatsStateStarted;
        return MatchesRule(timer.TableRule, tableMatch)
            && MatchesRule(timer.PlayersRule, playersMatch)
            && MatchesRule(timer.StatsRule, statsMatch);
    }

    private static bool MatchesRule(TimerRuleMode rule, bool condition)
        => rule == TimerRuleMode.Ignore || (rule == TimerRuleMode.Active) == condition;

    public static void Tick(Configuration config, BlackJackButtlerWindow window, bool openingsOnly = false)
    {
        var now = DateTime.Now;
        var timers = config.Timers ?? new List<TimerEntry>();
        if (openingsOnly)
        {
            if (!timers.Any(t => t.Enabled && t.HasOpeningAction)) return;
        }
        else
        {
            var count = window.GetPlayers().Count(p => p.IsInParty && !p.IsDealer && !p.IsImaginaryPlayer);
            if (_previousPlayerCount >= 0 && count != _previousPlayerCount)
                Event(config, TimerSituation.PlayerCount, "", count);
            _previousPlayerCount = count;
        }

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
            if (openingsOnly && !timer.HasOpeningAction) continue;
            var state = Observe(timer, now, out var previous, out var changed);
            if (!CanRun(timer, window, now) || (timer.HasOpeningAction && !window.CanRunOpeningAction))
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
                    var accepted = Queue(config, window, timer, pending.Target, pending.Amount, DateTime.MaxValue, state.Revision,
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
                Queue(config, window, timer, "", 0, center.AddSeconds(tolerance), state.Revision);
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

    public static void Try(Configuration config, TimerEntry timer) =>
        Queue(config, Plugin.Instance.GetMainWindow(), timer, "", 0, DateTime.MaxValue, 0, force: true);

    private static bool Queue(Configuration config, BlackJackButtlerWindow window, TimerEntry timer, string target, long amount,
        DateTime expires, int revision, Func<bool>? extraValid = null, bool force = false,
        Func<bool>? claim = null, Action? onCompleted = null)
    {
        var id = timer.Id;
        var queueKey = "Timer:" + id + (target.Length == 0 ? "" : ":" + target.ToUpperInvariant());
        var context = "Timer:" + timer.Name;
        var generation = GameActionQueueManager.Generation;
        var actions = timer.Actions.ConvertAll(step => step with { });
        if (actions.Count == 0) return false;

        // A trigger owns one queue slot. Claim it once, even when it contains several actions.
        // TableOpen can itself change a starting condition, so only check rules at the start.
        bool Current() => generation == GameActionQueueManager.Generation &&
            (force || (config.Timers?.Contains(timer) == true && timer.Enabled &&
                timer.IsAvailableAt(window.TimerHousingAddress) && IsRevisionCurrent(id, revision)));
        bool CanStart() => Current() && (force || (DateTime.Now <= expires && CanRun(timer, window, DateTime.Now)))
            && (extraValid?.Invoke() ?? true);
        bool BeginStep(int index) => index == 0 ? (claim?.Invoke() ?? true) : Current();

        return GameActionQueueManager.Enqueue(context, async () =>
        {
            for (var i = 0; i < actions.Count; i++)
            {
                var step = actions[i];
                bool more = i + 1 < actions.Count;
                if (step.IsOpening)
                {
                    // The queue runs on a worker. Open the table and native PF UI on the game thread.
                    bool started = false;
                    await Plugin.Framework.RunOnTick(() =>
                    {
                        if ((i == 0 && !CanStart()) || !BeginStep(i) || !window.CanRunOpeningAction) return;
                        if (step.Action == TimerAction.TableOpen && !window.OpenTableFromTimer()) return;
                        if (step.Action == TimerAction.PFOpen) window.StartPartyFinderRecruitment(timer: true);
                        started = true;
                    });
                    if (!started) return;
                    if (more && step.Action == TimerAction.PFOpen)
                        while (window.IsPartyFinderBusy && Current()) await Task.Delay(50);
                }
                else
                {
                    if (!BeginStep(i)) return;
                    await ExecuteStep(step, config, window, target, amount, context);
                    if (step.Action == TimerAction.PayoutAll ||
                        (step.Action != TimerAction.Chat && string.Equals(step.Value, "Payout", StringComparison.OrdinalIgnoreCase)))
                        while (PayoutManagement.IsActive && generation == GameActionQueueManager.Generation) await Task.Delay(100);
                }
                if (more) await GameActionQueueManager.WaitForCommandsAsync(context, generation);
            }
        }, queueKey, actions[0].IsOpening ? null : CanStart, onCompleted);
    }

    private static async Task ExecuteStep(TimerActionStep step, Configuration config, BlackJackButtlerWindow window,
        string target, long amount, string context)
    {
        var previous = Context.Value;
        Context.Value = (target, amount);
        try
        {
            switch (step.Action)
            {
                case TimerAction.Command:
                case TimerAction.CustomButton:
                case TimerAction.SystemEvent:
                    if (string.IsNullOrWhiteSpace(step.Value)) return;
                    var recipient = string.IsNullOrEmpty(target) ? window.GetDealer().DisplayName : target;
                    await CommandExecutor.ExecuteGroup(step.Value, recipient, config);
                    break;
                case TimerAction.PayoutAll:
                    PayoutManagement.TryStartPayoutSequence(window.GetPlayers().Where(p => p.IsActivePlayer));
                    break;
                case TimerAction.Chat:
                    if (!string.IsNullOrWhiteSpace(step.Value))
                        await ChatCommandRouter.SendAsync(step.Value, config, context);
                    break;
            }
        }
        finally { Context.Value = previous; }
    }
}
