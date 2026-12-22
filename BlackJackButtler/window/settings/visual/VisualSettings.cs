using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawVisualSettings()
    {
        SettingsSection("Popout Bar", Tour.Lock, () =>
        {
            DrawSettingsToggle("Lock Position", "visual_button_bar_locked", ref _config.ButtonBarLocked);
            _tutorial.Mark(Tour.Lock);
            int layout = (int)_config.ButtonBarLayout;
            DrawEnumButtons(
                "bar_layout_v2",
                ref layout,
                new[] { "Horizontal", "Vertical" },
                idx =>
                {
                    _config.ButtonBarLayout = (ButtonBarLayout)idx;
                    _save();
                }
            );
            DrawSettingsToggle("Fixed width buttons", "visual_button_bar_fixed_width", ref _config.ButtonBarFixedWidth);
            _tutorial.Mark(Tour.Width);
            FloatInputSave("Fixed width##v2_bar_width", ref _config.ButtonBarFixedWidthValue, 50f, 600f, 200f);
            ColorRgbInputs("Background##v2_bar_bg", ref _config.ButtonBarBackgroundColor, new Vector4(0.1f, 0.1f, 0.1f, 1f));
        });

        SettingsSection("Ingame Drawer", Tour.DrawingScale, () =>
        {
            SliderSave("Scale", ref _config.DrawLogicScale, 0.05f, 3f, 0.05f, 1f, "x");
            SliderSave("Vertical hand spacing", ref _config.DrawLogicHandSpacing, 0f, 1f, 0.01f, Configuration.DefaultHandSpacing, " yalms");
            _tutorial.Mark(Tour.HandSpacing);

            SettingsSection("Offsets", Tour.Offsets, () =>
            {
                SliderSave("Offset X", ref _config.DrawLogicOffsetX, -1f, 1f, 0.01f, 0f, " yalms");
                SliderSave("Offset Y", ref _config.DrawLogicOffsetY, -1f, 1f, 0.01f, 0f, " yalms");
                SliderSave("Offset Z", ref _config.DrawLogicOffsetZ, -1f, 1f, 0.01f, 0f, " yalms");
                FloatInputSave("Offset Rotation", ref _config.DrawLogicOffsetR, 0f, 359.99f, 0f);
            });
        });

        SettingsSection("Suits", Tour.SuitColors, () =>
        {
            SuitColor("Spades", "♠", ref _config.DrawLogicColorSpades, new Vector4(0f, 0f, 0f, 1f));
            SuitColor("Clubs", "♣", ref _config.DrawLogicColorClubs, new Vector4(0f, 0f, 0f, 1f));
            SuitColor("Hearts", "♥", ref _config.DrawLogicColorHearts, new Vector4(1f, 0f, 0f, 1f));
            SuitColor("Diamonds", "♦", ref _config.DrawLogicColorDiamonds, new Vector4(1f, 0f, 0f, 1f));
        });
    }

    private void SuitColor(string name, string symbol, ref Vector4 color, Vector4 defaultColor)
    {
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(name);
        ImGui.SameLine(260f);
        if (ImGui.ColorEdit4($"##suit_{name}", ref color,
            ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.NoAlpha))
        {
            color.W = 1f;
            _save();
        }

        DrawSuitSample(symbol, color, new Vector4(0f, 0f, 0f, 1f));
        DrawSuitSample(symbol, color, Vector4.One);
        ImGui.SameLine();
        if (BJBGui.SmallButton($"Reset##suit_{name}"))
        {
            color = defaultColor;
            _save();
        }
    }

    private static void DrawSuitSample(string symbol, Vector4 color, Vector4 background)
    {
        const float scale = 1.45f;
        ImGui.SameLine();
        var pos = ImGui.GetCursorScreenPos();
        var size = new Vector2(ImGui.GetFontSize() * scale + 6f);
        var draw = ImGui.GetWindowDrawList();
        draw.AddRectFilled(pos, pos + size, ImGui.GetColorU32(background));
        draw.AddText(ImGui.GetFont(), ImGui.GetFontSize() * scale,
            pos + (size - ImGui.CalcTextSize(symbol) * scale) * 0.5f, ImGui.GetColorU32(color), symbol);
        ImGui.Dummy(size);
    }
}
