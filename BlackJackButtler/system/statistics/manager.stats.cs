using System;
using System.Collections.Generic;

namespace BlackJackButtler;

// A null bank identifies inventory tracking, including in backups from earlier versions.
public sealed record DetachedBank(long Received = 0, long PaidOut = 0, TimeSpan Paused = default, long? ClosingPlayerBanks = null)
{
    [Newtonsoft.Json.JsonIgnore]
    public long Balance => Received - PaidOut;
}

public sealed class StatsActivity : SessionCounters
{
    // Detached sessions already keep these totals in their bank.
    public long InventoryReceived;
    public long InventoryPaidOut;
}

internal sealed record StoppedStatistics(DateTime Start, DateTime End, long Tips, DetachedBank Bank, StatsActivity? Activity = null);

public static class StatsManager
{
    public static long StartBank;
    public static long? EndBank;
    public static DateTime? StartTime;
    public static DateTime? EndTime;
    public static long Tips;
    public static bool IsRunning;
    public static StatsActivity Activity { get; internal set; } = new();
    public static long TradedIn => Detached?.Received ?? Activity.InventoryReceived;
    public static long PaidOut => Detached?.PaidOut ?? Activity.InventoryPaidOut;
    public static DetachedBank? Detached { get; internal set; }
    internal static StoppedStatistics? LastDetached { get; private set; }

    private static Configuration? _config;

    public static void Init(Configuration config)
    {
        _config = config;
        StatsReportArchive.Init(Plugin.PluginInterface.GetPluginConfigDirectory());
        LastDetached = StatsReportArchive.LoadStopped();
    }

    public static void StartSession(bool resume = false)
    {
        if (IsRunning) return;
        var detached = _config?.DetachedTracking == true;
        var previous = resume && detached ? LastDetached : null;
        if (resume && previous == null) return;

        var now = DateTime.Now;
        Detached = detached ? new DetachedBank() : null;
        if (previous != null)
        {
            var gap = now > previous.End ? now - previous.End : TimeSpan.Zero;
            Detached = previous.Bank with { Paused = previous.Bank.Paused + gap, ClosingPlayerBanks = null };
        }
        Activity = previous?.Activity ?? new StatsActivity();
        StartBank = detached ? 0 : GetCurrentGil();
        EndBank = null;
        StartTime = previous?.Start ?? now;
        EndTime = null;
        Tips = previous?.Tips ?? 0;
        IsRunning = true;
        if (detached) SetLastDetached(null);
        SaveReport();
    }

    public static void StopSession(long playerBanks)
    {
        if (!IsRunning) return;
        if (Detached != null) Detached = Detached with { ClosingPlayerBanks = playerBanks };
        EndBank = GetNowBank();
        EndTime = DateTime.Now;
        IsRunning = false;
        SaveReport();
    }

    internal static bool RecordTrade(PlayerState player, long delta)
    {
        if (!IsRunning || delta == 0 || !player.IsActivePlayer
            || player.IsDealer || player.IsDebugPlayer || Plugin.IsDebugMode) return false;

        Activity.TrackPlayer(player);
        if (Detached == null)
        {
            if (delta > 0) Activity.InventoryReceived += delta;
            else Activity.InventoryPaidOut -= delta;
            return true;
        }

        Detached = delta > 0
            ? Detached with { Received = Detached.Received + delta }
            : Detached with { PaidOut = Detached.PaidOut - delta };
        return true;
    }

    public static Func<IReadOnlyList<string>>? ReportLines;

    public static void SaveReport()
    {
        if (!IsRunning && Detached != null && StartTime.HasValue && EndTime.HasValue)
            SetLastDetached(new StoppedStatistics(StartTime.Value, EndTime.Value, Tips, Detached, Activity));
        if (StartTime is DateTime start && ReportLines != null)
            StatsReportArchive.Write(start, EndTime, ReportLines(), Detached != null);
    }

    private static void SetLastDetached(StoppedStatistics? value)
    {
        if (LastDetached == value) return;
        LastDetached = value;
        StatsReportArchive.SaveStopped(value);
    }

    public static void Clear()
    {
        if (IsRunning) return;
        if (Detached != null) SetLastDetached(null);
        Detached = null;
        Activity = new StatsActivity();
        StartBank = 0; EndBank = null; StartTime = null; EndTime = null; Tips = 0; IsRunning = false;
    }

    public static unsafe long GetCurrentGil()
    {
        var inv = FFXIVClientStructs.FFXIV.Client.Game.InventoryManager.Instance();
        if (inv == null) return 0;
        return inv->GetGil();
    }

    public static long GetNowBank()
    {
        if (StartTime == null && _config?.DetachedTracking == true) return 0;
        return EndBank ?? Detached?.Balance ?? GetCurrentGil();
    }

    public static void AddTip(long amount)
    {
        Tips = amount > 0 && Tips > long.MaxValue - amount ? long.MaxValue : Math.Max(0, Tips + amount);
        SaveReport();
    }

    public static TimeSpan GetTimePassed()
    {
        if (StartTime == null) return TimeSpan.Zero;
        var end = EndTime ?? DateTime.Now;
        var elapsed = end - StartTime.Value;
        if (Detached == null) return elapsed;
        return elapsed > Detached.Paused ? elapsed - Detached.Paused : TimeSpan.Zero;
    }

    public static double GetClippedHours(int mode)
    {
        var span = GetTimePassed();
        double minutes = span.TotalMinutes;

        return mode switch
        {
            0 => Math.Ceiling(minutes / 60.0),
            1 => Math.Floor(minutes / 60.0),
            2 => Math.Round(minutes / 60.0, MidpointRounding.AwayFromZero),
            _ => Math.Ceiling(minutes / 60.0),
        };
    }

    public static double GetClippedWageUnits(int mode, WageInterval interval)
    {
        var intervalMinutes = interval switch
        {
            WageInterval.Minute => 1d,
            WageInterval.FifteenMinutes => 15d,
            WageInterval.ThirtyMinutes => 30d,
            WageInterval.TwoHours => 120d,
            _ => 60d,
        };
        var units = GetTimePassed().TotalMinutes / intervalMinutes;
        return mode switch
        {
            0 => Math.Ceiling(units),
            1 => Math.Floor(units),
            2 => Math.Round(units, MidpointRounding.AwayFromZero),
            _ => Math.Ceiling(units),
        };
    }
}
