using System;
using System.Linq;
using System.Numerics;
using BlackJackButtler.Chat;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    // Do not call EnableDebugMode or DisableDebugMode here. Those replace session data,
    // synchronize players, and clear the real table when the test ends.
    private sealed class DebugDemo
    {
        internal readonly PlayerState[] Players = Enumerable.Range(1, 7).Select(i => new PlayerState
        {
            IsDebugPlayer = true,
            IsActivePlayer = i <= 2,
            Name = $"Tutorial {i}",
            Bank = i * 100000L,
            CurrentBet = 10000
        }).ToArray();

        internal bool OwnsDebug;
        internal bool OpenedLog;
        internal bool VisitedLog;
        internal bool OnMain;
        internal bool DrewTable;
        internal string? LastChange;
    }

    private DebugDemo? _debugDemo;
    internal bool ShowingDebugDemo => _debugDemo != null;
    internal bool TutorialOpenedLog => _debugDemo?.OpenedLog == true;

    private void UpdateDebugTutorial()
    {
        var step = _tutorial.Current;
        if (step == null || step.Section != Tour.Debug || step == Tour.DebugMode || step == Tour.DebugDone
            || _page is not (Page.Main or Page.Debug))
        {
            StopDebugTutorial();
            return;
        }

        var demo = _debugDemo ??= new DebugDemo();
        bool idle = !IsRecognitionActive && _players.Count == 0 && GameEngine.CurrentPhase == GamePhase.Waiting
            && !GameActionQueueManager.IsBusy && !CommandExecutor.IsRunning && !CommandExecutor.IsFollowUpPending
            && !TradeManager.IsTradeActive && !PayoutManagement.IsActive;
        if (idle && !Plugin.IsDebugMode)
        {
            Plugin.IsDebugMode = true;
            GameEngine.SetDebugMode(true);
            demo.OwnsDebug = true;
        }
        else if (!idle) ReleaseDebugMode(demo);

        bool showLog = step.Order >= Tour.LogWindow.Order;
        if (showLog && !demo.VisitedLog)
        {
            demo.VisitedLog = true;
            if (!Plugin.Instance.DebugPopout.IsOpen)
            {
                Plugin.Instance.OpenDebugPopout();
                demo.OpenedLog = true;
            }
        }
        if (!showLog && demo.VisitedLog) CloseDemoLog(demo);

        bool visitMain = step.Order >= Tour.TestPlayers.Order && step.Order < Tour.DebugOff.Order;
        if (visitMain == demo.OnMain) return;
        demo.OnMain = visitMain;
        demo.DrewTable = false;
        _page = visitMain ? Page.Main : Page.Debug;
        _topTabsForceReselect = true;
    }

    private static void ReleaseDebugMode(DebugDemo demo)
    {
        if (!demo.OwnsDebug) return;
        Plugin.IsDebugMode = false;
        GameEngine.SetDebugMode(false);
        demo.OwnsDebug = false;
    }

    private static void CloseDemoLog(DebugDemo demo)
    {
        if (demo.OpenedLog) Plugin.Instance.DebugPopout.IsOpen = false;
        demo.OpenedLog = demo.VisitedLog = false;
    }

    private void StopDebugTutorial()
    {
        if (_debugDemo == null) return;
        CloseDemoLog(_debugDemo);
        ReleaseDebugMode(_debugDemo);
        _debugDemo = null;
    }

    internal void DrawDemoLogLine()
    {
        if (_debugDemo == null) return;
        ImGui.TextColored(new Vector4(1f, .76f, .28f, 1f), _debugDemo.LastChange
            ?? (_tutorial.German ? "Tutorial   7 Testspieler, 2 aktiv" : "Tutorial   7 test players, 2 active"));
    }

    private void DrawDebugTutorialTable(DebugDemo demo)
    {
        demo.DrewTable = true;
        var de = _tutorial.German;
        ImGui.TextUnformatted(de ? "Tutorial   Testspieler" : "Tutorial   Test players");
        _tutorial.Mark(Tour.TestPlayers);
        if (!ImGui.BeginTable("##bjb_tutorial_players", _config.PlayerRollingForThemselves ? 11 : 10,
            ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable)) return;

        SetupTableColumns();
        ImGui.TableHeadersRow();
        for (int i = 0; i < demo.Players.Length; i++)
        {
            var p = demo.Players[i];
            ImGui.PushID(i);
            ImGui.TableNextRow();
            ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg0, ImGui.GetColorU32(p.IsActivePlayer
                ? new Vector4(.08f, .18f, .32f, 1) : new Vector4(.09f, .09f, .09f, 1)));
            ImGui.TableSetColumnIndex(1);
            if (ImGui.SmallButton(p.IsActivePlayer ? "X" : ">"))
            {
                p.IsActivePlayer = !p.IsActivePlayer;
                p.IsOnHold = p.ReadySkip = false;
                demo.LastChange = p.Name + (p.IsActivePlayer ? de ? "   aktiv" : "   joined" : de ? "   inaktiv" : "   left");
            }
            if (i == 2) _tutorial.Mark(Tour.TestJoin);
            ImGui.TableNextColumn();
            ImGui.BeginDisabled(!p.IsActivePlayer);
            if (ImGui.Checkbox("##ready", ref p.ReadySkip))
                demo.LastChange = p.Name + (p.ReadySkip ? de ? "   bereit" : "   ready" : de ? "   wartet" : "   waiting");
            if (i == 0) _tutorial.Mark(Tour.TestReady);
            ImGui.TableNextColumn();
            if (ImGui.Checkbox("##hold", ref p.IsOnHold))
                demo.LastChange = p.Name + (p.IsOnHold ? de ? "   pausiert" : "   paused" : de ? "   aktiv" : "   active");
            ImGui.EndDisabled();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(p.Name);
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(p.Bank.ToString("N0"));
            if (i == 0) _tutorial.Mark(Tour.TestBalance);
            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(-1);
            if (ImGui.InputLong("##tutorial_bet", ref p.CurrentBet, 0, 0))
            {
                p.CurrentBet = Math.Clamp(p.CurrentBet, 0, p.Bank);
                demo.LastChange = $"{p.Name}   Bet {p.CurrentBet:N0}";
            }
            ImGui.PopID();
        }
        ImGui.EndTable();
    }
}
