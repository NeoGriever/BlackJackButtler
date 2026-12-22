using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using BlackJackButtler.Regex;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawSettingsTabs(int level)
    {
        if (!ImGui.BeginTabBar("##settings_v3_tabs"))
            return;

        DrawSettingsTab(0, "Main", Tour.Level, () => DrawGeneralSettings(level));
        DrawSettingsTab(3, "Bet", Tour.Limits, DrawBettingSettings);
        DrawSettingsTab(10, "PF", Tour.Recruitment, DrawPartyFinderSettings);
        DrawTabGap("##gap_rules");
        DrawSettingsTab(2, "Rules", Tour.DealOrder, DrawRulesSettings);
        DrawSettingsTab(1, "Auto", Tour.Reactions, DrawAutomationSettings);
        DrawTabGap("##gap_nearby");
        if (_config.NearbyFeatureEnabled) DrawSettingsTab(5, "Nearby", Tour.ShowNearby, DrawNearbySettingsContent);
        DrawSettingsTab(4, "Time", Tour.Zone, DrawTimeDelaySettings);
        DrawSettingsTab(7, "Theme", Tour.NewTheme, DrawThemeSettings);
        DrawSettingsTab(8, "System", Tour.Ring, () => DrawSystemSettings(level));
        DrawTabGap("##gap_visual");
        DrawSettingsTab(6, "Visual", Tour.Lock, DrawVisualSettings);
#if DEBUG
        DrawSettingsTab(9, "DEBUG", Tour.Executor, DrawSettingsDebugTab);
#endif

        ImGui.EndTabBar();
    }

    private void DrawSettingsTab(int index, string label, TutorialStep first, Action draw)
    {
        if (!ImGui.BeginTabItem(label, _tutorial.TabFlags(first)))
            return;

        _settingsTabIndex = index;
        ImGui.Spacing();
        draw();
        ImGui.EndTabItem();
    }

    private void DrawGeneralSettings(int level)
    {
        ImGui.TextUnformatted("User Level");
        _tutorial.Mark(Tour.Level);
        DrawEnumButtons(
            "user_level_v3",
            ref level,
            new[] { "Beginner", "Advanced", "Profi", "Custom" },
            idx =>
            {
                _config.CurrentLevel = (UserLevel)idx;
                _save();
            },
            separateBeforeIndex: 3
        );

        ImGui.Spacing();
        ImGui.TextUnformatted("Menu Style");
        _tutorial.Mark(Tour.Menu);
        var menuStyle = (int)_config.MenuStyle;
        DrawEnumButtons(
            "menu_style_v3",
            ref menuStyle,
            new[] { "Side", "Burger", "Tabs" },
            idx =>
            {
                _config.MenuStyle = (MenuStyleMode)idx;
                _save();
            }
        );

        ImGui.Spacing();
        ImGui.TextUnformatted("Gil Display");
        _tutorial.Mark(Tour.Gil);
        var gilVisual = (int)_config.GilVisual;
        ImGui.PushFont(UiBuilder.MonoFont);
        DrawEnumButtons(
            "gil_display_v3",
            ref gilVisual,
            new[] { "12345678", "12,345,678", ", 12,345,678" },
            idx =>
            {
                _config.GilVisual = (GilVisualMode)idx;
                _save();
            },
            joined: false
        );
        ImGui.PopFont();
    }
}
