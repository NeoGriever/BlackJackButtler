using System;
using System.Collections.Generic;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;

namespace BlackJackButtler.Windows;

internal sealed class TutorialOverlay
{
    private static readonly Vector4 Accent = new(1f, 0.76f, 0.28f, 1f);
    private readonly TutorialSession session;
    private readonly Dictionary<TutorialStep, Target> targets = [];
    private TutorialSection? section;
    internal IReadOnlyList<TutorialStep>? Layout { private get; set; }
    private TutorialStep? lastStep;
    private TutorialStep? scrollTo;
    private Vector2? position;
    private (float Width, float Line, float Scale) measured;
    private float cardHeight;
    private bool chooseTour;
    private bool collecting;

    private readonly record struct Target(Vector2 Min, Vector2 Max, Vector2 ClipMin, Vector2 ClipMax)
    {
        internal bool OutsideY => Max.Y <= ClipMin.Y || Min.Y >= ClipMax.Y;
        internal bool OutsideX => Max.X <= ClipMin.X || Min.X >= ClipMax.X;
    }

    internal TitleBarButton HelpButton { get; }

    internal TutorialOverlay(TutorialPreferences preferences, Action save)
    {
        session = new TutorialSession(preferences, save);
        HelpButton = new TitleBarButton
        {
            Icon = FontAwesomeIcon.Question,
            IconColor = new Vector4(1f, 0.5f, 0f, 1f),
            Priority = 60,
            Click = _ => chooseTour = true,
            ShowTooltip = () =>
            {
                ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                ImGui.SetTooltip(session.German ? "Tour auswählen" : "Choose a tour");
            }
        };
    }

    internal void BeginFrame()
    {
        collecting = session.NeedsTargets;
        section = null;
        Layout = null;
        targets.Clear();
    }

    internal bool Guides(TutorialStep step) => collecting && session.Guides(step.Section);
    internal bool German => session.German;
    internal bool FullTour => session.FullTour;
    internal bool Active => session.NeedsTargets;
    internal TutorialSection? RequestedTab => session.RequestedTab;
    internal TutorialStep? Current => session.Current;
    internal void Stop() => session.Stop();
    internal bool RestartRequested => session.RestartRequested;
    internal void ResumeAt(TutorialStep step) => session.ResumeAt(step);

    internal ImGuiTabItemFlags TabFlags(TutorialStep first, ImGuiTabItemFlags flags = ImGuiTabItemFlags.None)
        => session.RequestedTab == first.Section ? flags | ImGuiTabItemFlags.SetSelected : flags;

    internal ImGuiTabItemFlags TabFlags(TutorialStep first, TutorialStep second)
        => TabFlags(first, TabFlags(second));

    // A separate header ID keeps the user's expanded state intact when the tour ends.
    internal bool Header(string label, TutorialStep? step, ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.None)
    {
        if (step == null || !Guides(step)) return ImGui.CollapsingHeader(label, flags);
        ImGui.PushID("tutorial_header");
        ImGui.SetNextItemOpen(true, ImGuiCond.Always);
        bool open = ImGui.CollapsingHeader(label, flags);
        Mark(step);
        ImGui.PopID();
        return open;
    }

    internal void Mark(TutorialStep? step)
    {
        if (collecting && step != null)
            Mark(step, ImGui.GetItemRectMin(), ImGui.GetItemRectMax());
    }

    internal void Mark(TutorialStep step, Vector2 min, Vector2 max)
    {
        if (!collecting) return;
        // The innermost open tab supplies the section, even with shared controls above it.
        section = step.Section;
        var list = ImGui.GetWindowDrawList();
        var target = new Target(min, max, ImGui.GetClipRectMin(list), ImGui.GetClipRectMax(list));
        targets[step] = target;
        // Scroll once, while the item's own child window is active. Manual scrolling stays available.
        if (step == scrollTo && target.OutsideY)
            ImGui.SetScrollHereY(0.5f);
    }

    internal void MarkExternal(TutorialStep step, Vector2 min, Vector2 max)
    {
        if (!collecting) return;
        var viewport = ImGui.GetWindowViewport();
        targets[step] = new Target(min, max, viewport.Pos, viewport.Pos + viewport.Size);
    }

