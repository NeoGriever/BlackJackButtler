using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private enum ClubStep { Club, Betting, Shouts, Actions, Review }
    private ClubStep _clubStep;
    private ClubTimerPlan? _clubPlan;
    private bool _focusClubAssistant;

    private static Vector4 RandomTimerColor() => HsvToRgba(Random.Shared.NextSingle(), 0.65f, 0.9f);

    private void OpenClubAssistant()
    {
        if (_clubPlan == null)
        {
            _clubPlan = new ClubTimerPlan { Color = RandomTimerColor() };
            _clubStep = ClubStep.Club;
        }
        _focusClubAssistant = true;
    }

    private void DrawClubAssistant()
    {
        if (_clubPlan is not { } plan) return;

        var viewport = ImGui.GetWindowViewport();
        var line = ImGui.GetTextLineHeight();
        var size = Vector2.Min(new Vector2(Math.Max(680f, 46 * line), 33 * line), viewport.WorkSize * .95f);
        ImGui.SetNextWindowSize(size);
        ImGui.SetNextWindowPos(viewport.GetCenter(), ImGuiCond.Appearing, new Vector2(.5f));
        if (_focusClubAssistant)
        {
            ImGui.SetNextWindowFocus();
            _focusClubAssistant = false;
        }
        // Keep the assistant readable even when the main window is transparent.
        ImGui.PushStyleColor(ImGuiCol.WindowBg, ImGui.GetStyle().Colors[(int)ImGuiCol.PopupBg]);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(line));
        bool open = true;
        if (ImGui.Begin("Club Assistant###bjb_club_assistant", ref open,
            ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoSavedSettings))
        {
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(line * .55f, line * .4f));
            DrawClubProgress();
            var footer = ImGui.GetFrameHeight() + ImGui.GetStyle().ItemSpacing.Y * 3 + 1;
            if (ImGui.BeginChild($"##club_{_clubStep}", new Vector2(0, -footer), false))
            {
                ImGui.Spacing();
                switch (_clubStep)
                {
                    case ClubStep.Club: DrawClubDetails(plan); break;
                    case ClubStep.Betting: DrawClubBetting(plan); break;
                    case ClubStep.Shouts: DrawClubShouts(plan); break;
                    case ClubStep.Actions: DrawClubOpening(plan); break;
                    case ClubStep.Review: DrawClubReview(plan); break;
                }
            }
            ImGui.EndChild();
            ImGui.Separator();
            if (BJBGui.Button("Cancel")) open = false;
            bool skip = false;
            if (_clubStep == ClubStep.Betting)
            {
                ImGui.SameLine();
                skip = BJBGui.Button("Skip");
            }
            var buttonWidth = line * 6;
            var right = ImGui.GetWindowContentRegionMax().X;
            if (_clubStep != ClubStep.Club)
            {
                ImGui.SameLine(right - 2 * buttonWidth - ImGui.GetStyle().ItemSpacing.X);
                if (BJBGui.Button("Back", new Vector2(buttonWidth, 0))) _clubStep--;
            }
            ImGui.SameLine(right - buttonWidth);
            ImGui.BeginDisabled(string.IsNullOrWhiteSpace(plan.Name));
            var next = _clubStep switch { ClubStep.Review => "Create", ClubStep.Actions => "Review", _ => "Next" };
            if (BJBGui.Button(next, new Vector2(buttonWidth, 0)) || skip)
            {
                if (_clubStep == ClubStep.Betting) plan.SkipBetting = skip;
                if (_clubStep == ClubStep.Review)
                {
                    _config.Timers.AddRange(plan.CreateTimers());
                    AddClubBettingPreset(plan, _config.BettingPresets);
                    if (!plan.Name.Contains(_timerFilter, StringComparison.OrdinalIgnoreCase)) _timerFilter = "";
                    _save();
                    open = false;
                }
                else _clubStep++;
            }
            ImGui.EndDisabled();
            ImGui.PopStyleVar();
        }
        ImGui.End();
        ImGui.PopStyleVar();
        ImGui.PopStyleColor();
        if (!open) _clubPlan = null;
    }

    private void DrawClubProgress()
    {
        if (!ImGui.BeginTable("##club_progress", (int)ClubStep.Review + 1, ImGuiTableFlags.SizingStretchSame)) return;
        ImGui.TableNextRow();
        for (var step = ClubStep.Club; step <= ClubStep.Review; step++)
        {
            ImGui.TableNextColumn();
            var color = step == _clubStep ? ImGuiCol.Text : ImGuiCol.TextDisabled;
            ImGui.TextColored(ImGui.GetStyle().Colors[(int)color], $"{(int)step + 1}  {step}");
            var bar = ImGui.GetCursorScreenPos();
            var ink = step <= _clubStep ? new Vector4(1f, .55f, .12f, 1f) : ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg];
            ImGui.GetWindowDrawList().AddRectFilled(bar, bar + new Vector2(ImGui.GetContentRegionAvail().X, 3), ImGui.GetColorU32(ink));
            ImGui.Dummy(new Vector2(0, 3));
        }
        ImGui.EndTable();
    }

    private static void ClubHint(string text)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetStyle().Colors[(int)ImGuiCol.TextDisabled]);
        ImGui.TextWrapped(text);
        ImGui.PopStyleColor();
    }

    private void DrawClubDetails(ClubTimerPlan plan)
    {
        if (BeginTimerFields("club_details"))
        {
            TimerField("Club name");
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##club_name", "Required for both timers", ref plan.Name, 112);
            TimerField("Opening time");
            TimerTimeInput.Draw("opening", ref plan.Opening, 0, 1439);
            TimerField("Duration (optional)");
            TimerTimeInput.Draw("duration", ref plan.Duration, 1, 1440, !plan.UseDuration);
            ImGui.SameLine();
            ImGui.Checkbox("##use_duration", ref plan.UseDuration);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Set how long the club is open");
            ImGui.EndTable();
        }
        ImGui.TextWrapped(ClubHours(plan));
        ClubHint("Times are local (HH:MM). Set a duration for repeating shouts. The table stays open until you close it.");
        ImGui.Spacing();

        ImGui.TextUnformatted("Housing address (optional)");
        var button = ImGui.CalcTextSize("Set from current").X + 2 * ImGui.GetStyle().FramePadding.X;
        ImGui.SetNextItemWidth(-button - ImGui.GetStyle().ItemSpacing.X);
        ImGui.InputTextWithHint("##club_address", "World, District, W1, P10", ref plan.Address, 128);
        ImGui.SameLine();
        ImGui.BeginDisabled(TimerHousingAddress.Length == 0);
        if (BJBGui.Button("Set from current")) plan.Address = TimerHousingAddress;
        ImGui.EndDisabled();
        ClubHint("Both timers pause outside this address. Leave it blank to run anywhere.");
    }

    private void DrawClubBetting(ClubTimerPlan plan)
    {
        DrawClubBettingSummary(plan);
        ImGui.Spacing();
        DrawBetLimitEditor(plan.BetEntries, club: true);
        ImGui.Spacing();
        ClubHint("Click an amount and press Enter to confirm it. Next includes this preset. Skip creates only the timers.");
    }

    private void DrawClubBettingSummary(ClubTimerPlan plan)
    {
        var name = GetNextBettingPresetName(_config.BettingPresets, plan.Name.Trim());
        ImGui.TextWrapped($"Betting preset · {name}");
        var address = plan.Address.Trim();
        if (address.Length == 0)
            ClubHint("No address set. Activate this preset manually in Betting.");
        else
        {
            ClubHint($"Activates when you enter {address}.");
            if (FindBettingPresetForAddress(address) is { } previous)
                ImGui.TextWrapped($"This preset will take priority over '{previous.Name}' at this address.");
        }
    }

    private static void AddClubBettingPreset(ClubTimerPlan plan, List<BettingPreset> presets)
    {
        if (plan.SkipBetting) return;
        var address = plan.Address.Trim();
        var preset = new BettingPreset
        {
            Name = GetNextBettingPresetName(presets, plan.Name.Trim()),
            HousingAddress = address,
            AddressEnabled = address.Length > 0,
            ActivateOnEntry = address.Length > 0,
            Color = plan.Color,
            Entries = BettingLimits.Copy(plan.BetEntries)
        };
        presets.Insert(0, preset);
    }

    private void DrawClubShouts(ClubTimerPlan plan)
    {
        ImGui.TextUnformatted("Shout command (optional)");
        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##club_shout", ClubCommandLabel(plan.Shout)))
        {
            if (ImGui.Selectable("None", plan.Shout == null)) plan.Shout = null;
            // CommandExecutor resolves ordinary commands first, even for custom buttons.
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Payout" };
            void Options(List<CommandGroup> groups, TimerAction action)
            {
                foreach (var group in groups)
                {
                    if (string.IsNullOrWhiteSpace(group.Name) || !names.Add(group.Name)) continue;
                    var option = new TimerActionStep { Action = action, Value = group.Name };
                    if (ImGui.Selectable(ClubCommandLabel(option), plan.Shout == option)) plan.Shout = option;
                }
            }
            Options(_config.CommandGroups, TimerAction.Command);
            Options(_config.CustomCommandGroups, TimerAction.CustomButton);
            ImGui.EndCombo();
        }
        ClubHint("Choose a command or custom button that sends your shout. None leaves the shout timer disabled.");
        ImGui.Spacing();

        ImGui.TextWrapped(ClubHours(plan));
        if (plan.UseDuration)
        {
            if (BeginTimerFields("club_interval"))
            {
                TimerField("Shout interval");
                TimerTimeInput.Draw("interval", ref plan.Interval, 0, 1440);
                ImGui.EndTable();
            }
            ClubHint("Set the interval to 00:00 for a single shout at opening.");
        }
        else ClubHint("To repeat shouts, go back to Club and enable Duration.");
        if (plan.Shout != null) ImGui.TextWrapped(ClubShoutSchedule(plan));
    }

    private static string ClubHours(ClubTimerPlan plan) => plan.UseDuration
        ? $"Daily from {FormatTimerRange(plan.Opening, plan.Duration)}"
        : $"Opens daily at {FormatTimerTime(plan.Opening)}";

    private static string ClubCommandLabel(TimerActionStep? step) => step == null ? "None" :
        (step.Action == TimerAction.CustomButton ? "Custom button / " : "Command / ") + step.Value;

    private static string ClubShoutSchedule(ClubTimerPlan plan)
    {
        if (!plan.Repeats) return $"Once at {FormatTimerTime(plan.Opening)}.";
        var last = plan.Opening + (plan.Duration - 1) / plan.Interval * plan.Interval;
        var day = last >= 86400 ? " the next day" : "";
        return $"Every {FormatTimerTime(plan.Interval)} from {FormatTimerTime(plan.Opening)}. Last shout at {FormatTimerTime(last % 86400)}{day}.";
    }

    private static string ClubActionTime(ClubTimerPlan plan)
    {
        var day = plan.ActionTime > plan.Opening ? " the previous day" : "";
        return $"{FormatTimerTime(plan.ActionTime)}{day}";
    }

    private void DrawClubOpening(ClubTimerPlan plan)
    {
        ImGui.TextUnformatted($"Club opens at {FormatTimerTime(plan.Opening)}");
        if (BeginTimerFields("club_actions"))
        {
            TimerField("Minutes before opening");
            ImGui.SetNextItemWidth(ImGui.GetTextLineHeight() * 9);
            if (ImGui.InputInt("##lead_minutes", ref plan.LeadMinutes, 1, 5))
                plan.LeadMinutes = Math.Clamp(plan.LeadMinutes, 0, 1439);
            TimerField("Open table");
            ImGui.Checkbox("##open_table", ref plan.OpenTable);
            TimerField("Start Party Finder");
            ImGui.Checkbox("##start_pf", ref plan.StartPartyFinder);
            ImGui.EndTable();
        }
        ImGui.Spacing();
        ClubHint($"The opening timer starts at {ClubActionTime(plan)}. Set the lead time to 0 to start at opening. Shout times stay the same.");
        if (plan.OpenTable) ClubHint("An open table keeps its session. Closing the table stays manual.");
        if (plan.OpenTable && _showRestoreSessionButton)
            ImGui.TextWrapped("Restore or dismiss your previous session before opening.");
        if (plan.StartPartyFinder) ClubHint("Recruitment uses your Party Finder settings and leaves an active listing unchanged.");
        ImGui.Spacing();
        if (plan.OpenTable && plan.StartPartyFinder)
            ImGui.TextWrapped("The table opens first, then recruitment starts.");
        else if (!plan.OpenTable && !plan.StartPartyFinder)
            ImGui.TextWrapped("The opening timer will be created disabled with no actions.");
    }

    private void DrawClubReview(ClubTimerPlan plan)
    {
        var address = plan.Address.Trim();
        ImGui.TextWrapped(ClubHours(plan));
        ImGui.TextWrapped(address.Length == 0 ? "Any location" : address);
        ImGui.Spacing();
        ImGui.Separator();
        if (plan.SkipBetting) ImGui.TextDisabled("Betting preset skipped");
        else
        {
            DrawClubBettingSummary(plan);
            ImGui.TextWrapped(string.Join("   ·   ", plan.BetEntries.Select(entry =>
                $"{entry.Name} {entry.Amount:N0} Gil{(entry.Active ? "" : " (off)")}")));
        }
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.TextWrapped($"{plan.OpeningName} · {ClubActionTime(plan)} ({plan.LeadMinutes} min before opening)");
        ClubHint((plan.OpenTable, plan.StartPartyFinder) switch
        {
            (true, true) => "Open the table, then start Party Finder recruitment.",
            (true, false) => "Open the table.",
            (false, true) => "Start Party Finder recruitment.",
            _ => "Disabled. No opening actions selected."
        });
        ImGui.Spacing();
        ImGui.TextWrapped(plan.ShoutName);
        ImGui.TextWrapped(plan.Shout != null ? ClubCommandLabel(plan.Shout) : "Disabled. No shout command selected.");
        if (plan.Shout != null)
        {
            ClubHint(ClubShoutSchedule(plan));
            ClubHint("For the first shout, keep the main window, Messenger or the table open before opening time.");
        }
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted("Shared timer color");
        ImGui.SameLine();
        ImGui.ColorEdit4("##shared_color", ref plan.Color,
            ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.AlphaBar);
        ImGui.SameLine();
        if (BJBGui.Button("Randomize")) plan.Color = RandomTimerColor();
        ClubHint("Click the swatch to change both timers. You can edit each timer separately after creation.");
    }
}
