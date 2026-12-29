using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void SettingsSection(string title, Action draw) => SettingsSection(title, null, draw);

    private void SettingsSection(string title, TutorialStep? step, Action draw)
    {
        if ((step == Tour.Stand && Seeking(Place.Stand)) ||
            ((step == Tour.WinRate || step == Tour.Charlie) && (Seeking(Place.Charlie) || Seeking(Place.Cards))))
            ImGui.SetNextItemOpen(true);
        if (!_tutorial.Header(title, step)) return;
        ImGui.PushID(title);
        ImGui.Indent(12f);
        draw();
        ImGui.Unindent(12f);
        ImGui.PopID();
    }

    private void Header(string text, TutorialStep? step = null)
    {
        ImGui.Spacing();
        ImGui.TextColored(new Vector4(0.4f, 0.8f, 1f, 1f), text);
        _tutorial.Mark(step);
        ImGui.Separator();
    }

    private void Indent(Action draw)
    {
        ImGui.Indent(20f);
        draw();
        ImGui.Unindent(20f);
    }

}
