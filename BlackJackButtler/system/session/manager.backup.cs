using System;
using System.IO;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using BlackJackButtler.Chat;

namespace BlackJackButtler;

[Serializable]
public class SessionSnapshot
{
    public DateTime Timestamp { get; set; }
    public GamePhase CurrentPhase { get; set; }
    public List<PlayerState> Players { get; set; } = new();
    public PlayerState Dealer { get; set; } = new();
    public List<(int Index, GameSnapshot Snapshot)> GameHistory { get; set; } = new();
    public int CurrentHistoryIndex { get; set; }
    public bool IsRecognitionActive { get; set; }
    public TableSession? Table { get; set; }
    public long StatsStartBank { get; set; }
    public long? StatsEndBank { get; set; }
    public DateTime? StatsStartTime { get; set; }
    public DateTime? StatsEndTime { get; set; }
    public long StatsTips { get; set; }
    public bool StatsIsRunning { get; set; }
    public StatsActivity? StatsActivity { get; set; }
    public DetachedBank? StatsDetachedBank { get; set; }
    public string? UserStatisticsFilePath { get; set; }
}

public static class SessionManager
{
    public static TableSession Table { get; private set; } = new();

    public static void OpenTable() => Table = new TableSession { OpenedAtUtc = DateTime.UtcNow };
    public static void CloseTable() => Table.ClosedAtUtc = DateTime.UtcNow;

    private static string GetSessionFilePath()
    {
        var pluginDir = Plugin.PluginInterface.GetPluginConfigDirectory();
        return Path.Combine(pluginDir, "active_session.json");
    }

