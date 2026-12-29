using System;
using System.Globalization;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private long _addressCopiedUntil;
    private readonly NewsTicker _newsTicker = new();
    internal void UpdateNewsTicker() => _newsTicker.Update(!_config.DisableNewsTicker);

    private static float TimerStripHeight => Math.Max(12f, MathF.Ceiling(ImGui.GetTextLineHeight() * .875f));
    private const float TimerStripGap = 2f;

    private static float GetStatusBarHeight()
    {
        ImGui.PushFont(UiBuilder.MonoFont);
        var height = ImGui.GetTextLineHeightWithSpacing() + TimerStripHeight + TimerStripGap;
        ImGui.PopFont();
        return height;
    }

    private static (string Prefix, string Amount) FormatStatusAmount(long result)
    {
        const string padding = "000,000,000";
        var amount = Math.Abs((decimal)result).ToString("N0", CultureInfo.InvariantCulture);
        var sign = result < 0 ? "- " : "+ ";
        return (sign + padding[..Math.Max(0, padding.Length - amount.Length)], amount);
    }

    private static string FormatTableTime(bool tableOpen, bool statisticsRunning, TimeSpan elapsed)
        => tableOpen && statisticsRunning
            ? $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}"
            : "--:--:--";

    private void DrawStatusBar()
    {
        const float resizeGripPadding = 25f;
        var table = SessionManager.Table;
        var result = StatsManager.StartTime.HasValue ? CalculateBankStatistics().Result : 0L;
        var (prefix, amount) = FormatStatusAmount(result);
        var time = FormatTableTime(IsRecognitionActive, StatsManager.IsRunning, table.Elapsed);
        var details = $" | {table.PlayerKeys.Count,3} Players | {table.HandsPlayed,3} Hands | Table-Time: {time} | ";
        var phase = GameEngine.CurrentPhase.ToString();
        var address = _housingAddress;

        ImGui.PushFont(UiBuilder.MonoFont);
        var width = Math.Max(1f, ImGui.GetContentRegionAvail().X - resizeGripPadding);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(ImGui.GetStyle().ItemSpacing.X, TimerStripGap));
        DrawTimerStrip(width, TimerStripHeight);
        ImGui.PopStyleVar();

        var position = ImGui.GetCursorScreenPos();
        var size = new Vector2(width, ImGui.GetTextLineHeight());
        if (_page == Page.Main && _debugDemo?.OnMain != true)
            _tutorial.Mark(Tour.Status, position, position + size);
        var right = position.X + size.X;
        var draw = ImGui.GetWindowDrawList();
        draw.PushClipRect(position, position + size, true);

        void Write(string text, uint color)
        {
            draw.AddText(position, color, text);
            position.X += ImGui.CalcTextSize(text).X;
        }

        var normal = ImGui.GetColorU32(ImGuiCol.Text);
        var amountColor = result < 0 ? new Vector4(1f, 0.55f, 0.15f, 1f) : new Vector4(0.35f, 1f, 0.55f, 1f);
        Write(prefix, ImGui.GetColorU32(new Vector4(0.38f, 0.38f, 0.38f, 1f)));
        Write(amount, ImGui.GetColorU32(amountColor));
        Write(details, normal);
        Write(phase, ImGui.GetColorU32(new Vector4(1f, 0.65f, 0.2f, 1f)));

        draw.PopClipRect();

        var addressWidth = ImGui.CalcTextSize(address).X;
        if (!_config.DisableNewsTicker) _newsTicker.Draw(position, right - addressWidth - position.X, normal);
        if (addressWidth > 0 && right - addressWidth >= position.X + 12f)
        {
            ImGui.Dummy(new Vector2(size.X - addressWidth, size.Y));
            ImGui.SameLine(0f, 0f);
            if (ImGui.InvisibleButton("##copy_housing_address", new Vector2(addressWidth, size.Y)))
            {
                ImGui.SetClipboardText(address);
                _addressCopiedUntil = Environment.TickCount64 + 15_000;
            }
            var hovered = ImGui.IsItemHovered();
            draw.AddText(ImGui.GetItemRectMin(), hovered ? ImGui.GetColorU32(new Vector4(0.4f, 0.8f, 1f, 1f)) : normal, address);
            if (hovered)
            {
                ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                if (Environment.TickCount64 < _addressCopiedUntil)
                    ImGui.SetTooltip("Address copied");
            }
        }
        else
        {
            ImGui.Dummy(size);
            if ((addressWidth > 0 || position.X > right) && ImGui.IsItemHovered())
                ImGui.SetTooltip($"{prefix}{amount}{details}{phase}  {address}");
        }
        ImGui.PopFont();
    }
}
