using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace BlackJackButtler;

public static class StatsReportArchive
{
    private static string directory = string.Empty;
    public static void Init(string configDirectory)
    {
        directory = Path.Combine(configDirectory, "statistics_reports");
        Directory.CreateDirectory(directory);
    }

    // Resuming uses the original timestamp. A quick restart gets a distinct report.
    public static string PathFor(DateTime start, bool detached = false) => Path.Combine(directory,
        detached ? $"{start:yyyy-MM-dd_HH-mm-ss_fffffff}_detached.txt" : $"{start:yyyy-MM-dd_HH-mm-ss}.txt");
    public static IReadOnlyList<string> Files => string.IsNullOrEmpty(directory) ? Array.Empty<string>()
        : Directory.GetFiles(directory, "*.txt").OrderByDescending(Path.GetFileName).ToArray();

    // Closed tables have no active_session.json. Keep the last stopped bank separate
    // from the human-readable reports so it can be continued after a plugin reload.
    private static string StoppedPath => Path.Combine(directory, "last_detached.json");

    internal static StoppedStatistics? LoadStopped()
    {
        try
        {
            if (!File.Exists(StoppedPath)) return null;
            var saved = JsonConvert.DeserializeObject<StoppedStatistics>(File.ReadAllText(StoppedPath));
            if (saved?.Bank != null && saved.Start != default && saved.End != default) return saved;
        }
        catch (Exception ex) { Plugin.Log.Error($"[StatsReport] Load detached bank failed: {ex.Message}"); }
        return null;
    }

    internal static void SaveStopped(StoppedStatistics? saved)
    {
        if (string.IsNullOrEmpty(directory)) return;
        try
        {
            if (saved == null)
            {
                File.Delete(StoppedPath);
                return;
            }
            var temp = StoppedPath + ".tmp";
            File.WriteAllText(temp, JsonConvert.SerializeObject(saved));
            File.Move(temp, StoppedPath, true);
        }
        catch (Exception ex) { Plugin.Log.Error($"[StatsReport] Save detached bank failed: {ex.Message}"); }
    }

    public static void Write(DateTime start, DateTime? end, IEnumerable<string> lines, bool detached = false)
    {
        if (string.IsNullOrEmpty(directory)) return;
        try
        {
            var body = new StringBuilder();
            body.AppendLine($"Start: {start:yyyy-MM-dd HH:mm:ss}");
            body.AppendLine($"End: {(end.HasValue ? end.Value.ToString("yyyy-MM-dd HH:mm:ss") : "Open")}");
            body.AppendLine();
            foreach (var line in lines) body.AppendLine(line);
            var path = PathFor(start, detached);
            var temp = path + ".tmp";
            File.WriteAllText(temp, body.ToString());
            File.Move(temp, path, true);
        }
        catch (Exception ex) { Plugin.Log.Error($"[StatsReport] Save failed: {ex.Message}"); }
    }

    public static void MoveStart(DateTime oldStart, DateTime newStart, bool detached = false)
    {
        try
        {
            var oldPath = PathFor(oldStart, detached);
            if (File.Exists(oldPath)) File.Move(oldPath, PathFor(newStart, detached), true);
        }
        catch (Exception ex) { Plugin.Log.Error($"[StatsReport] Rename failed: {ex.Message}"); }
    }

    public static void Close(DateTime start, DateTime end, bool detached = false)
    {
        var path = PathFor(start, detached);
        if (!File.Exists(path)) return;
        try
        {
            var lines = File.ReadAllLines(path);
            if (lines.Length > 1) lines[1] = $"End: {end:yyyy-MM-dd HH:mm:ss}";
            File.WriteAllLines(path, lines);
        }
        catch (Exception ex) { Plugin.Log.Error($"[StatsReport] Close failed: {ex.Message}"); }
    }
}
