using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace BlackJackButtler;

public class PlayerRoundStatistics
{
    public string Player { get; set; } = "";
    public int Hands { get; set; }
    public int Hits { get; set; }
    public int Stands { get; set; }
    public int Splits { get; set; }
    public int DoubleDowns { get; set; }
    public int Wins { get; set; }
    public int Pushes { get; set; }
    public int Losses { get; set; }
    public int Busts { get; set; }
    public int Charlies { get; set; }
    public int DirtyBlackjacks { get; set; }
    public int NaturalBlackjacks { get; set; }
    public long Profit { get; set; }
    public long HighestWin { get; set; }

    public static PlayerRoundStatistics FromPlayer(PlayerState player)
    {
        var result = new PlayerRoundStatistics { Player = player.DisplayName, Profit = player.LastRoundResult };
        foreach (var hand in player.Hands.Where(h => h.Cards.Count > 0))
        {
            result.Hands++;
            result.Hits += hand.ActionLog.Count(a => a.Equals("Hit", StringComparison.OrdinalIgnoreCase) || a.Equals("Bust", StringComparison.OrdinalIgnoreCase));
            result.Stands += hand.ActionLog.Count(a => a.Equals("Stand", StringComparison.OrdinalIgnoreCase));
            result.Splits += hand.ActionLog.Count(a => a.Equals("Split", StringComparison.OrdinalIgnoreCase));
            result.DoubleDowns += hand.ActionLog.Count(a => a.Equals("DD", StringComparison.OrdinalIgnoreCase));
            if (hand.IsBust) result.Busts++;
            if (hand.IsCharlie) result.Charlies++;
            if (hand.IsNaturalBlackJack) result.NaturalBlackjacks++;
            else if (player.GetBestScore(player.Hands.IndexOf(hand)) == 21) result.DirtyBlackjacks++;
            if (hand.RoundResult > 0) result.Wins++;
            else if (hand.RoundResult < 0) result.Losses++;
            else result.Pushes++;
            result.HighestWin = Math.Max(result.HighestWin, hand.RoundResult);
        }
        return result;
    }
}

public sealed class PlayerLifetimeStatistics : PlayerRoundStatistics
{
    public int ImportedRounds { get; set; }
}

public sealed class PlayerStatisticsImportProgress
{
    public bool Running { get; set; }
    public int Done { get; set; }
    public int Total { get; set; }
    public string Current { get; set; } = "";
    public string Error { get; set; } = "";
}

public static class PlayerHistoryManager
{
    private sealed class Store
    {
        public Dictionary<string, PlayerLifetimeStatistics> Players { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> RecordedRounds { get; set; } = new(StringComparer.Ordinal);
    }

    private static readonly object Gate = new();
    private static Store _store = new();
    private static string _path = "";
    private static PlayerStatisticsImportProgress _progress = new();

    public static void Init(string configDir)
    {
        lock (Gate)
        {
            _path = Path.Combine(configDir, "player_statistics.json");
            try { _store = File.Exists(_path) ? JsonConvert.DeserializeObject<Store>(File.ReadAllText(_path)) ?? new() : new(); }
            catch (Exception ex) { Plugin.Log.Warning(ex, "Could not read player statistics"); _store = new(); }
            _store.Players = new Dictionary<string, PlayerLifetimeStatistics>(_store.Players ?? new(), StringComparer.OrdinalIgnoreCase);
            _store.RecordedRounds ??= new(StringComparer.Ordinal);
        }
    }

    public static IReadOnlyList<PlayerLifetimeStatistics> Players
    {
        get { lock (Gate) return _store.Players.Values.Select(p => JsonConvert.DeserializeObject<PlayerLifetimeStatistics>(JsonConvert.SerializeObject(p))!).OrderBy(p => p.Player).ToList(); }
    }

    public static PlayerStatisticsImportProgress Progress
    {
        get { lock (Gate) return new() { Running = _progress.Running, Done = _progress.Done, Total = _progress.Total, Current = _progress.Current, Error = _progress.Error }; }
    }

    public static void Record(PersistentRoundEntry? entry)
    {
        if (entry?.PlayerStatistics == null) return;
        lock (Gate)
        {
            if (!_store.RecordedRounds.Add(entry.Timestamp)) return;
            foreach (var round in entry.PlayerStatistics) Add(round, false);
            Save();
        }
    }

    public static void StartImport(string configDir)
    {
        lock (Gate)
        {
            if (_progress.Running) return;
            _progress = new() { Running = true, Current = "Reading round history..." };
        }
        _ = Task.Run(() => Import(configDir));
    }

    private static void Import(string configDir)
    {
        try
        {
            var path = Path.Combine(configDir, "bjb_roundlog.json");
            var entries = File.Exists(path)
                ? JsonConvert.DeserializeObject<List<PersistentRoundEntry>>(File.ReadAllText(path)) ?? new()
                : new List<PersistentRoundEntry>();
            lock (Gate) _progress.Total = entries.Count;
            foreach (var entry in entries)
            {
                lock (Gate)
                {
                    _progress.Current = $"Round {entry.Timestamp}";
                    if (_store.RecordedRounds.Add(entry.Timestamp))
                    {
                        foreach (var round in entry.PlayerStatistics ?? ParseLegacy(entry))
                        {
                            _progress.Current = $"Round {entry.Timestamp}: {round.Player}";
                            Add(round, true);
                        }
                    }
                    _progress.Done++;
                    if (_progress.Done % 100 == 0) Save();
                }
            }
            lock (Gate) { Save(); _progress.Current = "Complete"; _progress.Running = false; }
        }
        catch (Exception ex)
        {
            Plugin.Log.Error(ex, "Player statistics import failed");
            lock (Gate) { _progress.Error = ex.Message; _progress.Running = false; }
        }
    }

