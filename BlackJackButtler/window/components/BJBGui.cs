using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using BlackJackButtler.Themes;

namespace BlackJackButtler.Windows;

internal static class BJBGui
{
    public static Vector4 ButtonTextColor = new Vector4(1f, 1f, 1f, 1f);
    public static readonly Vector4 OrangeHighlightTextColor = new Vector4(0f, 0f, 0f, 1f);
    public static GilVisualMode GilVisual = GilVisualMode.FixedGroup;
    public static Vector4? ThemeHighlightButton;
    public static Vector4? ThemeHighlightText;
    public static ThemeCorners? ThemeButtonCorners;
    public static ThemeFont? ThemeButtonFont;
    public static float ThemeWindowFontScale = 1f;

    private static bool DrawButton(string label, Vector2 size, bool small = false)
    {
        var font = ThemeButtonFont;
        var pushMono = font != null && font.Family.Equals("Mono", StringComparison.OrdinalIgnoreCase);
        if (pushMono) ImGui.PushFont(UiBuilder.MonoFont);
        var scale = font == null ? ThemeWindowFontScale : Math.Clamp(font.Size, 0.5f, 3f);
        if (font != null) ImGui.SetWindowFontScale(scale);
        var fontColor = Vector4.Zero;
        var pushColor = font != null && ThemeDefinition.TryColor(font.Color, out fontColor);
        if (pushColor) ImGui.PushStyleColor(ImGuiCol.Text, fontColor);
        var corners = ThemeButtonCorners;
        var custom = corners?.Rounding is > 0f && !(corners.TopLeft && corners.TopRight && corners.BottomLeft && corners.BottomRight);
        bool clicked;
        if (!custom)
        {
            clicked = small ? ImGui.SmallButton(label) : ImGui.Button(label, size);
        }
        else
        {
            var visible = label.Split(new[] { "##" }, 2, StringSplitOptions.None)[0];
            var textSize = ImGui.CalcTextSize(visible);
            var padding = ImGui.GetStyle().FramePadding;
            var actualSize = new Vector2(size.X > 0 ? size.X : textSize.X + 2f * padding.X, size.Y > 0 ? size.Y : textSize.Y + (small ? 0f : 2f * padding.Y));
            clicked = ImGui.InvisibleButton(label, actualSize);
            var slot = ImGui.IsItemActive() ? ImGuiCol.ButtonActive : ImGui.IsItemHovered() ? ImGuiCol.ButtonHovered : ImGuiCol.Button;
            var start = ImGui.GetItemRectMin();
            var end = ImGui.GetItemRectMax();
            ImGui.GetWindowDrawList().AddRectFilled(start, end, ImGui.GetColorU32(slot), corners!.Rounding!.Value, corners.Flags);
            ImGui.GetWindowDrawList().AddText(start + (actualSize - textSize) * 0.5f, ImGui.GetColorU32(ImGuiCol.Text), visible);
        }
        if (pushColor) ImGui.PopStyleColor();
        if (font != null) ImGui.SetWindowFontScale(ThemeWindowFontScale);
        if (pushMono) ImGui.PopFont();
        return clicked;
    }
    private sealed class LongInputState
    {
        public bool IsEditing;
        public bool FocusPending;
        public string Text = string.Empty;
    }

    private static readonly Dictionary<uint, LongInputState> LongInputStates = new();

    public static bool MatchesFilter(string filter, params string?[] haystacks)
    {
        if (string.IsNullOrWhiteSpace(filter)) return true;
        if (haystacks == null) return false;
        foreach (var h in haystacks)
        {
            if (!string.IsNullOrEmpty(h) && h.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }
        return false;
    }

    public static bool MatchesFilter(string filter, string? name, IEnumerable<string?>? lines)
    {
        if (string.IsNullOrWhiteSpace(filter)) return true;
        if (!string.IsNullOrEmpty(name) && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0) return true;
        if (lines != null)
        {
            foreach (var l in lines)
                if (!string.IsNullOrEmpty(l) && l.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0) return true;
        }
        return false;
    }

    public static void DrawFilterBar(string id, ref string filter, string placeholder = "Search...")
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        ImGui.SetNextItemWidth(300f);
        ImGui.InputTextWithHint($"##bjb_filter_{id}", placeholder, ref filter, 128);
        ImGui.PopStyleColor();
        if (!string.IsNullOrEmpty(filter))
        {
            ImGui.SameLine();
            if (ImGui.SmallButton($"X##bjb_filter_clear_{id}")) filter = string.Empty;
        }
    }

