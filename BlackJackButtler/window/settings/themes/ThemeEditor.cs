using System;
using System.Numerics;
using System.Collections.Generic;
using BlackJackButtler.Themes;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawThemeUiEditor(string name, ThemeDefinition theme, bool readOnly = false)
    {
        var defaults = _themes.Get("Base");
        void Fields(string title, Action draw) => SettingsSection(title, () =>
        {
            if (!BeginThemeFields(title)) return;
            ImGui.BeginDisabled(readOnly);
            draw();
            ImGui.EndDisabled();
            ImGui.EndTable();
        });

        void Color(string key, string label)
        {
            ThemeFieldRow(label);
            var text = key == "HeaderColor" ? theme.HeaderColor
                : theme.Colors.GetValueOrDefault(key) ?? defaults.Colors.GetValueOrDefault(key);
            if (readOnly && string.IsNullOrEmpty(text))
            {
                ImGui.TextDisabled("Inherited");
                return;
            }
            var fallback = key == "HeaderColor" ? ImGuiCol.Header
                : Enum.TryParse<ImGuiCol>(key, true, out var slot) ? slot : ImGuiCol.Text;
            var color = ThemeDefinition.TryColor(text, out var parsed) ? parsed : ImGui.GetStyle().Colors[(int)fallback];
            ImGui.SetNextItemWidth(-1);
            if (!ImGui.ColorEdit4("##" + key, ref color)) return;
            if (key == "HeaderColor") theme.HeaderColor = ToThemeColor(color);
            else theme.Colors[key] = ToThemeColor(color);
            SaveThemeUi(name, theme);
        }

        void Colors(string title, params string[] keys) => Fields(title, () =>
        {
            foreach (var key in keys) Color(key, key);
        });

        void Font(string key)
        {
            var font = theme.Fonts.GetValueOrDefault(key) ?? defaults.Fonts.GetValueOrDefault(key) ?? new ThemeFont();
            var family = font.Family == "Mono" ? 1 : 0;
            var size = font.Size;
            var color = ThemeDefinition.TryColor(font.Color, out var parsed) ? parsed
                : ThemeDefinition.TryColor(defaults.Fonts.GetValueOrDefault(key)?.Color, out parsed) ? parsed
                : ImGui.GetStyle().Colors[(int)ImGuiCol.Text];
            ThemeFieldRow("Font");
            ImGui.SetNextItemWidth(-1);
            var changed = ImGui.Combo("##family", ref family, "Default\0Mono\0");
            ThemeFieldRow("Font size");
            ImGui.SetNextItemWidth(-1);
            changed |= ImGui.DragFloat("##size", ref size, 0.01f, 0.5f, 3f, "%.2fx");
            ThemeFieldRow("Text color");
            if (readOnly && string.IsNullOrEmpty(font.Color)) ImGui.TextDisabled("Inherited");
            else
            {
                ImGui.SetNextItemWidth(-1);
                if (ImGui.ColorEdit4("##font_color", ref color))
                {
                    font = font with { Color = ToThemeColor(color) };
                    changed = true;
                }
            }
            if (!changed) return;
            theme.Fonts[key] = font with { Family = family == 1 ? "Mono" : "Default", Size = Math.Clamp(size, 0.5f, 3f) };
            SaveThemeUi(name, theme);
        }

        void ButtonFields(string title, string key) => Fields(title, () =>
        {
            Color(key, "Background");
            if (key == "button") Color("ButtonHovered", "Hovered");
            Font(key);
            var padding = theme.Padding.GetValueOrDefault(key) ?? defaults.Padding[key];
            float Side(string side, float value)
            {
                ThemeFieldRow("Padding " + side);
                ImGui.SetNextItemWidth(-1);
                ImGui.DragFloat("##" + side, ref value, 0.25f, 0f, 25f, "%.1f px");
                return Math.Clamp(value, 0f, 25f);
            }
            var updated = new ThemePadding
            {
                Top = Side("top", padding.Top),
                Right = Side("right", padding.Right),
                Bottom = Side("bottom", padding.Bottom),
                Left = Side("left", padding.Left)
            };
            if (updated == padding) return;
            theme.Padding[key] = updated;
            SaveThemeUi(name, theme);
        });

        void Corners(string title, string key, bool individual = true) => Fields(title, () =>
        {
            var corners = theme.Corners.GetValueOrDefault(key) ?? new ThemeCorners();
            ThemeFieldRow("Rounding");
            var changed = false;
            if (readOnly && corners.Rounding == null) ImGui.TextDisabled("Inherited");
            else
            {
                var rounding = corners.Rounding ?? 0f;
                ImGui.SetNextItemWidth(-1);
                if (ImGui.DragFloat("##rounding", ref rounding, 0.25f, 0f, 32f, "%.1f px"))
                {
                    corners.Rounding = Math.Clamp(rounding, 0f, 32f);
                    changed = true;
                }
            }
            if (individual)
            {
                bool Toggle(string label, bool value)
                {
                    ThemeFieldRow(label);
                    changed |= ImGui.Checkbox("##" + label, ref value);
                    return value;
                }
                corners.TopLeft = Toggle("Top left", corners.TopLeft);
                corners.TopRight = Toggle("Top right", corners.TopRight);
                corners.BottomLeft = Toggle("Bottom left", corners.BottomLeft);
                corners.BottomRight = Toggle("Bottom right", corners.BottomRight);
            }
            if (!changed) return;
            theme.Corners[key] = corners;
            SaveThemeUi(name, theme);
        });

        SettingsSection("Appearance", () =>
        {
            Fields("List header", () => Color("HeaderColor", "Collapsed bar"));
            Colors("General colors", "WindowBg", "ChildBg", "PopupBg", "Text", "TextDisabled", "Border");
            Fields("Background image", () =>
            {
                ThemeFieldRow("Path or URL");
                var source = theme.BackgroundImage;
                if (readOnly && string.IsNullOrEmpty(source)) ImGui.TextDisabled("None");
                else
                {
                    ImGui.SetNextItemWidth(-1);
                    if (!ImGui.InputText("##image_source", ref source, 2048)) return;
                    theme.BackgroundImage = source;
                    SaveThemeUi(name, theme);
                }
            });
        });
        SettingsSection("Fonts", () =>
        {
            Fields("Window", () => Font("window"));
            Fields("Settings", () => Font("settings"));
        });
        SettingsSection("Buttons", () =>
        {
            SettingsSection("General Buttons", () =>
            {
                ButtonFields("Default", "button");
                ButtonFields("Active", "buttonActive");
                ButtonFields("Highlight", "highlightButton");
            });
            ButtonFields("Custom Buttons", "customButton");
        });
        SettingsSection("Controls", () =>
        {
            Colors("Switches", "SwitchSelected", "SwitchSelectedHovered", "SwitchSelectedActive", "SwitchSelectedText");
            Colors("Player table", "DealerRow", "PlayerInactive", "PlayerCurrentTurn", "PlayerOnHold", "PlayerNormal", "PlayerImaginaryInactive", "PlayerImaginaryCurrentTurn", "PlayerImaginaryOnHold", "PlayerImaginaryNormal");
            Colors("Fields", "FrameBg", "FrameBgHovered", "FrameBgActive", "CheckMark", "SliderGrab", "SliderGrabActive");
            Colors("Tabs and lists", "Header", "HeaderHovered", "HeaderActive", "Tab", "TabHovered", "TabActive");
        });
        SettingsSection("Corners", () =>
        {
            Corners("Window", "window");
            Corners("Content", "child");
            Corners("Fields", "frame", false);
            Corners("Buttons", "button");
        });
    }

    private static bool BeginThemeFields(string id)
    {
        if (!ImGui.BeginTable("theme_fields_" + id, 2, ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.SizingStretchProp)) return false;
        ImGui.TableSetupColumn("Field", ImGuiTableColumnFlags.WidthFixed, 170f);
        ImGui.TableSetupColumn("Value", ImGuiTableColumnFlags.WidthStretch);
        return true;
    }

    private static void ThemeFieldRow(string label)
    {
        ImGui.TableNextRow();
        ImGui.TableSetColumnIndex(0);
        ImGui.TextUnformatted(label);
        ImGui.TableSetColumnIndex(1);
    }

    private static string ToThemeColor(Vector4 color) => $"#{(byte)(Math.Clamp(color.X, 0f, 1f) * 255f):X2}{(byte)(Math.Clamp(color.Y, 0f, 1f) * 255f):X2}{(byte)(Math.Clamp(color.Z, 0f, 1f) * 255f):X2}{(byte)(Math.Clamp(color.W, 0f, 1f) * 255f):X2}";

    private void SaveThemeUi(string name, ThemeDefinition theme) => RunThemeAction(() =>
    {
        _themes.Save(name, theme);
        _themeJsonDrafts.Remove(name);
    });

    private void DrawThemeJsonEditor(string name)
    {
        if (!_themeJsonDrafts.TryGetValue(name, out var draft)) draft = _themes.Export(name);
        ImGui.InputTextMultiline("##theme_json", ref draft, 131072, new Vector2(-1f, 330f));
        _themeJsonDrafts[name] = draft;
        if (BJBGui.Button("Apply JSON")) RunThemeAction(() =>
        {
            _themes.SaveJson(name, draft);
            _themeJsonDrafts[name] = _themes.Export(name);
        });
        ImGui.SameLine();
        if (BJBGui.Button("Reset JSON")) _themeJsonDrafts[name] = _themes.Export(name);
    }
}
