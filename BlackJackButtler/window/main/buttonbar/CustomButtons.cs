using System;
using System.Numerics;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Windowing;
using Dalamud.Game.ClientState.Objects.SubKinds;
using System.Threading.Tasks;
using BlackJackButtler.Chat;
using BlackJackButtler.Regex;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawCustomButtonBar()
    {
        if (_config.CustomButtonEntries.Count == 0 && _config.CustomCommandGroups.Count == 0) return;

        if (_config.ButtonBarPopout)
        {
            if (BJBGui.SmallButton("\u2190##popout_close"))
            {
                _config.ButtonBarPopout = false;
                Plugin.Instance.CloseButtonBar();
                _save();
            }
            _tutorial.Mark(Tour.Buttons);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Show buttons here");
            ImGui.Spacing();
            return;
        }

        RenderCustomButtons("main");

        ImGui.SameLine();
        if (BJBGui.SmallButton("\u2192##popout_open"))
        {
            _config.ButtonBarPopout = true;
            Plugin.Instance.OpenButtonBar();
            _save();
        }
        _tutorial.Mark(Tour.Buttons);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Pop out buttons");

        ImGui.Spacing();
    }

    internal void RenderCustomButtons(string idSuffix, bool vertical = false)
    {
        EnsureButtonOrderMigration();
        bool isRunning = CommandExecutor.IsRunning;
        if (isRunning) ImGui.BeginDisabled();

        bool prevWasButton = false;

        for (int i = 0; i < _config.CustomButtonEntries.Count; i++)
        {
            var entry = _config.CustomButtonEntries[i];

            if (entry.IsBreak)
            {
                if (!entry.IsVisible) continue;
                if (prevWasButton)
                {
                    bool hasButtonAfter = false;
                    for (int j = i + 1; j < _config.CustomButtonEntries.Count; j++)
                    {
                        var followingEntry = _config.CustomButtonEntries[j];
                        if (followingEntry.IsBreak) continue;
                        var followingGroup = FindCustomButtonGroup(followingEntry);
                        if (followingGroup != null && followingGroup.IsActive && followingGroup.IsVisible)
                        {
                            hasButtonAfter = true;
                            break;
                        }
                    }
                    if (!hasButtonAfter) continue;
                    prevWasButton = false;
                }
                continue;
            }

            var group = FindCustomButtonGroup(entry);
            if (group == null) continue;
            if (!group.IsActive || !group.IsVisible) continue;

            string displayLabel = !string.IsNullOrEmpty(group.ButtonLabel) ? group.ButtonLabel : group.Name;

            var buttonSize = _config.ButtonBarFixedWidth ? new Vector2(_config.ButtonBarFixedWidthValue, 0) : Vector2.Zero;
            bool clicked = BJBGui.CustomButton($"{displayLabel}##{idSuffix}_{i}", buttonSize, group, prevWasButton && !vertical);

            if (clicked)
            {
                var targetName = _players.FirstOrDefault(p => p.IsCurrentTurn)?.DisplayName
                              ?? _dealer.DisplayName;
                var groupName = group.Name;
                GameActionQueueManager.Enqueue(
                    $"CustomButton:{groupName}",
                    () => CommandExecutor.ExecuteGroup(
                        groupName,
                        targetName,
                        _config
                    ),
                    $"CustomButton:{groupName}:{targetName}"
                );
            }

            prevWasButton = true;
        }

        if (isRunning) ImGui.EndDisabled();
    }
}
