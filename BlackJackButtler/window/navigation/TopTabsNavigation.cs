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
    private const float TabGroupGap = 5f;
    private readonly record struct NavigationItem(Page Page, string Label, bool StartsGroup);
    private static readonly (Page Page, string Label)[][] NavigationGroups =
    [
        [(Page.Main, "Main")],
        [(Page.Settings, "Settings"), (Page.Presets, "Presets"), (Page.Timers, "Timers")],
        [(Page.Messages, "Messages"), (Page.Commands, "Commands"), (Page.Regexes, "Regex")],
        [(Page.Stats, "Stats"), (Page.DrawLogic, "Draw Logic"), (Page.Debug, "Debug"), (Page.Thanks, "Thanks to")]
    ];

    private List<NavigationItem> BuildNavigation(UserLevel level)
    {
        var items = new List<NavigationItem>(11);
        foreach (var group in NavigationGroups)
        {
            var first = items.Count > 0;
            foreach (var (page, label) in group)
            {
                if (!ShowTourPage(page) && !IsPageVisible(page, level)) continue;
                items.Add(new(page, label, first));
                first = false;
            }
        }
        return items;
    }

    private bool IsPageVisible(Page page, UserLevel level) =>
        page == Page.Main || (page != Page.Thanks || !_config.HideThanksPage) && ShouldShowPage(page, level);

    // A user can switch to local help on a page revealed by the full tour.
    private bool ShowTourPage(Page page) => (_revealedPage == page && page == _page) || _tutorial.FullTour || (_tutorial.Active && page == _page);

    private void LeaveHiddenTourPage()
    {
        if (IsPageVisible(_page, _config.CurrentLevel)) return;
        _page = Page.Main;
        _topTabsForceReselect = true;
    }

    private void DrawVerticalNavigation(UserLevel level, bool burger)
    {
        foreach (var (page, label, startsGroup) in BuildNavigation(level))
        {
            if (startsGroup) ImGui.Separator();
            if (burger) NavButtonBurger(page, label);
            else NavButton(page, label);
        }
    }

    private static void DrawTabGap(string id)
    {
        // Tab bars lay out only tab items, so a normal Dummy would go into the page.
        ImGui.PushStyleVar(ImGuiStyleVar.Alpha, 0f);
        ImGui.BeginDisabled();
        ImGui.SetNextItemWidth(TabGroupGap);
        ImGui.TabItemButton(id, ImGuiTabItemFlags.NoTooltip);
        ImGui.EndDisabled();
        ImGui.PopStyleVar();
    }

    private void DrawTopTabs(UserLevel level)
    {
        if (level == UserLevel.Custom)
        {
            var wasCustomEditMode = _customEditMode;
            if (wasCustomEditMode) ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.2f, 0.6f, 0.2f, 0.9f));
            if (ImGui.SmallButton("✏##custom_edit_tabs")) _customEditMode = !_customEditMode;
            if (wasCustomEditMode) ImGui.PopStyleColor();
        }
        else
        {
            _customEditMode = false;
        }

        var pages = BuildNavigation(level);

        if (level == UserLevel.Custom && _customEditMode)
        {
            DrawTopTabEditRow(pages);
            return;
        }

        var forceSelect = _page != _topTabsLastPage || _topTabsForceReselect;
        _topTabsForceReselect = false;

        const float tabFontScale = 1.15f;
        var enlargedPad = ImGui.GetStyle().FramePadding + new Vector2(8f, 4f);
        ImGui.SetWindowFontScale(tabFontScale);
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, enlargedPad);

        var tabSpacing = ImGui.GetStyle().ItemInnerSpacing.X;
        var tabsWidth = 0f;
        foreach (var (_, label, startsGroup) in pages)
        {
            if (startsGroup) tabsWidth += TabGroupGap + tabSpacing;
            tabsWidth += ImGui.CalcTextSize(label).X + enlargedPad.X * 2f + tabSpacing + 4f;
        }
        var avail = ImGui.GetContentRegionAvail().X;
        if (tabsWidth < avail)
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + (avail - tabsWidth));

        if (ImGui.BeginTabBar("bjb.toptabs", ImGuiTabBarFlags.FittingPolicyScroll))
        {
            foreach (var (page, label, startsGroup) in pages)
            {
                if (startsGroup) DrawTabGap($"##gap_{page}");
                var flags = forceSelect && page == _page ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None;
                bool highlightSource = _presetNavHoverPage == page;
                if (highlightSource) ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1f, 0.62f, 0.2f, 1f));
                var open = ImGui.BeginTabItem(label, flags);
                if (highlightSource) ImGui.PopStyleColor();
                if (open)
                {
                    // SetSelected takes effect on the next tab layout. A stale tab must
                    // not undo a requested page change and start that tab's tutorial.
                    if (!forceSelect && page != _page)
                    {
                        if (CanNavigateFromCurrentPage(page)) _page = page;
                        else _topTabsForceReselect = true;
                    }
                    ImGui.EndTabItem();
                }
            }
            ImGui.EndTabBar();
        }

        ImGui.PopStyleVar();
        ImGui.SetWindowFontScale(1f);

        _topTabsLastPage = _page;
    }

    private void DrawTopTabEditRow(List<NavigationItem> pages)
    {
        ImGui.SameLine();
        var style = ImGui.GetStyle();
        var rightEdge = ImGui.GetWindowPos().X + ImGui.GetWindowContentRegionMax().X;
        for (var i = 0; i < pages.Count; i++)
        {
            if (i > 0)
            {
                var gap = style.ItemSpacing.X + (pages[i].StartsGroup ? TabGroupGap : 0f);
                var predicted = ImGui.GetItemRectMax().X + gap + ImGui.GetFrameHeight() + style.ItemSpacing.X
                              + ImGui.CalcTextSize(pages[i].Label).X + style.FramePadding.X * 2f;
                if (predicted < rightEdge) ImGui.SameLine(0, gap);
            }
            NavButtonTab(pages[i].Page, pages[i].Label);
        }
        ImGui.Separator();
    }

    private void NavButtonTab(Page page, string label)
    {
        var selected = _page == page;
        if (selected)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.15f, 0.35f, 0.65f, 0.9f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.2f, 0.4f, 0.75f, 1f));
        }
        bool highlightSource = _presetNavHoverPage == page;
        if (highlightSource)
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1f, 0.62f, 0.2f, 1f));

        if (_customEditMode && _config.CurrentLevel == UserLevel.Custom && page != Page.Main)
        {
            var pageName = page.ToString();
            bool visible = _config.CustomVisiblePages.Contains(pageName);
            if (ImGui.Checkbox($"##tcv_{pageName}", ref visible))
            {
                if (visible) { if (!_config.CustomVisiblePages.Contains(pageName)) _config.CustomVisiblePages.Add(pageName); }
                else _config.CustomVisiblePages.Remove(pageName);
                _save();
            }
            ImGui.SameLine();
        }

        if (ImGui.Button(label) && CanNavigateFromCurrentPage(page)) _page = page;

        if (highlightSource) ImGui.PopStyleColor();
        if (selected) ImGui.PopStyleColor(2);
    }
}
