using System;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private string _timerFilter = "";

    private void DrawTimersPage()
    {
        _config.Timers ??= new();
        ImGui.TextUnformatted("Timers");
        ImGui.SameLine();
        ImGui.TextDisabled($"({_config.Timers.Count})");
        ImGui.SameLine();
        if (BJBGui.Button("+ Create"))
        {
            _config.Timers.Add(new TimerEntry { Color = RandomTimerColor() });
            _save();
        }
        _tutorial.Mark(Tour.CreateTimer);
        ImGui.SameLine();
        if (BJBGui.Button("Club Assistant")) OpenClubAssistant();
        Highlight(Place.Venue);
        const float filterWidth = 180f;
        ImGui.SameLine();
        var filterTotalWidth = filterWidth + ImGui.CalcTextSize("Filter").X + ImGui.GetStyle().ItemSpacing.X;
        var filterStartX = ImGui.GetWindowContentRegionMax().X - filterTotalWidth;
        if (ImGui.GetCursorPosX() > filterStartX)
            ImGui.NewLine();
        ImGui.SetCursorPosX(Math.Max(ImGui.GetCursorPosX(), filterStartX));
        ImGui.TextUnformatted("Filter");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(filterWidth);
        ImGui.InputText("##timer_filter", ref _timerFilter, 128);
        _tutorial.Mark(Tour.FilterTimers);
        ImGui.Spacing();
        ImGui.Indent(TimerIndent);
        DrawTimerTutorialExample();
        foreach (var timer in _config.Timers.ToArray())
            if (timer.Name.Contains(_timerFilter, StringComparison.OrdinalIgnoreCase))
                DrawTimerEntry(timer, false);
        ImGui.Unindent(TimerIndent);
    }

    private void DrawTimerEntry(TimerEntry timer, bool guided)
    {
        ImGui.PushID(timer.Id);
        var open = false;
        var deleteTimer = false;
        if (guided) ImGui.BeginGroup();
        if (ImGui.BeginTable("timer_header", 5, ImGuiTableFlags.SizingStretchProp))
        {
            ImGui.TableSetupColumn("Color", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
            ImGui.TableSetupColumn("Enable", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
            ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Duplicate", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
            ImGui.TableSetupColumn("Delete", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight());
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            var color = timer.Color;
            if (ImGui.ColorEdit4("##timer_color", ref color, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.AlphaBar))
            { timer.Color = color; _save(); }
            ImGui.TableNextColumn();
            if (ImGui.Checkbox("##enabled", ref timer.Enabled)) SaveTimerChange(timer);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Enable");
            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Header, new Vector4(color.X * .45f, color.Y * .45f, color.Z * .45f, .9f));
            if (guided) ImGui.SetNextItemOpen(true, ImGuiCond.Always);
            open = ImGui.CollapsingHeader($"{timer.Name}###header");
            ImGui.PopStyleColor();
            DrawAddressLabel(timer.Name, timer.HousingAddress);
            if (ImGui.IsItemHovered() && !string.IsNullOrWhiteSpace(timer.HousingAddress))
                ImGui.SetTooltip(timer.HousingAddress);
            ImGui.TableNextColumn();
            if (BJBGui.Button("D##duplicate", new Vector2(ImGui.GetFrameHeight(), 0)) && !guided)
            {
                var copy = timer.Duplicate();
                for (int n = 2; _config.Timers.Any(t => t.Name == copy.Name); n++)
                    copy.Name = $"{timer.Name} (Copy {n})";
                _config.Timers.Insert(_config.Timers.IndexOf(timer) + 1, copy);
                _save();
            }
            if (guided) _tutorial.Mark(Tour.TimerDuplicate);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Duplicate this timer with Enable and Activate on entry switched off.");
            ImGui.TableNextColumn();
            deleteTimer = TimerDeleteButton("timer");
            ImGui.EndTable();
        }
        if (guided)
        {
            ImGui.EndGroup();
            _tutorial.Mark(Tour.TimerHeader);
        }
        if (deleteTimer && !guided)
        {
            if (_pendingAddressEdit == timer) _pendingAddressEdit = null;
            _config.Timers.Remove(timer);
            _save();
            ImGui.PopID();
            return;
        }
        if (open || guided)
        {
            ImGui.Indent(TimerIndent * 2);
            ImGui.Spacing();
            if (BeginTimerFields("timer_details"))
            {
                TimerField("Name");
                ImGui.SetNextItemWidth(Math.Min(ImGui.GetContentRegionAvail().X, 520f));
                if (ImGui.InputText("##name", ref timer.Name, 128)) _save();
                if (guided) _tutorial.Mark(Tour.TimerName);
                TimerField("Location");
                DrawTimerLocation(timer, guided);
                TimerField("Schedule");
                TimerCombo("##schedule", ref timer.Schedule, timer);
                if (guided) _tutorial.Mark(Tour.TimerScheduleMode);
                ImGui.EndTable();
            }
            DrawTimerTiming(timer, guided);
            DrawTimerActiveTimes(timer, guided);
            DrawTimerRules(timer, guided);
            DrawTimerActions(timer, guided);
            ImGui.Separator();
            if (BJBGui.Button("Try") && !guided) TimerManager.Try(_config, timer);
            if (guided) _tutorial.Mark(Tour.TimerTry);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Run all actions in order, ignoring the location, schedule and rules.");
            ImGui.SameLine();
            if (guided) ImGui.BeginGroup();
            ImGui.TextUnformatted("Move timer");
            ImGui.SameLine();
            var index = _config.Timers.IndexOf(timer);
            if (BJBGui.Button("Up") && index > 0) { _config.Timers.RemoveAt(index); _config.Timers.Insert(index - 1, timer); _save(); }
            ImGui.SameLine();
            if (BJBGui.Button("Down") && index >= 0 && index < _config.Timers.Count - 1) { _config.Timers.RemoveAt(index); _config.Timers.Insert(index + 1, timer); _save(); }
            if (guided)
            {
                ImGui.EndGroup();
                _tutorial.Mark(Tour.TimerOrder);
            }
            ImGui.Spacing();
            ImGui.Unindent(TimerIndent * 2);
        }
        ImGui.PopID();
    }

    private void TimerCombo<T>(string label, ref T value, TimerEntry timer) where T : struct, Enum
    {
        ImGui.SetNextItemWidth(Math.Min(ImGui.GetContentRegionAvail().X, 220f));
        if (!ImGui.BeginCombo(label, value.ToString())) return;
        foreach (var option in Enum.GetValues<T>())
            if (ImGui.Selectable(option.ToString(), option.Equals(value)))
            { value = option; SaveTimerChange(timer); }
        ImGui.EndCombo();
    }
}
