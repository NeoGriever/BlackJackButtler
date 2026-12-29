using Dalamud.Interface;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    internal void DrawDealerPanel(string idSuffix = "")
    {
        if (ImGui.BeginTable($"bjb_dealer_table_v2{idSuffix}", 4, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg))
        {
            ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthFixed, 170);
            ImGui.TableSetupColumn("Cards", ImGuiTableColumnFlags.WidthStretch, 1.0f);
            ImGui.TableSetupColumn("Points", ImGuiTableColumnFlags.WidthFixed, 65);
            ImGui.TableSetupColumn("Dealer Controls", ImGuiTableColumnFlags.WidthFixed, 240);
            ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
            for (int i = 0; i < 3; i++)
            {
                ImGui.TableNextColumn();
                ImGui.TableHeader(ImGui.TableGetColumnName(i));
            }
            ImGui.TableNextColumn();
            ImGui.TextUnformatted("Dealer Controls");
            var detached = _config.TablePopout;
            ImGui.PushFont(UiBuilder.IconFont);
            var icon = (detached ? FontAwesomeIcon.WindowRestore : FontAwesomeIcon.ExternalLinkAlt).ToIconString();
            float width = ImGui.CalcTextSize(icon).X + 2 * ImGui.GetStyle().FramePadding.X;
            ImGui.SameLine(ImGui.GetCursorPosX() + ImGui.GetContentRegionAvail().X - width);
            bool clicked = ImGui.SmallButton(icon + "##table_popout" + idSuffix);
            ImGui.PopFont();
            _tutorial.Mark(Tour.Popout);
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(detached ? "Return table to Main" : "Open table in a separate window");
            if (clicked && _tablePopoutWindow != null)
            {
                _tablePopoutWindow.IsOpen = _config.TablePopout = !detached;
                _save();
            }
            ImGui.TableNextRow();
            DrawDealerRow();
            ImGui.EndTable();
        }
    }
}
