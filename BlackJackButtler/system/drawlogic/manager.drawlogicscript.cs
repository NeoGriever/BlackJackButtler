using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;

namespace BlackJackButtler;

public static class DrawLogicScriptManager
{
    private static string _baseDir = string.Empty;
    private static string _configDir = string.Empty;
    private static Configuration? _config;
    private static readonly Dictionary<string, string> _scriptCache = new();

    private static string? _autoReloadPath;
    private static DateTime _lastAutoReloadCheck;

    public const string DefaultScriptName = "Player Hands";
    public const string DefaultScriptFileName = "player hands.txt";
    // Only migrate exact bundled scripts, normalized to LF with outer whitespace removed.
    private const string PlayerCrossHash = "7ECE276143AB49E848B33B322A30C12CF5CAB852CED0BFDF64FB06C0F087AECA";
    private const string UnscaledPlayerHandsHash = "0DBB4E5316035F6BD77A5EB96CE0A474F4A048A5134309EFDC872FF46F78F6CF";
    private const string FixedSpacingPlayerHandsHash = "DE76948BFC2C15F03DE1A6F5793A6D539A50E689E8AC8442D46B999EAFB77112";
    private const string LegacyUnitsPlayerHandsHash = "EA6F003FAFD394BD2E9D4FCC6F0248BF575197B07E03D4DB7B259EF322C6CEFE";
    private const string DefaultScriptContent = """
// Player Hands. Offsets and hand spacing are in yalms.
SetVar("dx", <cameraPosition>.x - <pos>.x - <OffsetX>)
SetVar("dy", <cameraPosition>.y - <pos>.y - <OffsetY> - 1.3)
SetVar("dz", <cameraPosition>.z - <pos>.z - <OffsetZ>)
SetVar("dist", Sqrt(GetVar("dx") * GetVar("dx") + GetVar("dy") * GetVar("dy") + GetVar("dz") * GetVar("dz")))
SetLineThickness(Clamp(8 * <Scale> / Max(1, GetVar("dist")), 0.4, 3))

IterateHand {
    IterateCard {
        // Center single cards and spread larger hands symmetrically.
        SetVar("yaw", AlterRot(<cameraDirection>, <OffsetR>))
        SetVar("span", <CardsTotal> - 1)
        SetVar("a", (<CardIndex> - GetVar("span") * 0.5) * 1.3 / Max(1, GetVar("span")))
        SetVar("radius", Max(0.4, GetVar("span") * 0.09) * <Scale>)
        SetVar("wx", Sin(GetVar("a") - GetVar("yaw")) * GetVar("radius"))
        SetVar("wz", -Cos(GetVar("a") - GetVar("yaw")) * GetVar("radius"))
        SetVar("y", <pos>.y + <OffsetY> + 1.3 + <HandIndex> * <HandSpacing> * <Scale>)

        SetDrawColor(0, 0, 0, 1)
        SetFillColor(1, 1, 1, 0.85)
        BeginShape(<pos>.x + <OffsetX> + GetVar("wx"), GetVar("y"), <pos>.z + <OffsetZ> + GetVar("wz"))
        SetVar("r", 0.015 * <Scale>)
        SetVar("hw", 0.045 * <Scale>)
        SetVar("hh", 0.08 * <Scale>)
        SetVar("innerW", Minus(GetVar("hw"), GetVar("r")))
        SetVar("innerH", Minus(GetVar("hh"), GetVar("r")))

        BeginPath()
        // Start Top-Right Corner Arc (5 Segments)
        MoveTo(GetVar("innerW"), GetVar("hh"), 0)
        LineTo(Plus(GetVar("innerW"), Mul(GetVar("r"), 0.38)), Plus(GetVar("innerH"), Mul(GetVar("r"), 0.92)), 0)
        LineTo(Plus(GetVar("innerW"), Mul(GetVar("r"), 0.70)), Plus(GetVar("innerH"), Mul(GetVar("r"), 0.70)), 0)
        LineTo(Plus(GetVar("innerW"), Mul(GetVar("r"), 0.92)), Plus(GetVar("innerH"), Mul(GetVar("r"), 0.38)), 0)
        LineTo(GetVar("hw"), GetVar("innerH"), 0)

        // Bottom-Right Corner Arc
        LineTo(GetVar("hw"), Mul(GetVar("innerH"), -1), 0)
        LineTo(Plus(GetVar("innerW"), Mul(GetVar("r"), 0.92)), Minus(Mul(GetVar("innerH"), -1), Mul(GetVar("r"), 0.38)), 0)
        LineTo(Plus(GetVar("innerW"), Mul(GetVar("r"), 0.70)), Minus(Mul(GetVar("innerH"), -1), Mul(GetVar("r"), 0.70)), 0)
        LineTo(Plus(GetVar("innerW"), Mul(GetVar("r"), 0.38)), Minus(Mul(GetVar("innerH"), -1), Mul(GetVar("r"), 0.92)), 0)
        LineTo(GetVar("innerW"), Mul(GetVar("hh"), -1), 0)

        // Bottom-Left Corner Arc
        LineTo(Mul(GetVar("innerW"), -1), Mul(GetVar("hh"), -1), 0)
        LineTo(Minus(Mul(GetVar("innerW"), -1), Mul(GetVar("r"), 0.38)), Minus(Mul(GetVar("innerH"), -1), Mul(GetVar("r"), 0.92)), 0)
        LineTo(Minus(Mul(GetVar("innerW"), -1), Mul(GetVar("r"), 0.70)), Minus(Mul(GetVar("innerH"), -1), Mul(GetVar("r"), 0.70)), 0)
        LineTo(Minus(Mul(GetVar("innerW"), -1), Mul(GetVar("r"), 0.92)), Minus(Mul(GetVar("innerH"), -1), Mul(GetVar("r"), 0.38)), 0)
        LineTo(Mul(GetVar("hw"), -1), Mul(GetVar("innerH"), -1), 0)

        // Top-Left Corner Arc
        LineTo(Mul(GetVar("hw"), -1), GetVar("innerH"), 0)
        LineTo(Minus(Mul(GetVar("innerW"), -1), Mul(GetVar("r"), 0.92)), Plus(GetVar("innerH"), Mul(GetVar("r"), 0.38)), 0)
        LineTo(Minus(Mul(GetVar("innerW"), -1), Mul(GetVar("r"), 0.70)), Plus(GetVar("innerH"), Mul(GetVar("r"), 0.70)), 0)
        LineTo(Minus(Mul(GetVar("innerW"), -1), Mul(GetVar("r"), 0.38)), Plus(GetVar("innerH"), Mul(GetVar("r"), 0.92)), 0)
        LineTo(Mul(GetVar("innerW"), -1), GetVar("hh"), 0)
        ClosePath()

        // Use the suit colors from Settings > Visual.
        SetDrawColor(<CardColorR>, <CardColorG>, <CardColorB>, 1)
        SetFillColor(<CardColorR>, <CardColorG>, <CardColorB>, 0)
        IterateLetter {
            DrawChar(<letter>, ((<letterTotal> - 1) * 0.5 - <letterIndex>) * 0.035 * <Scale>, 0, 0.035 * <Scale>)
        }
        FinishShape()
        Rotate(GetVar("yaw"))
        Draw()
    }
}
""";

