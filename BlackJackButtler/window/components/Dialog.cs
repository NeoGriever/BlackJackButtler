using Dalamud.Bindings.ImGui;
namespace BlackJackButtler.Windows;

internal static class Dialog
{
    internal static bool Begin(string title, ref bool open)
    {
        if (!open) return false;
        ImGui.SetNextWindowPos(ImGui.GetWindowViewport().GetCenter(), ImGuiCond.Appearing, new System.Numerics.Vector2(.5f));
        if (ImGui.Begin(title, ref open, ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoSavedSettings)
            && open && !(ImGui.IsWindowFocused() && ImGui.IsKeyPressed(ImGuiKey.Escape))) return true;
        open = false;
        ImGui.End();
        return false;
    }
}
