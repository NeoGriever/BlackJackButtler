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
    public static Vector4 ButtonTextColor { get; private set; } = Vector4.One;
    public static readonly Vector4 OrangeHighlightTextColor = new Vector4(0f, 0f, 0f, 1f);
    public static GilVisualMode GilVisual = GilVisualMode.FixedGroup;
    private static ThemeDefinition? buttonTheme;
    public static float ThemeWindowFontScale = 1f;
    public static Vector4 HighlightColor { get; private set; } = new(1, 1, 0, 1);
    public static Vector4 HighlightTextColor { get; private set; } = new(0, 0, 0, 1);

    public static void SetButtonTheme(ThemeDefinition? theme)
    {
        buttonTheme = theme;
        ButtonTextColor = FontColor("button", Vector4.One);
        HighlightTextColor = FontColor("highlightButton", new Vector4(0, 0, 0, 1));
        HighlightColor = ThemeDefinition.TryColor(theme?.Colors.GetValueOrDefault("HighlightButton"), out var bg)
            ? bg : new Vector4(1, 1, 0, 1);
    }

    private static Vector4 FontColor(string key, Vector4 fallback) =>
        ThemeDefinition.TryColor(buttonTheme?.Fonts.GetValueOrDefault(key)?.Color, out var color) ? color : fallback;

    private static bool DrawButton(string label, Vector2 size, bool small = false, Vector4? textColor = null,
        bool highlight = false, CommandGroup? group = null, bool wrap = false)
    {
        var activeId = ImGuiP.GetActiveID();
        var active = activeId != 0 && activeId == ImGui.GetID(label);
        var key = group != null ? "customButton" : active ? "buttonActive" : highlight ? "highlightButton" : "button";
        var font = buttonTheme?.Fonts.GetValueOrDefault(key);
        var padding = buttonTheme?.Padding.GetValueOrDefault(key);
        var mono = group?.UseCustomFont == true ? group.CustomUseMono : font?.Family == "Mono";
        var scale = group?.UseCustomFontScale == true ? group.CustomFontScale : font?.Size ?? ThemeWindowFontScale;
        var targetFont = mono ? UiBuilder.MonoFont : UiBuilder.DefaultFont;
        var currentFont = ImGui.GetFont();
        var pushFont = font != null && currentFont != targetFont && currentFont != UiBuilder.IconFont;
        if (pushFont) ImGui.PushFont(targetFont);
        if (scale != ThemeWindowFontScale) ImGui.SetWindowFontScale(Math.Clamp(scale, 0.5f, 3f));

        var text = key switch
        {
            "customButton" when group?.UseCustomTextColor == true => group.CustomTextColor,
            "highlightButton" => HighlightTextColor,
            "button" => textColor ?? ButtonTextColor,
            _ => FontColor(key, Vector4.One)
        };
        ImGui.PushStyleColor(ImGuiCol.Text, text);
        if (highlight) ImGui.PushStyleColor(ImGuiCol.Button, HighlightColor);
        if (group != null)
        {
            var bg = group.UseCustomButtonColor ? group.CustomButtonColor
                : ThemeDefinition.TryColor(buttonTheme?.Colors.GetValueOrDefault("CustomButton"), out var color)
                    ? color : ImGui.GetStyle().Colors[(int)ImGuiCol.Button];
            ImGui.PushStyleColor(ImGuiCol.Button, bg);
        }

        var pad = ImGui.GetStyle().FramePadding;
        var offset = Vector2.Zero;
        if (group?.UseCustomPadding == true)
            pad = new Vector2(group.CustomPaddingH, group.CustomPaddingV);
        else if (padding != null)
        {
            pad = new Vector2(padding.Left + padding.Right, padding.Top + padding.Bottom) * 0.5f;
            offset = new Vector2(padding.Left - padding.Right, padding.Top - padding.Bottom) * 0.5f;
        }
        if (small) pad.Y = offset.Y = 0;
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, pad);

        var clicked = RenderButton(label, size, small, wrap, pad, offset);
        ImGui.PopStyleVar();
        ImGui.PopStyleColor(highlight || group != null ? 2 : 1);
        if (scale != ThemeWindowFontScale) ImGui.SetWindowFontScale(ThemeWindowFontScale);
        if (pushFont) ImGui.PopFont();
        return clicked;
    }

    private static bool RenderButton(string label, Vector2 size, bool small, bool wrap, Vector2 pad, Vector2 offset)
    {
        var corners = buttonTheme?.Corners.GetValueOrDefault("button");
        var customCorners = corners?.Rounding is > 0f && !(corners.TopLeft && corners.TopRight && corners.BottomLeft && corners.BottomRight);
        var textSize = wrap || customCorners || offset != Vector2.Zero ? ImGui.CalcTextSize(label, true) : default;
        if (wrap)
        {
            ImGui.SameLine();
            if ((size.X > 0 ? size.X : textSize.X + pad.X * 2) > ImGui.GetContentRegionAvail().X) ImGui.NewLine();
        }

        if (!customCorners && offset == Vector2.Zero)
            return small ? ImGui.SmallButton(label) : ImGui.Button(label, size);

        var hidden = label.IndexOf("##", StringComparison.Ordinal);
        var visible = hidden < 0 ? label : label[..hidden];
        var actualSize = new Vector2(size.X == 0 ? Math.Max(1f, textSize.X + 2 * pad.X) : size.X,
            size.Y == 0 ? textSize.Y + 2 * pad.Y : size.Y);
        var clicked = ImGui.InvisibleButton(label, actualSize);
        var slot = ImGui.IsItemActive() ? ImGuiCol.ButtonActive : ImGui.IsItemHovered() ? ImGuiCol.ButtonHovered : ImGuiCol.Button;
        var start = ImGui.GetItemRectMin();
        var end = ImGui.GetItemRectMax();
        var draw = ImGui.GetWindowDrawList();
        var flags = customCorners ? corners!.Flags : ImDrawFlags.RoundCornersAll;
        draw.AddRectFilled(start, end, ImGui.GetColorU32(slot), corners?.Rounding ?? ImGui.GetStyle().FrameRounding,
            flags == 0 ? ImDrawFlags.RoundCornersNone : flags);
        draw.PushClipRect(start, end, true);
        draw.AddText(start + (end - start - textSize) * 0.5f + offset, ImGui.GetColorU32(ImGuiCol.Text), visible);
        draw.PopClipRect();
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
        ImGui.BeginGroup();
        ImGui.SetNextItemWidth(300f);
        ImGui.InputTextWithHint($"##bjb_filter_{id}", placeholder, ref filter, 128);
        ImGui.PopStyleColor();
        if (!string.IsNullOrEmpty(filter))
        {
            ImGui.SameLine();
            if (ImGui.SmallButton($"X##bjb_filter_clear_{id}")) filter = string.Empty;
        }
        ImGui.EndGroup();
    }

    public static bool Button(string label) => DrawButton(label, default);
    public static bool Button(string label, Vector2 size) => DrawButton(label, size);
    public static bool Button(string label, Vector2 size, Vector4 textColor) => DrawButton(label, size, textColor: textColor);
    public static bool Button(string label, Vector4 textColor) => DrawButton(label, default, textColor: textColor);
    public static bool ButtonHighlighted(string label, Vector2 size = default) => DrawButton(label, size, highlight: true);
    public static bool SmallButton(string label) => DrawButton(label, default, small: true);
    public static bool SmallButton(string label, Vector4 textColor) => DrawButton(label, default, small: true, textColor: textColor);
    public static bool SmallButtonHighlighted(string label) => DrawButton(label, default, small: true, highlight: true);
    public static bool CustomButton(string label, Vector2 size, CommandGroup group, bool wrap) =>
        DrawButton(label, size, group: group, wrap: wrap);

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

    internal static string FormatGil(long value, GilVisualMode mode) => mode switch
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