    private static IEnumerable<PlayerRoundStatistics> ParseLegacy(PersistentRoundEntry entry)
    {
        var dealerLine = entry.Lines.FirstOrDefault(l => l.StartsWith("Dealer |", StringComparison.Ordinal));
        var dealerScore = ParseScore(dealerLine);
        var lines = entry.Lines;
        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            if (line.StartsWith("---") || line.StartsWith("  HAND ") || line.StartsWith("Dealer |") || line.StartsWith("Round outcome:")) continue;
            var cells = line.Split('|').Select(s => s.Trim()).ToArray();
            if (cells.Length < 6 || cells[0].Length == 0 || !long.TryParse(global::System.Text.RegularExpressions.Regex.Replace(cells[1], "[^0-9]", ""), out var bankStart)) continue;
            var split = cells[4] == "SPLIT";
            var result = new PlayerRoundStatistics { Player = cells[0], Splits = split ? 1 : 0 };
            var handLines = new List<string> { line };
            if (split)
            {
                for (var j = i + 1; j < lines.Count && lines[j].StartsWith("  HAND "); j++) handLines.Add(lines[j]);
                var final = lines.Skip(i + handLines.Count).FirstOrDefault(l => l.StartsWith(cells[0] + " |", StringComparison.Ordinal));
                if (final != null && long.TryParse(global::System.Text.RegularExpressions.Regex.Replace(final.Split('|')[1], "[^0-9]", ""), out var end)) result.Profit = end - bankStart;
            }
            else if (long.TryParse(global::System.Text.RegularExpressions.Regex.Replace(cells[^1], "[^0-9]", ""), out var bankEnd)) result.Profit = bankEnd - bankStart;
            foreach (var handLine in split ? handLines.Skip(1) : handLines)
            {
                var parts = handLine.Split('|').Select(s => s.Trim()).ToArray();
                var actions = split ? parts.ElementAtOrDefault(1) ?? "" : parts.ElementAtOrDefault(3) ?? "";
                var scoreText = split ? parts.ElementAtOrDefault(2) ?? "" : parts.ElementAtOrDefault(4) ?? "";
                result.Hands++;
                result.Hits += global::System.Text.RegularExpressions.Regex.Matches(actions, @"\b(hit|bust)\b", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count;
                result.Stands += global::System.Text.RegularExpressions.Regex.Matches(actions, @"\bstand\b", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count;
                result.Splits += global::System.Text.RegularExpressions.Regex.Matches(actions, @"\bsplit\b", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count;
                result.DoubleDowns += global::System.Text.RegularExpressions.Regex.Matches(actions, @"\bdd\b", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count;
                var bust = scoreText.Equals("bust", StringComparison.OrdinalIgnoreCase) || (int.TryParse(scoreText, out var score) && score > 21) || (parts.LastOrDefault() == "bust");
                var charlie = scoreText == "CH" || parts.LastOrDefault() == "charlie";
                if (bust) result.Busts++;
                if (charlie) result.Charlies++;
                if (scoreText == "nBJ" || parts.LastOrDefault() == "nBJ") result.NaturalBlackjacks++;
                else if (scoreText == "21") result.DirtyBlackjacks++;
                var handScore = scoreText == "CH" || scoreText == "nBJ" ? 21 : ParseScore(scoreText);
                if (bust) result.Losses++;
                else if (charlie || dealerScore > 21 || handScore > dealerScore) result.Wins++;
                else if (handScore == dealerScore) result.Pushes++;
                else result.Losses++;
            }
            if (result.Hands > 0) yield return result;
        }
    }

    private static int ParseScore(string? text)
    {
        var cell = text?.Split('|').LastOrDefault()?.Trim() ?? "";
        return int.TryParse(cell, NumberStyles.Integer, CultureInfo.InvariantCulture, out var score) ? score : cell is "CH" or "nBJ" ? 21 : 0;
    }

    private static void Add(PlayerRoundStatistics round, bool imported)
    {
        if (string.IsNullOrWhiteSpace(round.Player)) return;
        if (!_store.Players.TryGetValue(round.Player, out var p)) _store.Players[round.Player] = p = new() { Player = round.Player };
        p.Hands += round.Hands; p.Hits += round.Hits; p.Stands += round.Stands; p.Splits += round.Splits; p.DoubleDowns += round.DoubleDowns;
        p.Wins += round.Wins; p.Pushes += round.Pushes; p.Losses += round.Losses; p.Busts += round.Busts; p.Charlies += round.Charlies;
        p.DirtyBlackjacks += round.DirtyBlackjacks; p.NaturalBlackjacks += round.NaturalBlackjacks;
        p.Profit += round.Profit;
        p.HighestWin = Math.Max(p.HighestWin, round.HighestWin > 0 ? round.HighestWin : round.Profit);
        if (imported) p.ImportedRounds++;
    }

    private static void Save()
    {
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonConvert.SerializeObject(_store, Formatting.Indented));
        File.Move(temp, _path, true);
    }
}
