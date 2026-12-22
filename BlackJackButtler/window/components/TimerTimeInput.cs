using System;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

internal static class TimerTimeInput
{
    // Keep saved schedules in seconds. Only an explicit edit changes an older, finer-grained time.
    public static bool Draw(string id, ref int totalSeconds, int minMinutes, int maxMinutes, bool disabled = false)
    {
        ImGui.PushID(id);
        if (disabled) ImGui.BeginDisabled();
        ImGui.BeginGroup();
        var minutes = Math.Clamp(totalSeconds / 60, minMinutes, maxMinutes);
        var hours = minutes / 60;
        minutes %= 60;
        var changed = DrawPart("Hours", ref hours, maxMinutes >= 6000);
        ImGui.SameLine(0, 4);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(":");
        ImGui.SameLine(0, 4);
        changed |= DrawPart("Minutes", ref minutes, false);
        if (changed)
            totalSeconds = Math.Clamp(hours * 60 + minutes, minMinutes, maxMinutes) * 60;
        if (totalSeconds % 60 != 0)
        {
            ImGui.SameLine();
            ImGui.TextDisabled("*");
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("This saved time has sub-minute precision. Editing it will use whole minutes.");
        }
        ImGui.EndGroup();
        if (disabled) ImGui.EndDisabled();
        ImGui.PopID();
        return changed;
    }

    private static bool DrawPart(string label, ref int value, bool longHours)
    {
        ImGui.PushID(label);
        bool down = ImGui.ArrowButton("##down", ImGuiDir.Down);
        ImGui.SameLine(0, 2);
        ImGui.SetNextItemWidth(ImGui.CalcTextSize("000").X + ImGui.GetStyle().FramePadding.X * 2 + 4);
        string text = value.ToString("D2");
        bool edited = ImGui.InputText("##value", ref text, longHours ? 4 : 3,
            ImGuiInputTextFlags.CharsDecimal | ImGuiInputTextFlags.AutoSelectAll);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip(label);
        ImGui.SameLine(0, 2);
        bool up = ImGui.ArrowButton("##up", ImGuiDir.Up);
        ImGui.PopID();

        if (up || down) value += up ? 1 : -1;
        else if (edited && int.TryParse(text, out var input)) value = Math.Max(0, input);
        else return false;
        return true;
    }

    public static bool DrawNumber(string id, ref int value, float width)
    {
        ImGui.SetNextItemWidth(width);
        if (!ImGui.InputInt($"##{id}", ref value, 0, 0)) return false;
        value = Math.Max(0, value);
        return true;
    }
}
