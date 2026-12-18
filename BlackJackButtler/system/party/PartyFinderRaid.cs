using System;
using System.Collections.Generic;
using ECommons.DalamudServices;
using Lumina.Excel.Sheets;

namespace BlackJackButtler;

internal sealed record PartyFinderRaid(ushort DutyId, string Name, bool HighEnd, InstanceContent Instance)
{
    // Cache sheet data only. Unlocks can change during play or when switching characters.
    private static readonly Lazy<List<PartyFinderRaid>> Raids = new(LoadRaids);

    private static List<PartyFinderRaid> LoadRaids()
    {
        var raids = new List<PartyFinderRaid>();
        var instances = Svc.Data.GetExcelSheet<InstanceContent>();
        foreach (var duty in Svc.Data.GetExcelSheet<ContentFinderCondition>())
        {
            if (duty.ContentLinkType != 1 || duty.PvP || duty.RowId > ushort.MaxValue
                || duty.ContentMemberType.ValueNullable is not
                    { AllowAllianceRegistration: true, PartyCount: 3, MembersPerParty: 8 }
                || !instances.TryGetRow(duty.Content.RowId, out var instance)) continue;

            var name = duty.Name.ExtractText();
            if (name.Length == 0) continue;
            raids.Add(new((ushort)duty.RowId, char.ToUpperInvariant(name[0]) + name[1..], duty.HighEndDuty, instance));
        }
        return raids;
    }

    internal static IEnumerable<PartyFinderRaid> Unlocked()
    {
        if (!Plugin.ClientState.IsLoggedIn) yield break;
        foreach (var raid in Raids.Value)
            if (Plugin.UnlockState.IsInstanceContentUnlocked(raid.Instance))
                yield return raid;
    }

    internal static PartyFinderRaid? Selected(ushort preferredId)
    {
        PartyFinderRaid? first = null;
        foreach (var raid in Unlocked())
        {
            if (raid.DutyId == preferredId) return raid;
            first ??= raid;
        }
        return first;
    }
}