    public static void Init(string configDir, Configuration config)
    {
        _configDir = configDir;
        _config = config;
        _baseDir = GetBaseDir(config);
        EnsureBaseDir();
        if (UpgradeDefaults(config)) config.Save();
        MigrateInlineScripts(config.DrawLogicEntries);
    }

    public static void Dispose()
    {
        ClearAutoReload();
        _scriptCache.Clear();
    }

    private static string GetBaseDir(Configuration config)
    {
        if (!string.IsNullOrEmpty(config.DrawLogicScriptDir))
            return config.DrawLogicScriptDir;
        return Path.Combine(_configDir, "drawlogic");
    }

    private static void EnsureBaseDir()
    {
        if (!Directory.Exists(_baseDir))
            Directory.CreateDirectory(_baseDir);
    }

    public static string ReadScript(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return "";
        if (_scriptCache.TryGetValue(relativePath, out var cached)) return cached;

        var fullPath = Path.Combine(_baseDir, relativePath);
        if (!File.Exists(fullPath)) return "";

        try
        {
            var content = File.ReadAllText(fullPath);
            _scriptCache[relativePath] = content;
            return content;
        }
        catch { return ""; }
    }

    public static void WriteScript(string relativePath, string content)
    {
        if (string.IsNullOrEmpty(relativePath)) return;
        EnsureBaseDir();

        var fullPath = Path.Combine(_baseDir, relativePath);
        try
        {
            File.WriteAllText(fullPath, content);
            _scriptCache[relativePath] = content;
        }
        catch { }
    }

