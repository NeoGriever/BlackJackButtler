using System;
using System.Numerics;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using BlackJackButtler.Chat;
using Newtonsoft.Json.Linq;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private bool _dismissBackup;
    public override void Draw()
    {
        if (BlacklistManager.IsBlocked)
        {
            ImGui.TextColored(new Vector4(0.6f, 0.0f, 0.0f, 1f), "This plugin has been disabled.");
            return;
        }

        _lastWindowPos = ImGui.GetWindowPos();
        _lastWindowSize = ImGui.GetWindowSize();
        DrawThemeBackground();
        ApplyWindowFontScale();


        if (_showRestoreSessionButton)
        {
            float availWidth = ImGui.GetContentRegionAvail().X;
            float xBtnWidth = 40f;
            float spacing = ImGui.GetStyle().ItemSpacing.X;
            float restoreBtnWidth = Math.Max(availWidth - xBtnWidth - spacing, 1f);

            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(1.0f, 0.5f, 0.0f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(1.0f, 0.6f, 0.1f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.Text, BJBGui.OrangeHighlightTextColor);
            if (ImGui.Button("⚠ RESTORE PREVIOUS SESSION ⚠", new Vector2(restoreBtnWidth, 40)))
                RestoreSessionFromFile();
            ImGui.PopStyleColor(3);

            ImGui.SameLine();

            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.4f, 0.4f, 0.4f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.5f, 0.5f, 0.5f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.3f, 0.3f, 0.3f, 1.0f));
            if (ImGui.Button("X##dismiss_restore", new Vector2(xBtnWidth, 40)))
                _dismissBackup = true;
            ImGui.PopStyleColor(3);

            if (Dialog.Begin("Dismiss backup", ref _dismissBackup))
            {
                ImGui.TextUnformatted("Dismiss session backup? (irreversible)");
                if (ImGui.Button("Yes##dismiss_yes"))
                {
                    _showRestoreSessionButton = false;
                    SessionManager.DismissSession();
                    _dismissBackup = false;
                }
                ImGui.SameLine();
                if (ImGui.Button("No##dismiss_no"))
                    _dismissBackup = false;
                ImGui.End();
            }

            ImGui.Separator();
        }

        var childHeight = Math.Max(ImGui.GetContentRegionAvail().Y - GetStatusBarHeight(), 1f);
        var burgerMode = _config.MenuStyle == MenuStyleMode.BurgerMenu;
        var topTabsMode = _config.MenuStyle == MenuStyleMode.TopTabs;
        var sidebarMode = _config.MenuStyle == MenuStyleMode.Sidebar;
        var sidebarWidth = (_isSidebarVisible && sidebarMode) ? 200f : 0f;

        var level = _config.CurrentLevel;
        if (level == UserLevel.Custom) EnsureCustomVisiblePages();

        if (_isSidebarVisible && sidebarMode)
        {
            ImGui.BeginChild("bjb.sidebar", new Vector2(sidebarWidth, childHeight), true);
            if (ImGui.SmallButton("<##hide_sidebar")) _isSidebarVisible = false;
            ImGui.SameLine();
            ImGui.TextUnformatted("BlackJack Buttler");
            if (level == UserLevel.Custom)
            {
                ImGui.SameLine();
                var wasCustomEditMode = _customEditMode;
                if (wasCustomEditMode) ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.2f, 0.6f, 0.2f, 0.9f));
                if (ImGui.SmallButton("\u270F##custom_edit")) _customEditMode = !_customEditMode;
                if (wasCustomEditMode) ImGui.PopStyleColor();
            }
            else
            {
                _customEditMode = false;
            }

            ImGui.Separator();
            DrawVerticalNavigation(level, burger: false);

            ImGui.EndChild();
            ImGui.SameLine();
        }

        BJBGui.GilVisual = _config.GilVisual;
        BeginThemedContentChild(childHeight);

        if (burgerMode)
        {
            ImGui.PushFont(UiBuilder.IconFont);
            if (BJBGui.SmallButton(FontAwesomeIcon.Bars.ToIconString() + "##bjb_burger"))
                ImGui.OpenPopup("bjb_burger_menu");
            ImGui.PopFont();
            ImGui.SameLine();
            ImGui.TextDisabled($"Page: {_page}");
            if (level == UserLevel.Custom)
            {
                ImGui.SameLine();
                var wasCustomEditMode = _customEditMode;
                if (wasCustomEditMode) ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.2f, 0.6f, 0.2f, 0.9f));
                if (ImGui.SmallButton("✏##custom_edit_burger")) _customEditMode = !_customEditMode;
                if (wasCustomEditMode) ImGui.PopStyleColor();
            }
            else
            {
                _customEditMode = false;
            }
            ImGui.Separator();
            DrawBurgerMenuPopup(level);
        }
        else if (topTabsMode)
        {
            DrawTopTabs(level);
        }
        else if (!_isSidebarVisible)
        {
            if (BJBGui.SmallButton(">##show_sidebar")) _isSidebarVisible = true;
            ImGui.SameLine();
            ImGui.TextDisabled($"Page: {_page}");
            ImGui.Separator();
        }

        if(level >= UserLevel.Dev && !_config.dismissDevWarning) {
            ImGui.TextColored(new Vector4(1.0f, 0.0f, 0.0f, 1.0f), "!!! Warning !!!");
            ImGui.TextColored(new Vector4(1.0f, 0.4f, 0.0f, 1.0f), "You are in dev mode!");
            ImGui.TextColored(new Vector4(0.9f, 0.6f, 0.0f, 1.0f), "");
            ImGui.TextColored(new Vector4(0.9f, 0.6f, 0.0f, 1.0f), "Make sure you know what you're doing. Dev mode lets you change everything.");
            ImGui.TextColored(new Vector4(0.9f, 0.6f, 0.0f, 1.0f), "And it's easy to change the wrong thing.");
            ImGui.TextColored(new Vector4(0.9f, 0.6f, 0.0f, 1.0f), "");
            if (BJBGui.Button("I know, what i'm doing")) {
                _config.dismissDevWarning = true;
                _save();
            }
            ImGui.TextColored(new Vector4(0.9f, 0.6f, 0.0f, 1.0f), "");
            ImGui.Spacing();
        }

        if (topTabsMode)
        {
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(3f, 3f));
            ImGui.BeginChild("bjb.page", new Vector2(0f, 0f), false);
        }

        _tutorial.BeginFrame();
        switch (_page)
        {
            case Page.Main:         DrawMainPage(); break;
            case Page.Regexes:      DrawRegexPage(); break;
            case Page.Messages:     DrawMessagesPage(); break;
            case Page.Commands:     DrawCommandsPage(); break;
            case Page.Timers:       DrawTimersPage(); break;
            case Page.OwnButtons:   _page = Page.Commands; DrawCommandsPage(); break;
            case Page.Settings:     DrawThemedSettingsPage(); break;
            case Page.Vars:         DrawVarsPage(); break;
            case Page.RoundLog:     DrawRoundLogPage(); break;
            case Page.Debug:        DrawDebugPage(); break;
            case Page.Thanks:
                if (_config.HideThanksPage && !ShowTourPage(Page.Thanks)) { _page = Page.Main; DrawMainPage(); }
                else DrawThanksPage();
                break;
            case Page.Stats:        DrawStatsPage(); break;
            case Page.Presets:      DrawPresetsPage(); break;
            case Page.DrawLogic:    DrawDrawLogicPage(); break;
        }

        if (topTabsMode)
        {
            ImGui.EndChild();
            ImGui.PopStyleVar();
        }
        ImGui.EndChild();
        DrawFirstDay();
        DrawClubAssistant();

        DrawStatusBar();
        DrawDetachedStartPopup();
        bool wasGuided = _tutorial.Active;
        _tutorial.Draw();
        if (_tutorial.RequestedTab is { } tab && tab.Page != _page)
        {
            _page = tab.Page;
            _topTabsForceReselect = true;
        }
        else if (wasGuided && !_tutorial.Active) LeaveHiddenTourPage();
        UpdateDebugTutorial();
        if (_tutorial.Current?.Section != Tour.Preview.Section) _tutorialPresets = null;

        _fileDialogManager.Draw();
        PayoutManagement.DrawHelperWindow();
        DrawSplitMoneyPopup();
        DrawDDMoneyPopup();
        DrawHandEditPopup();
        DrawVarRefPanel();
        DrawDrawLogicDocPanel();
        ExecuteDrawLogic();
    }
}
