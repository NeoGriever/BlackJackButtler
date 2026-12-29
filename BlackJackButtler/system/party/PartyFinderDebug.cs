using System;
using System.IO;
using Dalamud.Game.Text.SeStringHandling;

namespace BlackJackButtler;

// One trace per submission. Logging failures must never interrupt the game UI.
internal sealed class PartyFinderDebug
{
    private StreamWriter? writer;
    private readonly long started = Environment.TickCount64;
    private string? lastWait;
    private long nextReport;
    private int frames;

    internal PartyFinderDebug()
    {
        try
        {
            var directory = Directory.CreateDirectory(Path.Combine(Plugin.PluginInterface.GetPluginConfigDirectory(), "DEBUGPF"));
            var file = $"PF-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}-{Guid.NewGuid():N}.txt";
            writer = new StreamWriter(Path.Combine(directory.FullName, file)) { AutoFlush = true };
            Plugin.ToastGui.ErrorToast += OnErrorToast;
        }
        catch (Exception ex) { Disable(ex); }
    }

    private void OnErrorToast(ref SeString message, ref bool isHandled)
    {
        // Toasts have no recruitment ID. Report them as context, never as confirmation.
        var text = System.Text.RegularExpressions.Regex.Replace(message.TextValue, @"\d+", "#");
        Write($"Game error during attempt (source unknown): {text.ReplaceLineEndings(" ")}");
    }

    internal void Write(string action)
    {
        if (writer == null) return;
        try
        {
            writer.WriteLine($"{DateTime.UtcNow:O} +{Environment.TickCount64 - started,5}ms frame={frames} {action}");
        }
        catch (Exception ex) { Disable(ex); }
    }

    internal void Tick() => frames++;

    internal void Wait(string reason)
    {
        long now = Environment.TickCount64;
        if (reason == lastWait && now < nextReport) return;
        lastWait = reason;
        nextReport = now + 500;
        Write($"WAIT {reason}");
    }

    internal void Finish(string result)
    {
        Write(result);
        Disable(null);
    }

    private void Disable(Exception? error)
    {
        Plugin.ToastGui.ErrorToast -= OnErrorToast;
        try { writer?.Dispose(); }
        catch (Exception ex) { error ??= ex; }
        writer = null;
        if (error != null) Plugin.Log.Warning(error, "Could not write Party Finder diagnostics.");
    }
}
