using System.Collections.Generic;
using System.Numerics;

namespace BlackJackButtler.Windows;

// Keep the draft separate from the live timers until the dealer confirms both.
internal sealed class ClubTimerPlan
{
    internal string Name = "";
    internal string Address = "";
    internal int Opening = 19 * 3600;
    internal int LeadMinutes = 2;
    internal int Interval = 30 * 60;
    internal bool UseDuration;
    internal int Duration = 4 * 3600;
    internal bool SkipBetting;
    internal readonly List<BetLimitEntry> BetEntries =
    [
        new() { Active = true, Kind = BetLimitEntryKind.MinBet, Name = "Min", Amount = 50_000 },
        new() { Active = true, Kind = BetLimitEntryKind.Normal, Name = "Max", Amount = 500_000 },
        new() { Active = false, Kind = BetLimitEntryKind.Vip, VipLevel = 1, Name = "VIP", Amount = 1_000_000 }
    ];
    internal TimerActionStep? Shout;
    internal bool OpenTable;
    internal bool StartPartyFinder;
    internal Vector4 Color;

    internal bool Repeats => UseDuration && Interval > 0 && Duration > 0;
    internal int ActionTime => (Opening - LeadMinutes * 60 + 86400) % 86400;
    internal string OpeningName => $"{Name.Trim()} Opening";
    internal string ShoutName => $"{Name.Trim()} Shouts";

    internal TimerEntry[] CreateTimers()
    {
        var address = Address.Trim();
        TimerEntry NewTimer(string name, int time) => new()
        {
            Name = name,
            Color = Color,
            HousingAddress = address,
            AddressEnabled = address.Length > 0,
            Schedule = TimerSchedule.SpecificTime,
            SpecificTimes = [time],
            Actions = []
        };

        var opening = NewTimer(OpeningName, ActionTime);
        if (OpenTable) opening.Actions.Add(new() { Action = TimerAction.TableOpen });
        if (StartPartyFinder) opening.Actions.Add(new() { Action = TimerAction.PFOpen });
        opening.Enabled = opening.Actions.Count > 0;

        var shouts = NewTimer(ShoutName, Opening);
        if (Shout != null) shouts.Actions.Add(Shout with { });
        shouts.Enabled = shouts.Actions.Count > 0;
        if (Repeats)
        {
            shouts.Schedule = TimerSchedule.Interval;
            shouts.IntervalSeconds = Interval;
            // The active range anchors each day's first shout, including overnight shifts.
            shouts.ActiveTimes.Add(new() { FromSeconds = Opening, DurationSeconds = Duration });
            shouts.FitToEnabled = false;
        }
        return [opening, shouts];
    }
}