    internal void Draw()
    {
        collecting = false;
        scrollTo = null;
        if (DrawTourChoice()) return;
        if (section == null && !session.ShowHint) return;
        if (ImGui.IsPopupOpen("", ImGuiPopupFlags.AnyPopup)) return;
        // The debug walkthrough spans two pages and includes controls revealed by the demo.
        if (section != null) session.SelectSection(section, IsPresent, Layout);

        if (session.ShowHint)
        {
            lastStep = null;
            DrawCard(null, default);
        }
        else if (session.Current is { } step)
        {
            if (!targets.TryGetValue(step, out var target))
            {
                // A clipped table can omit its cells. Keep Skip and navigation accessible.
                if (section != Tour.Debug || !targets.TryGetValue(Tour.TestPlayers, out target)) return;
            }
            if (lastStep != step)
            {
                if (step != Tour.Status && target.OutsideY) scrollTo = step;
                lastStep = step;
            }
            DrawCard(step, target);
        }
    }

    // Guided examples reveal controls as their steps are selected. Keep those steps navigable
    // even while another schedule or action is on screen.
    private bool IsPresent(TutorialStep step) =>
        section == Tour.Debug || section == Tour.Timers || targets.ContainsKey(step);

    private bool DrawTourChoice()
    {
        const string id = "##bjb_tour_choice";
        if (chooseTour)
        {
            chooseTour = false;
            ImGui.OpenPopup(id);
        }
        if (!ImGui.IsPopupOpen(id)) return false;

        var scale = ImGuiHelpers.GlobalScale;
        var center = ImGui.GetWindowPos() + ImGui.GetWindowSize() * .5f;
        ImGui.SetNextWindowPos(center, ImGuiCond.Always, new Vector2(.5f));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(18f * scale));
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(10f * scale));
        if (ImGui.BeginPopupModal(id, ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoTitleBar
            | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings))
        {
            var de = session.German;
            var size = new Vector2(320f, 48f) * scale;
            ImGui.AlignTextToFramePadding();
            ImGui.TextColored(Accent, de ? "Tour auswählen" : "Choose a tour");
            string language = de ? "English" : "Deutsch";
            ImGui.SameLine(ImGui.GetStyle().WindowPadding.X + size.X - ButtonWidth(language));
            if (ImGui.Button(language)) session.ToggleLanguage();
            bool full = ImGui.Button(de ? "Volle Tour" : "Full tour", size);
            bool local = ImGui.Button(de ? "Nur dieser Bereich" : "This section only", size);
            if (full || local)
            {
                lastStep = null;
                session.Restart(full);
                ImGui.CloseCurrentPopup();
            }
            if (ImGui.Button(de ? "Abbrechen" : "Cancel", new Vector2(size.X, 0)) || ImGui.IsKeyPressed(ImGuiKey.Escape))
                ImGui.CloseCurrentPopup();
            ImGui.EndPopup();
        }
        ImGui.PopStyleVar(2);
        return true;
    }

    private static Vector2 InitialPosition(Vector2 min, Vector2 max, Vector2 size, float gap)
    {
        var plugin = ImGui.GetWindowPos();
        var end = plugin + ImGui.GetWindowSize();
        if (end.X + gap + size.X <= max.X) return new(end.X + gap, plugin.Y);
        if (plugin.X - gap - size.X >= min.X) return new(plugin.X - gap - size.X, plugin.Y);
        if (end.Y + gap + size.Y <= max.Y) return new(end.X - size.X, end.Y + gap);
        if (plugin.Y - gap - size.Y >= min.Y) return new(end.X - size.X, plugin.Y - gap - size.Y);
        return max - size;
    }

    private float CardHeight(float width, float scale)
    {
        var line = ImGui.GetTextLineHeight();
        if (measured == (width, line, scale)) return cardHeight;
        measured = (width, line, scale);
        // Reserve the largest translation plus room for a scroll hint. Neither changing
        // language nor advancing to a longer step should move the navigation buttons.
        var wrap = Math.Max(1f, width - 28f * scale);
        float Height(string text) => ImGui.CalcTextSize(text, false, wrap).Y;
        float body = 0;
        foreach (var section in Tour.FullTour)
            foreach (var step in section.Steps)
                body = Math.Max(body, Math.Max(Height(step.Text(false)), Height(step.Text(true))));
        var notice = Height("Verbreitere das Fenster, um das Element zu sehen.");
        cardHeight = Math.Max(290f * scale, body + notice + line * 3 + 100f * scale);
        return cardHeight;
    }

    private void DrawCard(TutorialStep? step, Target target)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var viewport = ImGui.GetWindowViewport();
        var margin = new Vector2(12f * scale);
        var min = viewport.WorkPos + margin;
        var max = viewport.WorkPos + viewport.WorkSize - margin;
        var bounds = Vector2.Max(max - min, Vector2.One);
        var width = Math.Min(490f * scale, bounds.X);
        var size = new Vector2(width, Math.Min(CardHeight(width, scale), bounds.Y));
        // Only a drag or a change to the usable screen area can move the tour.
        position ??= InitialPosition(min, max, size, margin.X);
        position = Vector2.Clamp(position.Value, min, min + bounds - size);

        var parentFocused = ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows);
        ImGui.SetNextWindowViewport(viewport.ID);
        ImGui.SetNextWindowPos(position.Value, ImGuiCond.Always);
        ImGui.SetNextWindowSize(step == null ? new Vector2(size.X, 0) : size, ImGuiCond.Always);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, margin);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 8f * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 4f * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new Vector2(8, 4) * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(8, 8) * scale);
        ImGui.PushStyleColor(ImGuiCol.WindowBg, new Vector4(.075f, .09f, .125f, 1));
        ImGui.PushStyleColor(ImGuiCol.Text, Vector4.One);
        ImGui.PushStyleColor(ImGuiCol.Border, Accent);
        ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(.18f, .23f, .31f, 1));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(.26f, .36f, .48f, 1));
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(.13f, .18f, .25f, 1));

        const ImGuiWindowFlags flags = ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoTitleBar
            | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoDocking | ImGuiWindowFlags.NoSavedSettings
            | ImGuiWindowFlags.NoFocusOnAppearing;
        if (ImGui.Begin("##BlackJackButtlerTutorial", flags))
        {
            // Keep the card above the active table without taking keyboard focus from an input.
            if (parentFocused) ImGuiP.BringWindowToDisplayFront(ImGuiP.GetCurrentWindow());
            if (step == null)
                DrawHint();
            else
            {
                DrawPointer(target, scale);
                DrawStep(step, target, scale);
            }
        }
        ImGui.End();
        ImGui.PopStyleColor(6);
        ImGui.PopStyleVar(5);
    }

    private void DrawHint()
    {
        session.MarkHintShown();
        ImGui.TextColored(Accent, session.German ? "Hilfe erneut öffnen" : "Open help again");
        ImGui.TextWrapped(session.German
            ? "Über das gelbe Fragezeichen oben rechts kannst du die volle Tour oder die Hilfe für den aktuellen Bereich starten."
            : "Use the yellow question mark at the top right to start the full tour or get help for the current section.");
        if (ImGui.Button(session.German ? "Verstanden" : "Got it")) session.DismissHint();
    }

    private void DrawStep(TutorialStep step, Target target, float scale)
    {
        bool de = session.German;
        string language = de ? "English" : "Deutsch";
        float right = ImGui.GetCursorPosX() + ImGui.GetContentRegionAvail().X;
        var title = ImGui.GetCursorScreenPos();
        var languageX = right - ButtonWidth(language);
        var titleWidth = Math.Max(1f, languageX - ImGui.GetCursorPosX() - ImGui.GetStyle().ItemSpacing.X);
        ImGui.InvisibleButton("##move_tour", new Vector2(titleWidth, ImGui.GetFrameHeight()));
        if (ImGui.IsItemHovered() || ImGui.IsItemActive()) ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeAll);
        if (ImGui.IsItemActive()) position += ImGui.GetIO().MouseDelta;
        ImGui.GetWindowDrawList().PushClipRect(title, ImGui.GetItemRectMax(), true);
        ImGui.GetWindowDrawList().AddText(title + new Vector2(0, ImGui.GetStyle().FramePadding.Y), ImGui.GetColorU32(Accent), step.Section.Name);
        ImGui.GetWindowDrawList().PopClipRect();
        ImGui.SameLine(languageX);
        if (ImGui.Button(language)) session.ToggleLanguage();

        var start = ImGui.GetCursorScreenPos();
        var bar = new Vector2(ImGui.GetContentRegionAvail().X, 3f * scale);
        var draw = ImGui.GetWindowDrawList();
        draw.AddRectFilled(start, start + bar, ImGui.GetColorU32(ImGuiCol.Button));
        draw.AddRectFilled(start, start + new Vector2(bar.X * (session.Index + 1) / session.Count, bar.Y), ImGui.GetColorU32(Accent));
        ImGui.Dummy(bar);
        ImGui.TextWrapped(step.Text(de));
        if (target.OutsideX)
            ImGui.TextWrapped(de ? "Verbreitere das Fenster, um das Element zu sehen." : "Widen the window to see this control.");
        else if (target.OutsideY)
            ImGui.TextWrapped(target.Max.Y <= target.ClipMin.Y
                ? de ? "Scrolle nach oben." : "Scroll up to see this control."
                : de ? "Scrolle nach unten." : "Scroll down to see this control.");

        string previous = de ? "Zurück" : "Previous";
        string next = !session.HasNext ? de ? "Fertig" : "Finish" : de ? "Weiter" : "Next";
        string skip = de ? "Überspringen" : "Skip";
        var footer = ImGui.GetWindowHeight() - ImGui.GetStyle().WindowPadding.Y
            - ImGui.GetFrameHeightWithSpacing() - ImGui.GetFrameHeight();
        if (footer > ImGui.GetCursorPosY()) ImGui.SetCursorPosY(footer);
        ImGui.AlignTextToFramePadding();
        var progress = de ? $"{session.Index + 1} von {session.Count}" : $"{session.Index + 1} of {session.Count}";
        if (session.FullTour)
        {
            var area = session.SectionIndex + 1;
            var count = Tour.FullTour.Length;
            progress = de ? $"Bereich {area} von {count}    Schritt {progress}" : $"Section {area} of {count}    Step {progress}";
        }
        ImGui.TextUnformatted(progress);
        ImGui.SameLine(right - ButtonWidth(skip));
        if (ImGui.Button(skip)) session.Stop();
        var half = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2;
        ImGui.BeginDisabled(!session.HasPrevious);
        if (ImGui.Button(previous, new Vector2(half, 0))) session.Previous();
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Button, Accent);
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(1f, .86f, .5f, 1));
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(.9f, .62f, .18f, 1));
        ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(.08f, .09f, .12f, 1));
        if (ImGui.Button(next, new Vector2(half, 0))) session.Next();
        ImGui.PopStyleColor(4);
    }

    private static float ButtonWidth(string label) => ImGui.CalcTextSize(label).X + ImGui.GetStyle().FramePadding.X * 2;

    private static void DrawPointer(Target target, float scale)
    {
        if (target.OutsideX || target.OutsideY) return;
        var min = Vector2.Max(target.Min, target.ClipMin);
        var max = Vector2.Min(target.Max, target.ClipMax);
        var pad = new Vector2(3f * scale);
        var draw = ImGui.GetWindowDrawList();
        var color = ImGui.GetColorU32(Accent);
        var shadow = ImGui.GetColorU32(new Vector4(.04f, .04f, .04f, .95f));
        draw.PushClipRectFullScreen();
        draw.AddRect(min - pad, max + pad, shadow, 7f * scale, ImDrawFlags.None, 5f * scale);
        draw.AddRect(min - pad, max + pad, color, 7f * scale, ImDrawFlags.None, 2f * scale);

        var direction = min.Y - target.ClipMin.Y > 32f * scale ? -1f : 1f;
        var tip = new Vector2((min.X + max.X) / 2, direction < 0 ? min.Y : max.Y);
        var axis = new Vector2(0, direction * scale);
        var side = new Vector2(8f * scale, 0);
        draw.AddLine(tip + axis * 14, tip + axis * 31, shadow, 7f * scale);
        draw.AddLine(tip + axis * 14, tip + axis * 30, color, 4f * scale);
        draw.AddTriangleFilled(tip + axis * 5, tip + axis * 19 - side, tip + axis * 19 + side, color);
        draw.PopClipRect();
    }
}
