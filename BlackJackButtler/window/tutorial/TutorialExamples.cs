using System.Collections.Generic;
using BlackJackButtler.Regex;
using Dalamud.Bindings.ImGui;
using Newtonsoft.Json;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    // Use the real editors on detached examples. No entry is inserted into the configuration.
    private void DrawMessageTutorialExample()
    {
        if (!_tutorial.Guides(Tour.BatchName)) return;
        ImGui.PushID("tutorial_batch");
        ImGui.BeginDisabled();
        var batch = new MessageBatch
        {
            Name = "Tutorial",
            Mode = SelectionMode.Iterative,
            Messages = _tutorial.German ? ["Willkommen am Tisch.", "Schön, dass du da bist."] : ["Welcome to the table.", "Good to see you."]
        };
        var name = batch.Name;
        ImGui.InputText("Batch Name", ref name, 64);
        _tutorial.Mark(Tour.BatchName);
        DrawMessageListEditor(batch, false, false, -1, true);
        ImGui.EndDisabled();
        ImGui.PopID();
    }

    private void DrawButtonTutorialExample()
    {
        if (!_tutorial.Guides(Tour.OwnLabel)) return;
        ImGui.PushID("tutorial_button");
        ImGui.BeginDisabled();
        var group = new CommandGroup
        {
            Name = "Tutorial",
            ButtonLabel = _tutorial.German ? "Begrüßen" : "Greet",
            Commands = [new PluginCommand { Text = "/p #{Tutorial}" }]
        };
        DrawOwnButtonGroupEditor(group, new CustomButtonEntry(), -1);
        ImGui.EndDisabled();
        ImGui.PopID();
    }

    private void DrawRegexTutorialExample()
    {
        if (!_tutorial.Guides(Tour.CustomSource)) return;
        ImGui.BeginDisabled();
        DrawRegexEntry(-1, false, 0, [], new UserRegexEntry
        {
            Name = "Tutorial",
            Enabled = false,
            Mode = RegexEntryMode.Trigger,
            Action = RegexAction.WantHit,
            Patterns = ["^hit$"],
            Sources = RegexChatSource.Party
        });
        ImGui.EndDisabled();
    }

    private void DrawTutorialReport()
    {
        bool de = _tutorial.German;
        ImGui.Separator();
        ImGui.TextDisabled(de ? "Beispiel mit festen Werten" : "Example with fixed values");
        ImGui.TextUnformatted(de ? "Endbestand 130000, Anfang 20000, Differenz 110000" : "End 130000, start 20000, difference 110000");
        _tutorial.Mark(Tour.Difference);
        ImGui.TextUnformatted(de ? "Trinkgeld 10000, Gewinn 100000" : "Tips 10000, profit 100000");
        _tutorial.Mark(Tour.Profit);
        ImGui.TextUnformatted(de ? "20 Prozent von 100000 sind 20000, Lohn 5000" : "20 percent of 100000 is 20000, wage 5000");
        _tutorial.Mark(Tour.Calculation);
        ImGui.TextUnformatted(de ? "Ergebnis 15000 Gil" : "Result 15000 gil");
        _tutorial.Mark(Tour.Result);
    }

    private TutorialPresets? _tutorialPresets;

    private sealed class TutorialPresets
    {
        internal readonly List<string> Stack = [];
        internal readonly PresetEntry[] Examples;
        internal readonly bool German;
        private TutorialStep? last;

        internal TutorialPresets(bool german)
        {
            German = german;
            Examples =
            [
                Example("Tutorial A", german ? "Willkommen am Tisch." : "Welcome to the table."),
                Example("Tutorial B", german ? "Die nächste Runde beginnt." : "The next round begins.")
            ];
        }

        private static PresetEntry Example(string name, string greeting) => new()
        {
            PresetId = name,
            Name = name,
            ApplySettingsGeneral = false,
            ApplyMessagesCustom = false,
            ApplyMessagesDefault = false,
            ApplyOwnButtons = false,
            SnapshotJson = JsonConvert.SerializeObject(new
            {
                CommandGroups = new[] { new CommandGroup { Name = "DealStart", Commands = [new PluginCommand { Text = "/p " + greeting }] } }
            })
        };

        // Demonstrate the order even when the user advances without clicking the examples.
        internal void Enter(TutorialStep? step)
        {
            if (last == step) return;
            last = step;
            if (step == Tour.StackSecond || step == Tour.StackOrder || step == Tour.PreviewUse)
            {
                if (!Stack.Contains(Examples[0].PresetId)) Stack.Add(Examples[0].PresetId);
                if (step != Tour.StackSecond && !Stack.Contains(Examples[1].PresetId)) Stack.Add(Examples[1].PresetId);
            }
        }
    }

    private void DrawPresetArrow(PresetEntry preset, List<string> stack, TutorialStep? step = null)
    {
        bool selected = stack.Contains(preset.PresetId);
        if (ImGui.Button(selected ? ">##preview" : "<##preview", new System.Numerics.Vector2(24f, 0)))
        {
            if (selected) stack.Remove(preset.PresetId);
            else stack.Add(preset.PresetId);
        }
        _tutorial.Mark(step);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(selected ? "Remove from Preview" : "Use for Preview");
        if (stack.Contains(preset.PresetId))
        {
            ImGui.SameLine(0, 3);
            ImGui.TextDisabled($"{stack.IndexOf(preset.PresetId) + 1}");
        }
    }

    private void DrawTutorialPresetRows()
    {
        if (_tutorialPresets == null) return;
        foreach (var preset in _tutorialPresets.Examples)
        {
            ImGui.PushID(preset.PresetId);
            DrawPresetArrow(preset, _tutorialPresets.Stack,
                preset == _tutorialPresets.Examples[0] ? Tour.StackFirst : Tour.StackSecond);
            ImGui.SameLine();
            ImGui.TextUnformatted(preset.Name);
            ImGui.PopID();
        }
        ImGui.Separator();
    }
}