    public static string ReloadScript(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return "";
        _scriptCache.Remove(relativePath);

        var fullPath = Path.Combine(_baseDir, relativePath);
        if (!File.Exists(fullPath)) return "";

        try
        {
            var content = File.ReadAllText(fullPath);
            _scriptCache[relativePath] = content;
            return content;
        }
        catch { return ""; }
    }

    public static string CreateNewFile(int index)
    {
        EnsureBaseDir();
        var fileName = $"{index}.txt";
        var fullPath = Path.Combine(_baseDir, fileName);

        while (File.Exists(fullPath))
        {
            index++;
            fileName = $"{index}.txt";
            fullPath = Path.Combine(_baseDir, fileName);
        }

        File.WriteAllText(fullPath, "");
        return fileName;
    }

    public static void SoftDeleteFile(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return;
        var fullPath = Path.Combine(_baseDir, relativePath);
        if (!File.Exists(fullPath)) return;

        try
        {
            var nameWithoutExt = Path.GetFileNameWithoutExtension(relativePath);
            var now = DateTime.Now;
            var newName = $"{nameWithoutExt}.del.{now:yyyy-MM-dd}.{now:HH-mm-ss}.txt";
            var newPath = Path.Combine(_baseDir, newName);
            File.Move(fullPath, newPath);
            _scriptCache.Remove(relativePath);
        }
        catch { }
    }

    public static void SetAutoReload(string relativePath)
    {
        ClearAutoReload();
        if (string.IsNullOrEmpty(relativePath)) return;
        _autoReloadPath = relativePath;
        _lastAutoReloadCheck = DateTime.MinValue;
    }

    public static void ClearAutoReload()
    {
        _autoReloadPath = null;
    }

    public static bool CheckAndApplyFileChange(DrawLogicEntry entry)
    {
        // A saved Auto-Reload checkbox can be active before the editor has been opened.
        if (!entry.AutoReload || string.IsNullOrEmpty(entry.ScriptPath)) return false;
        if (_autoReloadPath != entry.ScriptPath) SetAutoReload(entry.ScriptPath);

        var now = DateTime.UtcNow;
        if ((now - _lastAutoReloadCheck).TotalSeconds < 1.0) return false;
        _lastAutoReloadCheck = now;

        var content = ReloadScript(entry.ScriptPath);
        if (content.Length == 0 || content == entry.Script) return false;

        entry.Script = content;
        return true;
    }

