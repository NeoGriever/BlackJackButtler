using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    // This example is only drawn by the editor. It never joins the scheduler or a saved preset.
    private void DrawTimerTutorialExample()
    {
        if (!_tutorial.Guides(Tour.CreateTimer)) return;
        var timer = TimerTutorial.Example(_tutorial.Current, _tutorial.German);
        ImGui.PushStyleVar(ImGuiStyleVar.DisabledAlpha, .85f);
        ImGui.BeginDisabled();
        DrawTimerEntry(timer, true);
        ImGui.EndDisabled();
        ImGui.PopStyleVar();
        ImGui.Separator();
    }
}

internal static class TimerTutorial
{
    internal static TimerEntry Example(TutorialStep? step, bool german)
    {
        var order = step?.Section == Tour.Timers ? step.Order : 0;
        var command = step == Tour.TimerGroup;
        var timer = new TimerEntry
        {
            Id = "tutorial_timer",
            Name = german ? "Beispiel für die Abendschicht" : "Evening shift example",
            HousingAddress = "Ragnarok, Mist, W1, P10",
            AddressEnabled = true,
            ActivateOnEntry = true,
            Schedule = step == Tour.TimerFixed ? TimerSchedule.SpecificTime :
                order >= Tour.TimerEvent.Order ? TimerSchedule.Situation : TimerSchedule.Interval,
            IntervalSeconds = 1800,
            RoundSeconds = 900,
            WindowSeconds = 180,
            SpecificTimes = [20 * 3600 + 1800, 22 * 3600],
            Situation = step == Tour.TimerGroupCount ? TimerSituation.PlayerCount : TimerSituation.Trade,
            PlayerCount = 3,
            DelaySeconds = 60,
            ActiveTimes = [new() { Id = "evening", FromSeconds = 20 * 3600, DurationSeconds = 5 * 3600 }],
            TableRule = TimerRuleMode.Active,
            PlayersRule = TimerRuleMode.Active,
            PlayersThreshold = 0,
            StatsRule = TimerRuleMode.Active,
            Actions = [new()
            {
                Action = command ? TimerAction.Command : TimerAction.Chat,
                Value = command ? (german ? "Handel bestätigen" : "Confirm trade") :
                    (german ? "/echo <s_t> hat <s_a> Gil gehandelt." : "/echo <s_t> traded <s_a> Gil.")
            }]
        };
        if (step == Tour.TimerTableOpen || step == Tour.TimerPFOpen || step == Tour.TimerActionOrder)
        {
            timer.Actions = [new() { Action = TimerAction.TableOpen }, new() { Action = TimerAction.PFOpen }];
            timer.Schedule = TimerSchedule.SpecificTime;
            timer.SpecificTimes = [20 * 3600];
            timer.TableStateOpen = false;
            timer.PlayersRule = timer.StatsRule = TimerRuleMode.Ignore;
        }
        return timer;
    }
}
