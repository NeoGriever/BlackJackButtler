using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

// A fixed three-column time editor. All positions are relative to the group's origin.
internal static class TimerTimeInput
{
    public const float FieldWidth = 62f;
    public const float ColumnGap = 12f;
    public const float Width = FieldWidth * 3f + ColumnGap * 2f;
    private const float ArrowWidth = 40f;
    private const float ArrowHeight = 18f;
    private const float VerticalGap = 2f;
    public static float Height => ArrowHeight * 2f + ImGui.GetFrameHeight() + VerticalGap * 2f;

    public static bool Draw(string id, ref int totalSeconds, int minimum, int maximum, bool disabled = false)
    {
        ImGui.PushID(id);
        if (disabled) ImGui.BeginDisabled();
        ImGui.BeginGroup();
        var origin = ImGui.GetCursorPos();
        var inputTop = ArrowHeight + VerticalGap;
        var inputHeight = ImGui.GetFrameHeight();
        var downTop = inputTop + inputHeight + VerticalGap;
        var parts = new[] { totalSeconds / 3600, totalSeconds / 60 % 60, totalSeconds % 60 };
        var changed = false;

        for (var index = 0; index < 3; index++)
        {
            ImGui.PushID(index);
            var x = index * (FieldWidth + ColumnGap);
            ImGui.SetCursorPos(origin + new Vector2(x + (FieldWidth - ArrowWidth) * .5f, 0f));
            if (DrawArrow("up", true)) { parts[index]++; changed = true; }

            ImGui.SetCursorPos(origin + new Vector2(x, inputTop));
            ImGui.SetNextItemWidth(FieldWidth);
            if (ImGui.InputInt("##value", ref parts[index], 0, 0)) changed = true;
            DrawRightAlignedValue(parts[index]);

            ImGui.SetCursorPos(origin + new Vector2(x + (FieldWidth - ArrowWidth) * .5f, downTop));
            if (DrawArrow("down", false)) { parts[index]--; changed = true; }
            ImGui.PopID();
        }

        for (var index = 0; index < 2; index++)
        {
            var x = (index + 1) * FieldWidth + index * ColumnGap + 3f;
            ImGui.SetCursorPos(origin + new Vector2(x, inputTop + (inputHeight - ImGui.GetTextLineHeight()) * .5f));
            ImGui.TextUnformatted(":");
        }
        ImGui.EndGroup();
        if (disabled) ImGui.EndDisabled();
        ImGui.PopID();

        if (!changed) return false;
        totalSeconds = Math.Clamp(parts[0] * 3600 + parts[1] * 60 + parts[2], minimum, maximum);
        return true;
    }

    public static bool DrawNumber(string id, ref int value, float width, int minimum = 0)
    {
        ImGui.PushID(id);
        ImGui.SetNextItemWidth(width);
        var changed = ImGui.InputInt("##number", ref value, 0, 0);
        value = Math.Max(minimum, value);
        DrawRightAlignedValue(value);
        ImGui.PopID();
        return changed;
    }

    private static bool DrawArrow(string id, bool up)
    {
        ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(.13f, .43f, .63f, 1f));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(.19f, .56f, .77f, 1f));
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(.10f, .34f, .54f, 1f));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 4f);
        var clicked = ImGui.Button($"##{id}", new Vector2(ArrowWidth, ArrowHeight));
        var min = ImGui.GetItemRectMin();
        var midX = min.X + ArrowWidth * .5f;
        var midY = min.Y + ArrowHeight * .5f;
        var ink = ImGui.GetColorU32(new Vector4(.04f, .10f, .14f, 1f));
        var draw = ImGui.GetWindowDrawList();
        if (up)
        {
            draw.AddLine(new Vector2(midX - 5f, midY + 2f), new Vector2(midX, midY - 3f), ink, 2f);
            draw.AddLine(new Vector2(midX, midY - 3f), new Vector2(midX + 5f, midY + 2f), ink, 2f);
        }
        else
        {
            draw.AddLine(new Vector2(midX - 5f, midY - 2f), new Vector2(midX, midY + 3f), ink, 2f);
            draw.AddLine(new Vector2(midX, midY + 3f), new Vector2(midX + 5f, midY - 2f), ink, 2f);
        }
        ImGui.PopStyleVar();
        ImGui.PopStyleColor(3);
        return clicked;
    }

    private static void DrawRightAlignedValue(int value)
    {
        if (ImGui.IsItemActive()) return;
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var hovered = ImGui.IsItemHovered();
        var background = ImGui.GetColorU32(hovered ? ImGuiCol.FrameBgHovered : ImGuiCol.FrameBg);
        var draw = ImGui.GetWindowDrawList();
        draw.AddRectFilled(min + new Vector2(2f, 2f), max - new Vector2(2f, 2f), background);
        var text = value.ToString("D2");
        var textSize = ImGui.CalcTextSize(text);
        draw.AddText(new Vector2(max.X - textSize.X - 5f, min.Y + (max.Y - min.Y - textSize.Y) * .5f),
            ImGui.GetColorU32(ImGuiCol.Text), text);
    }
}