    public static void MigrateInlineScripts(List<DrawLogicEntry> entries)
    {
        bool changed = false;
        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            if (!string.IsNullOrEmpty(entry.Script) && string.IsNullOrEmpty(entry.ScriptPath))
            {
                var path = CreateNewFile(i);
                WriteScript(path, entry.Script);
                entry.ScriptPath = path;
                entry.Script = "";
                changed = true;
            }
        }
        if (changed)
            _config?.Save();
    }

    private static bool IsLegacy(string script) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(script))) is PlayerCrossHash or UnscaledPlayerHandsHash or FixedSpacingPlayerHandsHash or LegacyUnitsPlayerHandsHash;

    internal static bool UpgradeDefaults(Configuration config) =>
        UpgradeScripts(config.DrawLogicEntries, ref config.DrawLogicStartEntry, snapshot: false);

    internal static void UpgradeSnapshot(JObject data)
    {
        if (data["DrawLogicEntries"] is not JArray scripts || !scripts.OfType<JObject>().Any(
            e => e["Name"]?.ToString() is "Player Cross" or "Visualize Cards"
                || (e["Name"]?.ToString() == DefaultScriptName && e["Script"]?.ToString() != DefaultScriptContent))) return;
        if (scripts.Any(e => e is not JObject)) return;
        List<DrawLogicEntry>? entries;
        try { entries = scripts.ToObject<List<DrawLogicEntry>>(); }
        catch (Newtonsoft.Json.JsonException) { return; }
        var start = data["DrawLogicStartEntry"]?.ToString() ?? "";
        if (entries == null || !UpgradeScripts(entries, ref start, snapshot: true)) return;
        for (int i = 0; i < entries.Count; i++)
        {
            if (scripts[i]["Name"]?.ToString() != entries[i].Name)
                scripts[i]["Name"] = entries[i].Name;
            if (scripts[i]["Script"]?.ToString() != entries[i].Script && entries[i].Script == DefaultScriptContent)
                scripts[i]["Script"] = entries[i].Script;
        }
        data["DrawLogicStartEntry"] = start;
    }

    private static bool UpgradeScripts(List<DrawLogicEntry> entries, ref string start, bool snapshot)
    {
        bool changed = false;
        foreach (var entry in entries)
        {
            var path = entry.ScriptPath;
            if (!string.IsNullOrEmpty(path) && Path.GetFileName(path) != path) continue;
            var inline = (entry.Script ?? "").ReplaceLineEndings("\n").Trim();
            if (inline.Length > 0 && inline != DefaultScriptContent && !IsLegacy(inline)) continue;

            var hasFile = !string.IsNullOrEmpty(path) && File.Exists(Path.Combine(_baseDir, path));
            var content = hasFile ? ReloadScript(path).ReplaceLineEndings("\n").Trim() : inline;
            // An edited file takes precedence over an old cached copy.
            if (content != DefaultScriptContent && !IsLegacy(content)) continue;
            if (!snapshot && hasFile && content != DefaultScriptContent)
            {
                WriteScript(path, DefaultScriptContent);
                if (ReadScript(path) != DefaultScriptContent) continue;
            }
            if (!snapshot && !hasFile)
            {
                entry.ScriptPath = CreateDefaultScript();
                changed = true;
            }
            if (inline != DefaultScriptContent)
            {
                entry.Script = DefaultScriptContent;
                changed = true;
            }
            if (entry.Name is "Player Cross" or "Visualize Cards")
            {
                var name = DefaultScriptName;
                for (int i = 2; entries.Any(e => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase)); i++)
                    name = $"{DefaultScriptName} {i}";
                if (start == entry.Name) start = name;
                entry.Name = name;
                changed = true;
            }
        }
        return changed;
    }

    public static string CreateDefaultScript()
    {
        EnsureBaseDir();
        var path = DefaultScriptFileName;
        if (File.Exists(Path.Combine(_baseDir, path)))
        {
            if (ReloadScript(path).ReplaceLineEndings("\n").Trim() == DefaultScriptContent) return path;
            path = CreateNewFile(0);
        }
        WriteScript(path, DefaultScriptContent);
        return path;
    }

    public static string GetBaseDirDisplay() => _baseDir;

    public static string GetBaseDir() => _baseDir;
}
