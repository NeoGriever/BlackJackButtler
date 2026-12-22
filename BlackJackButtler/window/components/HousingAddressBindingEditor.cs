using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private HousingAddressBinding? _pendingAddressEdit;

    private static void DrawAddressLabel(string name, string address)
    {
        if (string.IsNullOrWhiteSpace(address)) return;
        var label = $"( {address} )";
        var size = ImGui.CalcTextSize(label);
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var x = max.X - size.X - ImGui.GetStyle().FramePadding.X;
        if (x >= min.X + ImGui.GetTreeNodeToLabelSpacing() + ImGui.CalcTextSize(name).X + 12f)
            ImGui.GetWindowDrawList().AddText(new Vector2(x, (min.Y + max.Y - size.Y) * 0.5f),
                ImGui.GetColorU32(ImGuiCol.Text), label);
    }

    private static float AddressInputWidth()
    {
        var spacing = ImGui.GetStyle().ItemSpacing.X;
        var button = ImGui.CalcTextSize("Set from current").X + 2f * ImGui.GetStyle().FramePadding.X;
        return Math.Clamp(ImGui.GetContentRegionAvail().X - button - 2f * ImGui.GetFrameHeight() - 3f * spacing, 80f, 340f);
    }

    private void DrawAddressBinding(HousingAddressBinding binding, float inputWidth)
    {
        if (ImGui.Checkbox("##address_enabled", ref binding.AddressEnabled))
            SaveAddressChange(binding);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip(binding is TimerEntry
            ? "Only run this timer at the specified housing address."
            : "Enable address binding");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(inputWidth);
        if (ImGui.InputTextWithHint("##address", "Housing address", ref binding.HousingAddress, 128))
            _pendingAddressEdit = binding;

        ImGui.SameLine();
        ImGui.BeginDisabled(_housingAddress.Length == 0);
        if (BJBGui.Button("Set from current"))
        {
            binding.HousingAddress = _housingAddress;
            SaveAddressChange(binding);
        }
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(_housingAddress.Length == 0 ? "No housing address detected" : _housingAddress);

        ImGui.SameLine();
        if (ImGui.Checkbox("##activate_on_entry", ref binding.ActivateOnEntry))
            SaveAddressChange(binding);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip(binding is TimerEntry
            ? "Activate on entry. With address binding on, entering this location enables the timer. Its schedule still applies."
            : "Activate on entry");
    }

    private void SaveAddressChange(HousingAddressBinding binding)
    {
        if (binding is TimerEntry timer) SaveTimerChange(timer);
        else _save();
    }

    private void SavePendingAddressEdit()
    {
        if (_pendingAddressEdit is not { } binding) return;
        _pendingAddressEdit = null;
        binding.HousingAddress = binding.HousingAddress.Trim();
        if (binding.HousingAddress.Length == 0) binding.ActivateOnEntry = false;
        SaveAddressChange(binding);
    }
}
