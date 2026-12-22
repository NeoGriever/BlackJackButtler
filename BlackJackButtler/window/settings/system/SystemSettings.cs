using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using BlackJackButtler.Chat;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawSystemSettings(int level)
    {
        var ringOpen = _tutorial.Header("Money Ring", Tour.Ring);
        if (ringOpen)
            DrawMoneyRingSettings();

        var otherOpen = _tutorial.Header("Other Settings", Tour.Other);
        if (!otherOpen) return;
        DrawNearbyFeatureToggle();
        DrawStartStatisticsToggle();
        _tutorial.Mark(Tour.AutoStats);
        DrawSettingsToggle("Disable Update Popup", "system_disable_update_popup", ref _config.DisableUpdatePopup);
        _tutorial.Mark(Tour.ChangeLog);
        if (BJBGui.Button("Open Changelog"))
            Plugin.Instance.OpenChangelog();
        DrawSettingsToggle("Hide Thanks page", "system_hide_thanks", ref _config.HideThanksPage);
        _tutorial.Mark(Tour.HideThanks);
        var allowZeroBet = GameEngine.AllowZeroBetForSession;
        ImGui.TextUnformatted("Allow 0 bet");
        _tutorial.Mark(Tour.ZeroBet);
        ImGui.SameLine(260f);
        if (BJBOnOffSwitch.Draw("system_allow_zero_bet", ref allowZeroBet))
            GameEngine.AllowZeroBetForSession = allowZeroBet;
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Session-only setting. Resets to disabled when the plugin reloads.");

        ImGui.Spacing();
        DrawSettingsToggle("Wait Range Expanded", "system_wait_range_expanded", ref _config.UnlockWaitTimer);
        _tutorial.Mark(Tour.WaitRange);

        ImGui.TextUnformatted("Hashed Stats");
        _tutorial.Mark(Tour.Integrity);
        ImGui.SameLine(260f);
        var hashedStats = _config.HashedStats;
        if (BJBOnOffSwitch.Draw("system_hashed_stats", ref hashedStats))
        {
            if (!hashedStats)
                _openHashedStatsConfirm = true;
            else
            {
                _config.HashedStats = true;
                _save();
            }
        }

        ImGui.Spacing();
        if (BJBGui.Button("Export Config File as JSON")) ExportConfig();
        _tutorial.Mark(Tour.Export);
        ImGui.SameLine();
        if (BJBGui.Button("Import Config File as JSON")) ImportConfig();
        _tutorial.Mark(Tour.Import);
    }

    private void DrawNearbyFeatureToggle()
    {
        const string label = "Nearby Player Feature Toggle";
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(label);
        ImGui.SameLine(Math.Max(260f, ImGui.CalcTextSize(label).X + ImGui.GetStyle().ItemSpacing.X));
        if (BJBOnOffSwitch.Draw("nearby_feature", ref _config.NearbyFeatureEnabled))
        {
            if (!_config.NearbyFeatureEnabled)
            {
                _config.NearbyPopout = _showNearbySettingsWindow = _showNearbyIgnoreWindow = false;
                if (_nearbyPopoutWindow != null) _nearbyPopoutWindow.IsOpen = false;
                NearbyPlayersManager.PauseSorting = false;
                NearbyPlayersManager.InvalidateCache();
                NearbyAlertManager.Reset();
                NearbyAlertManager.Dispose();
                NearbyAutoActManager.Reset();
                JoinQueueManager.Clear();
            }
            _save();
        }
        const string warning = "Nearby Players will be removed soon.";
        var size = ImGui.CalcTextSize(warning) + 2 * ImGui.GetStyle().FramePadding;
        if (ImGui.GetContentRegionAvail().X > 380f + size.X) ImGui.SameLine();
        var pos = ImGui.GetCursorScreenPos();
        var draw = ImGui.GetWindowDrawList();
        draw.AddRectFilled(pos, pos + size, ImGui.GetColorU32(new Vector4(.32f, .18f, .03f, 1f)), 4f);
        draw.AddText(pos + ImGui.GetStyle().FramePadding, ImGui.GetColorU32(new Vector4(1f, .82f, .48f, 1f)), warning);
        ImGui.Dummy(size);
    }

    private void DrawStartStatisticsToggle()
    {
        const string label = "Start statistics at table open";
        DrawSettingsToggle(label, "start_stats_at_open", ref _config.StartStatisticsAtTableOpen,
            Math.Max(260f, ImGui.GetCursorPosX() + ImGui.CalcTextSize(label).X + ImGui.GetStyle().ItemSpacing.X));
    }
}