    public static void SaveSession(
        List<PlayerState> players,
        PlayerState dealer,
        GamePhase phase,
        bool isRecognitionActive
    )
    {
        if (!isRecognitionActive && !StatsManager.IsRunning)
        {
            ClearSession();
            return;
        }

        try
        {
            if (isRecognitionActive)
                Table.TrackPlayers(players);
            if (StatsManager.IsRunning && isRecognitionActive)
                StatsManager.Activity.TrackPlayers(players);
            var snapshot = new SessionSnapshot
            {
                Timestamp = DateTime.UtcNow,
                CurrentPhase = phase,
                Players = players.Select(p => p.Clone()).ToList(),
                Dealer = dealer.Clone(),
                GameHistory = GameLog.GetAllSnapshots(),
                CurrentHistoryIndex = GameLog.CurrentIndex,
                IsRecognitionActive = isRecognitionActive,
                Table = Table,
                StatsStartBank = StatsManager.StartBank,
                StatsEndBank = StatsManager.EndBank,
                StatsStartTime = StatsManager.StartTime,
                StatsEndTime = StatsManager.EndTime,
                StatsTips = StatsManager.Tips,
                StatsIsRunning = StatsManager.IsRunning,
                StatsDetachedBank = StatsManager.Detached,
                StatsActivity = StatsManager.Activity,
                UserStatisticsFilePath = UserStatisticsManager.CurrentFilePath
            };

            var json = JsonConvert.SerializeObject(
                snapshot,
                Formatting.Indented,
                new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto
                }
            );

            // Keep the previous backup intact until the new snapshot is complete.
            var path = GetSessionFilePath();
            File.WriteAllText(path + ".tmp", json);
            File.Move(path + ".tmp", path, overwrite: true);

            Plugin.Log.Debug($"[SessionManager] Session saved - Phase: {phase}, Players: {players.Count}, Timestamp: {snapshot.Timestamp}");
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SessionManager] Failed to save session: {ex.Message}");
        }
    }

    public static SessionSnapshot? LoadSession()
    {
        var path = GetSessionFilePath();
        if (!File.Exists(path))
            return null;

        try
        {
            var json = File.ReadAllText(path);
            var snapshot = JsonConvert.DeserializeObject<SessionSnapshot>(
                json,
                new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto
                }
            );

            if (snapshot != null)
            {
                Plugin.Log.Information($"[SessionManager] Session loaded - Phase: {snapshot.CurrentPhase}, Age: {(DateTime.UtcNow - snapshot.Timestamp).TotalMinutes:F1} minutes");
            }

            return snapshot;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SessionManager] Failed to load session: {ex.Message}");
            return null;
        }
    }

    public static bool HasSavedSession()
    {
        var path = GetSessionFilePath();
        return File.Exists(path);
    }

    public static bool HasRestorableGameSession()
    {
        var snapshot = LoadSession();
        return IsRestorableGameSession(snapshot);
    }

    private static bool IsRestorableGameSession(SessionSnapshot? snapshot)
    {
        return snapshot != null && (snapshot.IsRecognitionActive || snapshot.StatsIsRunning);
    }

    public static void ClearSession()
    {
        var path = GetSessionFilePath();
        if (File.Exists(path))
        {
            try
            {
                File.Delete(path);
                Plugin.Log.Debug("[SessionManager] Session cleared");
            }
            catch (Exception ex)
            {
                Plugin.Log.Error($"[SessionManager] Failed to clear session: {ex.Message}");
            }
        }
    }

    public static void DismissSession()
    {
        var snapshot = LoadSession();
        if (snapshot?.StatsStartTime is DateTime start && snapshot.StatsIsRunning)
            StatsReportArchive.Close(start, DateTime.Now, snapshot.StatsDetachedBank != null);
        ClearSession();
    }

    public static bool RestoreSession(
        out List<PlayerState> players,
        out PlayerState dealer,
        out GamePhase phase,
        out List<(int, GameSnapshot)> history,
        out int currentHistoryIndex,
        out bool tableOpen
    )
    {
        players = new List<PlayerState>();
        dealer = new PlayerState { Name = "Dealer", IsActivePlayer = true, IsDealer = true };
        phase = GamePhase.Waiting;
        history = new List<(int, GameSnapshot)>();
        currentHistoryIndex = 0;
        tableOpen = false;

        var snapshot = LoadSession();
        if (snapshot == null || !IsRestorableGameSession(snapshot))
            return false;

        try
        {
            players = snapshot.Players;
            dealer = snapshot.Dealer;
            phase = snapshot.CurrentPhase;
            history = snapshot.GameHistory;
            currentHistoryIndex = snapshot.CurrentHistoryIndex;

            StatsManager.StartBank = snapshot.StatsStartBank;
            StatsManager.EndBank = snapshot.StatsEndBank;
            StatsManager.StartTime = snapshot.StatsStartTime;
            StatsManager.EndTime = snapshot.StatsEndTime;
            StatsManager.Tips = snapshot.StatsTips;
            StatsManager.IsRunning = snapshot.StatsIsRunning;
            StatsManager.Detached = snapshot.StatsDetachedBank;
            StatsManager.Activity = snapshot.StatsActivity ?? new StatsActivity();
            if (snapshot.StatsActivity == null && snapshot.StatsStartTime != null && snapshot.Table is { } oldTable)
            {
                StatsManager.Activity.HandsPlayed = oldTable.HandsPlayed;
                StatsManager.Activity.PlayerKeys.UnionWith(oldTable.PlayerKeys);
            }
            tableOpen = snapshot.IsRecognitionActive;
            Table = snapshot.Table ?? new TableSession();
            if (tableOpen)
            {
                if (!string.IsNullOrWhiteSpace(snapshot.UserStatisticsFilePath)
                    && File.Exists(snapshot.UserStatisticsFilePath))
                    UserStatisticsManager.ResumeSession(snapshot.UserStatisticsFilePath);
                else
                    UserStatisticsManager.ContinueCurrentOrLatestSession();

                // Older backups only recorded the user statistics start and the last save.
                Table.OpenedAtUtc ??= UserStatisticsManager.StartedAtUtc is DateTime start && start <= snapshot.Timestamp
                    ? start : snapshot.Timestamp;
                Table.ClosedAtUtc = null;
                Table.TrackPlayers(players);
            }

            Plugin.Log.Information($"[SessionManager] Session restored successfully - {players.Count} players, Phase: {phase}");
            return true;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SessionManager] Failed to restore session: {ex.Message}");
            return false;
        }
    }
}
