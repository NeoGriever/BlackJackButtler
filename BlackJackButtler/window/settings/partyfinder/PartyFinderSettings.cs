using System.Linq;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawPartyFinderSettings()
    {
        const float column = 175f;
        void DrawToggle(string label, string id, ref bool enabled, bool available = true)
        {
            ImGui.TextUnformatted(label);
            ImGui.SameLine(column);
            var off = !available || !enabled;
            ImGui.BeginDisabled(!available);
            if (BJBOnOffSwitch.Draw(id, ref off, "Off", "On"))
            {
                enabled = !off;
                _save();
            }
            ImGui.EndDisabled();
        }

        var settings = _config.PartyFinder;
        ImGui.TextUnformatted("Party Finder");
        ImGui.Spacing();
        ImGui.TextUnformatted("Recruitment");
        _tutorial.Mark(Tour.Recruitment);
        ImGui.SameLine(column);
        if (BJBOnOffSwitch.Draw("pf_world", ref settings.MyWorldOnly, "My World", "Cross-world", 112f))
            _save();

        DrawToggle("Password", "v3_pf_password", ref settings.UsePassword);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(80f);
        var password = settings.Password ?? "";
        if (ImGui.InputText("##pf_code", ref password, 4, ImGuiInputTextFlags.CharsDecimal | ImGuiInputTextFlags.AutoSelectAll))
        {
            settings.Password = new string(password.Where(char.IsAsciiDigit).ToArray());
            _save();
        }
        _tutorial.Mark(Tour.Password);
        if (settings.UsePassword && !settings.TryGetPassword(out _))
        {
            ImGui.SameLine();
            ImGui.TextUnformatted("Enter four digits.");
        }

        var selected = PartyFinderRaid.Selected(settings.RaidId);
        DrawToggle("Alliance", "pf_alliance", ref settings.Alliance, selected != null);
        _tutorial.Mark(Tour.Alliance);
        if (selected == null)
        {
            ImGui.SameLine();
            ImGui.TextDisabled("No alliance raids unlocked.");
            return;
        }
        if (!settings.Alliance) return;

        ImGui.SameLine();
        ImGui.SetNextItemWidth(System.Math.Min(340f, ImGui.GetContentRegionAvail().X));
        if (!ImGui.BeginCombo("##pf_raid", selected.Name)) return;
        foreach (var raid in PartyFinderRaid.Unlocked())
        {
            var current = raid.DutyId == selected.DutyId;
            if (ImGui.Selectable(raid.Name, current))
            {
                settings.RaidId = raid.DutyId;
                _save();
            }
            if (current) ImGui.SetItemDefaultFocus();
        }
        ImGui.EndCombo();
    }
}
