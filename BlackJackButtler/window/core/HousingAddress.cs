using System;
using Dalamud.Game.ClientState.Conditions;
using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Client.Game;
using Lumina.Excel.Sheets;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private long _nextAddressRefresh;
    private string _housingAddress = "";
    private volatile bool _addressUnavailable;
    internal string TimerHousingAddress => _addressUnavailable ? "" : _housingAddress;
    private static bool ChangingAreas => Svc.Condition[ConditionFlag.BetweenAreas] || Svc.Condition[ConditionFlag.BetweenAreas51];
    internal bool CanRunOpeningAction => !BlacklistManager.IsBlocked && Plugin.ClientState.IsLoggedIn
        && Plugin.ObjectTable.LocalPlayer != null && !ChangingAreas && !_addressUnavailable;

    internal void UpdateHousingAddress()
    {
        if (BlacklistManager.IsBlocked || !Plugin.ClientState.IsLoggedIn)
        {
            _addressUnavailable = true;
            OnHousingAddressChanged("");
            return;
        }

        // Suspend bound timers during loading, but do not treat a reload of the same plot as an entry.
        if (ChangingAreas)
        {
            _addressUnavailable = true;
            return;
        }
        var now = Environment.TickCount64;
        if (!_addressUnavailable && now < _nextAddressRefresh) return;
        _nextAddressRefresh = now + 500;
        OnHousingAddressChanged(ReadHousingAddress());
        _addressUnavailable = false;
    }

    private void OnHousingAddressChanged(string address)
    {
        if (string.Equals(_housingAddress, address, StringComparison.OrdinalIgnoreCase)) return;
        var previous = _housingAddress;
        _housingAddress = address;
        _addressCopiedUntil = 0;
        if (_config.Timers != null && TimerManager.OnHousingAddressChanged(_config.Timers, previous, address))
            _save();
        var preset = FindBettingPresetForAddress(address);
        if (preset != null)
            ApplyBettingPreset(preset);
    }

    private static unsafe string ReadHousingAddress()
    {
        var player = Plugin.ObjectTable.LocalPlayer;
        if (player == null) return "";
        var housing = HousingManager.Instance();
        if (housing == null || housing->CurrentTerritory == null) return "";
        var world = player.CurrentWorld.ValueNullable?.Name.ToString();
        if (string.IsNullOrEmpty(world)) return "";

        try
        {
            var ipc = Plugin.PluginInterface.GetIpcSubscriber<(int Kind, int Ward, int Plot)?>("Lifestream.GetCurrentPlotInfo");
            if (ipc.HasFunction && ipc.InvokeFunc() is { } info)
            {
                var address = FormatHousingAddress(world, info.Kind, info.Ward, info.Plot, 0);
                if (address.Length > 0) return address;
            }
        }
        catch (Exception ex) when (ex is Dalamud.Plugin.Ipc.Exceptions.IpcError or System.Reflection.TargetInvocationException)
        {
            // The optional provider can unload between the availability check and the call.
        }

        // Lifestream omits apartments. Resolve the district from the housing territory.
        var territories = Svc.Data.GetExcelSheet<TerritoryType>();
        var territory = housing->GetCurrentHouseId().TerritoryTypeId;
        if (territory == 0 || !territories.TryGetRow(territory, out var zone))
        {
            if (!territories.TryGetRow(Plugin.ClientState.TerritoryType, out zone)) return "";
        }
        var kind = zone.PlaceNameRegion.RowId switch
        {
            22 => 8, 23 => 2, 24 => 9, 25 => 70, 2402 => 111, _ => 0
        };
        return FormatHousingAddress(world, kind, housing->GetCurrentWard(), housing->GetCurrentPlot(), housing->GetCurrentRoom());
    }

    private static string FormatHousingAddress(string world, int kind, int ward, int plot, int room)
    {
        // Lifestream ResidentialAetheryteKind, zero-based wards and plots, one-based rooms.
        var district = kind switch
        {
            8 => "Mist", 2 => "Lavender Beds", 9 => "Goblet", 70 => "Empyreum", 111 => "Shirogane", _ => null
        };
        if (district == null || ward < 0) return "";
        var address = $"{world}, {district}, W{ward + 1}";
        if (plot is -128 or -127)
        {
            var apartment = room > 0 ? $"Apt {room}" : "Apt Lobby";
            return $"{address}, {apartment}" + (plot == -127 ? " (Sub)" : "");
        }
        if (plot == -1) return address;
        return plot is >= 0 and < 60 ? $"{address}, P{plot + 1}" : "";
    }
}