    public static bool Button(string label)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = DrawButton(label, default);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool Button(string label, Vector2 size)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = DrawButton(label, size);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool Button(string label, Vector2 size, Vector4 textColor)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ThemeHighlightText ?? textColor);
        var r = DrawButton(label, size);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool Button(string label, Vector4 textColor)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ThemeHighlightText ?? textColor);
        var r = DrawButton(label, default);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool ButtonHighlighted(string label, Vector4 buttonColor, Vector4 textColor)
    {
        ImGui.PushStyleColor(ImGuiCol.Button, ThemeHighlightButton ?? buttonColor);
        ImGui.PushStyleColor(ImGuiCol.Text, ThemeHighlightText ?? textColor);
        var r = DrawButton(label, default);
        ImGui.PopStyleColor(2);
        return r;
    }

    public static bool ButtonHighlighted(string label, Vector2 size, Vector4 buttonColor, Vector4 textColor)
    {
        ImGui.PushStyleColor(ImGuiCol.Button, ThemeHighlightButton ?? buttonColor);
        ImGui.PushStyleColor(ImGuiCol.Text, ThemeHighlightText ?? textColor);
        var r = DrawButton(label, size);
        ImGui.PopStyleColor(2);
        return r;
    }

    public static bool SmallButton(string label)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = DrawButton(label, default, true);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool SmallButton(string label, Vector4 textColor)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ThemeHighlightText ?? textColor);
        var r = DrawButton(label, default, true);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool SmallButtonHighlighted(string label, Vector4 buttonColor, Vector4 textColor)
    {
        ImGui.PushStyleColor(ImGuiCol.Button, ThemeHighlightButton ?? buttonColor);
        ImGui.PushStyleColor(ImGuiCol.Text, ThemeHighlightText ?? textColor);
        var r = DrawButton(label, default, true);
        ImGui.PopStyleColor(2);
        return r;
    }

    public static bool InputInt(string label, ref int v, int step, int? defaultValue = null)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = BJBStepInput.InputInt(label, ref v, step, defaultValue);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool InputLong(string label, ref long v, long step, long step_fast, long? defaultValue = null)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = BJBStepInput.InputLong(label, ref v, step, step_fast, defaultValue);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool InputLongNoButtons(string label, ref long v)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = ImGui.InputLong(label, ref v, 0, 0);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool InputLongFormatted(string label, ref long value, Vector4? textColor = null)
    {
        var stateKey = ImGui.GetID(label);
        if (!LongInputStates.TryGetValue(stateKey, out var state))
        {
            state = new LongInputState();
            LongInputStates[stateKey] = state;
        }

        ImGui.PushFont(UiBuilder.MonoFont);
        if (!state.IsEditing)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, textColor ?? ButtonTextColor);
            ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.25f, 0.25f, 0.25f, 0.35f));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.35f, 0.35f, 0.35f, 0.45f));
            ImGui.PushStyleVar(ImGuiStyleVar.ButtonTextAlign, new Vector2(1f, 0.5f));
            var clicked = ImGui.Button($"{FormatGil(value, GilVisual)}##gil_label_{label}", new Vector2(ImGui.CalcItemWidth(), 0f));
            ImGui.PopStyleVar();
            ImGui.PopStyleColor(4);
            if (clicked)
            {
                state.Text = value.ToString(CultureInfo.InvariantCulture);
                state.IsEditing = true;
                state.FocusPending = true;
            }
            ImGui.PopFont();
            return false;
        }

        if (state.FocusPending)
        {
            ImGui.SetKeyboardFocusHere();
            state.FocusPending = false;
        }
        ImGui.PushStyleColor(ImGuiCol.Text, textColor ?? ButtonTextColor);
        var submitted = ImGui.InputText(label, ref state.Text, 64, ImGuiInputTextFlags.AutoSelectAll | ImGuiInputTextFlags.EnterReturnsTrue);
        ImGui.PopStyleColor();

        var valueChanged = false;
        if (submitted)
        {
            var normalized = state.Text.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
            if (long.TryParse(normalized, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed)
                && parsed != value)
            {
                value = parsed;
                valueChanged = true;
            }
            state.IsEditing = false;
        }
        else if (ImGui.IsItemDeactivated())
        {
            state.IsEditing = false;
        }

        ImGui.PopFont();
        return valueChanged;
    }

    private static string FormatGil(long value, GilVisualMode mode) => mode switch
    {
        GilVisualMode.Plain => value.ToString(CultureInfo.InvariantCulture),
        GilVisualMode.Grouped => value.ToString("N0", CultureInfo.InvariantCulture),
        GilVisualMode.FixedGroup => FormatFixedGil(value),
        _ => value.ToString(CultureInfo.InvariantCulture),
    };

    private static string FormatFixedGil(long value)
    {
        var digits = value.ToString(CultureInfo.InvariantCulture).PadLeft(9, ' ');
        return $"{digits[..^6]},{digits[^6..^3]},{digits[^3..]}";
    }


    public static bool InputFloat(string label, ref float v, float step, float step_fast, string format, float? defaultValue = null)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = BJBStepInput.InputFloat(label, ref v, step, step_fast, format, defaultValue);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool DragInt(string label, ref int v, float speed, int min, int max, string format)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = ImGui.DragInt(label, ref v, speed, min, max, format);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool SliderFloat(string label, ref float v, float v_min, float v_max, string format)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = ImGui.SliderFloat(label, ref v, v_min, v_max, format);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool DragFloat(string label, ref float v, float v_speed, float v_min, float v_max, string format)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = ImGui.DragFloat(label, ref v, v_speed, v_min, v_max, format);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool Combo(string label, ref int current_item, string items_separated_by_zeros)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = ImGui.Combo(label, ref current_item, items_separated_by_zeros);
        ImGui.PopStyleColor();
        return r;
    }

    public static bool Combo(string label, ref int currentItem, string itemsSeparatedByZeros, float popupWidth)
    {
        ImGui.SetNextWindowSizeConstraints(
            new Vector2(
                popupWidth,
                0f
            ),
            new Vector2(
                popupWidth,
                float.MaxValue
            )
        );
        return Combo(label, ref currentItem, itemsSeparatedByZeros);
    }

    public static bool Combo(string label, ref int current_item, string[] items, int items_count)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ButtonTextColor);
        var r = ImGui.Combo(label, ref current_item, items, items_count);
        ImGui.PopStyleColor();
        return r;
    }
}
