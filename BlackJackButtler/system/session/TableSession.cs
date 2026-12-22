using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace BlackJackButtler;

// A table and a statistics session can start and stop independently.
public class SessionCounters
{
    public HashSet<string> PlayerKeys { get; } = new(StringComparer.OrdinalIgnoreCase);
    public int HandsPlayed { get; set; }

    public void TrackPlayers(IEnumerable<PlayerState> players)
    {
        foreach (var player in players) TrackPlayer(player);
    }

    internal void TrackPlayer(PlayerState player)
    {
        if (!player.IsActivePlayer || player.IsDealer || player.IsImaginaryPlayer || string.IsNullOrWhiteSpace(player.Name))
            return;

        // Aliases and shortened display names can change during a session.
        PlayerKeys.Add($"{player.Name.Trim()}@{player.WorldId}");
    }

    public void CountHands(IEnumerable<PlayerState> players)
    {
        foreach (var player in players)
            if (player.IsActivePlayer && !player.IsDealer && !player.IsOnHold)
                HandsPlayed += player.Hands.Count(hand => hand.Cards.Count > 0);
    }
}

public sealed class TableSession : SessionCounters
{
    public DateTime? OpenedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }

    [JsonIgnore]
    public TimeSpan Elapsed
    {
        get
        {
            var end = ClosedAtUtc ?? DateTime.UtcNow;
            return OpenedAtUtc is DateTime start && end > start ? end - start : TimeSpan.Zero;
        }
    }

    public void RecordRound(IEnumerable<PlayerState> players)
    {
        if (OpenedAtUtc == null || ClosedAtUtc != null) return;
        CountHands(players);
    }
}
