using System.Collections.Generic;
using System.Linq;

namespace BlackJackButtler;

internal static class BettingLimits
{
    internal static List<BetLimitEntry> Copy(IEnumerable<BetLimitEntry> entries) =>
        entries.Select(e => new BetLimitEntry
        {
            Active = e.Active, Kind = e.Kind, VipLevel = e.VipLevel, Name = e.Name, Amount = e.Amount
        }).ToList();

    internal static BettingPreset Effective(Configuration config) =>
        config.BettingPresets.FirstOrDefault(p => p.Active) ?? config.DefaultBettingPreset;

    internal static void Initialize(Configuration config)
    {
        config.EnsureBetLimitEntriesMigration();
        var fallback = config.DefaultBettingPreset;
        fallback.Name = "Default";
        fallback.Active = true;
        fallback.AddressEnabled = fallback.ActivateOnEntry = false;
        if (fallback.Entries.Count == 0) fallback.Entries = Copy(config.BetLimitEntries);
        foreach (var preset in config.BettingPresets)
            if (preset.Entries.Count == 0) preset.Entries = Copy(fallback.Entries);
        Select(config, Effective(config));
    }

    internal static void Select(Configuration config, BettingPreset selected)
    {
        foreach (var preset in config.BettingPresets) preset.Active = preset == selected;
        // The game, command tokens and legacy integrations read these effective values.
        config.BetLimitEntries = Copy(Effective(config).Entries);
        config.BetLimitEntriesMigrated = true;
        config.EnsureBetLimitEntriesMigration();
        var entries = config.BetLimitEntries;
        config.MinBet = System.Math.Max(1, entries[0].Amount);
        config.MaxBet = System.Math.Max(1, entries.Where(e => e.Kind == BetLimitEntryKind.Normal && e.Active)
            .Select(e => e.Amount).DefaultIfEmpty(config.MinBet).Max());
        config.VipBetTiers = entries
            .Where(e => e.Active && e.Kind == BetLimitEntryKind.Vip && e.VipLevel > 0)
            .GroupBy(e => e.VipLevel).OrderBy(g => g.Key)
            .Select(g => new VipBetTier { Name = g.Last().Name, MaxBet = g.Last().Amount })
            .ToList();
    }
}
