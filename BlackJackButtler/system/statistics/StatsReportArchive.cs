using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace BlackJackButtler;

public static class StatsReportArchive
{
    private static string directory = string.Empty;
    public static void Init(string configDirectory)
    {
        directory = Path.Combine(configDirectory, "statistics_reports");
        Directory.CreateDirectory(directory);
    }

    public static string PathFor(DateTime start) => Path.Combine(directory, $"{start:yyyy-MM-dd_HH-mm-ss}.txt");
    public static IReadOnlyList<string> Files => string.IsNullOrEmpty(directory) ? Array.Empty<string>()
        : Directory.GetFiles(directory, "*.txt").OrderByDescending(Path.GetFileName).ToArray();

    public static void Write(DateTime start, DateTime? end, IEnumerable<string> lines)
    {
        if (string.IsNullOrEmpty(directory)) return;
        try
        {
            var body = new StringBuilder();
            body.AppendLine($"Start: {start:yyyy-MM-dd HH:mm:ss}");
            body.AppendLine($"End: {(end.HasValue ? end.Value.ToString("yyyy-MM-dd HH:mm:ss") : "Open")}");
            body.AppendLine();
            foreach (var line in lines) body.AppendLine(line);
            var path = PathFor(start);
            var temp = path + ".tmp";
            File.WriteAllText(temp, body.ToString());
            File.Move(temp, path, true);
        }
        catch (Exception ex) { Plugin.Log.Error($"[StatsReport] Save failed: {ex.Message}"); }
    }

    public static void MoveStart(DateTime oldStart, DateTime newStart)
    {
        try
        {
            var oldPath = PathFor(oldStart);
            if (File.Exists(oldPath)) File.Move(oldPath, PathFor(newStart), true);
        }
        catch (Exception ex) { Plugin.Log.Error($"[StatsReport] Rename failed: {ex.Message}"); }
    }

    public static void Close(DateTime start, DateTime end)
    {
        var path = PathFor(start);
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
