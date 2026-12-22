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
    private void DrawNearbySettingsContent()
    {
        DrawSettingsToggle("Enabled", "nearby_enabled", ref _config.ShowNearbyPlayers);
        _tutorial.Mark(Tour.ShowNearby);
        ImGui.TextUnformatted("Initial list state");
        _tutorial.Mark(Tour.InitialList);
        ImGui.SameLine(200f);
        var initialVisibility = _config.NearbyInitialVisibility;
        ImGui.SetNextItemWidth(140f);
        if (BJBGui.Combo("##nearby_initial_visibility", ref initialVisibility, "Open\0Closed\0Last\0"))
        {
            _config.NearbyInitialVisibility = initialVisibility;
            _nearbyVisibilityInitialized = false;
            _save();
        }
        IntInputSave("Columns##nearby_columns", ref _config.NearbyColumns, 1, 5, 1, 2);
        _tutorial.Mark(Tour.Columns);
        Header("Sound");
        Indent(() => DrawNearbySoundSettings("v2"));
    }
}
