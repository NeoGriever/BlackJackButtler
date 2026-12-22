using System;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawTimerActions(TimerEntry timer, bool guided)
    {
        TimerSection("Actions");
        ImGui.SameLine();
        if (BJBGui.Button("+ Add action"))
        {
            timer.Actions.Add(new TimerActionStep());
            SaveTimerChange(timer);
        }
        if (guided) _tutorial.Mark(Tour.TimerAddAction);

        ImGui.Indent(TimerIndent);
        if (!BeginTimerFields("timer_actions"))
        {
            ImGui.Unindent(TimerIndent);
            return;
        }
        for (int index = 0; index < timer.Actions.Count; index++)
        {
            var step = timer.Actions[index];
            ImGui.PushID(index);
            TimerField($"Action {index + 1}");
            TimerCombo("##type", ref step.Action, timer);
            if (guided)
            {
                if (index == 0) _tutorial.Mark(Tour.TimerActionMode);
                if (step.Action == TimerAction.TableOpen) _tutorial.Mark(Tour.TimerTableOpen);
                if (step.Action == TimerAction.PFOpen) _tutorial.Mark(Tour.TimerPFOpen);
            }

            if (timer.Actions.Count > 1)
            {
                var room = ImGui.GetContentRegionAvail().X - ImGui.GetItemRectSize().X;
                if (room >= ImGui.CalcTextSize("UpDownD").X +
                    6 * ImGui.GetStyle().FramePadding.X + 3 * ImGui.GetStyle().ItemSpacing.X)
                    ImGui.SameLine();
                ImGui.BeginGroup();
                ImGui.BeginDisabled(index == 0);
                bool up = BJBGui.Button("Up");
                ImGui.EndDisabled();
                ImGui.SameLine();
                ImGui.BeginDisabled(index == timer.Actions.Count - 1);
                bool down = BJBGui.Button("Down");
                ImGui.EndDisabled();
                ImGui.SameLine();
                bool remove = TimerDeleteButton("action");
                ImGui.EndGroup();
                if (guided && index == 0) _tutorial.Mark(Tour.TimerActionOrder);
                if (up || down || remove)
                {
                    timer.Actions.RemoveAt(index);
                    if (!remove) timer.Actions.Insert(up ? index - 1 : index + 1, step);
                    SaveTimerChange(timer);
                    ImGui.PopID();
                    break;
                }
            }

            DrawTimerActionValue(timer, step, guided);
            ImGui.PopID();
        }
        ImGui.EndTable();
        ImGui.Unindent(TimerIndent);
    }

    private void DrawTimerActionValue(TimerEntry timer, TimerActionStep step, bool guided)
    {
        if (step.Action == TimerAction.TableOpen)
            ImGui.TextDisabled(_showRestoreSessionButton && !guided
                ? "Restore or dismiss the previous session before opening a table."
                : "Opens a closed table. An open table keeps its session.");
        else if (step.Action == TimerAction.PFOpen)
            ImGui.TextDisabled("Starts recruitment with your PF settings. Active listings stay unchanged.");

        if (step.Action is TimerAction.Command or TimerAction.CustomButton or TimerAction.SystemEvent)
        {
            var groups = step.Action == TimerAction.CustomButton ? _config.CustomCommandGroups : _config.CommandGroups;
            TimerField("Select", nested: true);
            ImGui.SetNextItemWidth(Math.Min(ImGui.GetContentRegionAvail().X, 220f));
            if (ImGui.BeginCombo("##select", step.Value))
            {
                foreach (var group in groups)
                    if (ImGui.Selectable(group.Name, step.Value == group.Name)) { step.Value = group.Name; SaveTimerChange(timer); }
                if (step.Action == TimerAction.SystemEvent && ImGui.Selectable("Payout", step.Value == "Payout"))
                { step.Value = "Payout"; SaveTimerChange(timer); }
                ImGui.EndCombo();
            }
            if (guided) _tutorial.Mark(Tour.TimerGroup);
        }
        if (step.Action is TimerAction.Chat or TimerAction.Command or TimerAction.SystemEvent)
        {
            TimerField("Text / name", nested: true);
            ImGui.SetNextItemWidth(Math.Min(ImGui.GetContentRegionAvail().X, 520f));
            if (ImGui.InputText("##text", ref step.Value, 512)) SaveTimerChange(timer);
            if (guided) _tutorial.Mark(Tour.TimerText);
        }
    }
}
