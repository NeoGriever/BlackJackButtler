using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawRulesSettings()
    {
        SettingsSection("Dealing Behavior", Tour.DealOrder, () =>
        {
            DrawDealingOrderSelector("v3_dealing_order");
            DrawSettingsToggle("Player Self Rolling", "self_rolling", ref _config.PlayerRollingForThemselves);
            _tutorial.Mark(Tour.SelfRoll);
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("Players roll their own required cards with /dice 13, /dice alliance 13, or the native /random command.\nDealer rolls are unchanged.");
            DrawSettingsToggle("Hide Card Suits", "hide_suits", ref _config.HideCardSuits);
            _tutorial.Mark(Tour.SuitsHidden);
        });

        SettingsSection("Dealer Rules", Tour.Stand, () =>
        {
            ImGui.TextUnformatted("Dealer stands on");
            _tutorial.Mark(Tour.Stand);
            Highlight(Place.Stand);
            ImGui.SameLine(260f);
            ImGui.SetNextItemWidth(90f);
            if (BJBGui.InputInt("##v3_dealer_draws_until", ref _config.DealerDrawsUntil, 1, defaultValue: 17))
            {
                _config.DealerDrawsUntil = Math.Clamp(_config.DealerDrawsUntil, 2, 21);
                _save();
            }
            ImGui.SameLine();
            DrawRuleActionButton("Soft", "soft", ref _config.DealerSoftRule);
        });

        SettingsSection("Game Settings", Tour.WinRate, DrawGameRules);
    }

    private void DrawGameRules()
    {
        SettingsSection("Win", Tour.WinRate, () =>
            MultiplierInput("Payout", ref _config.MultiplierNormalWin, 1f, "v3_win"));

        SettingsSection("BlackJack", Tour.Priority, DrawBlackjackRules);

        SettingsSection("Charlie", Tour.Charlie, () =>
        {
            DrawSettingsToggle("Enabled", "charlie", ref _config.EnableCharlie);
            Highlight(Place.Charlie);
            DrawSettingsToggle("Instant win", "charlie_instant", ref _config.CharlieInstantWin);
            DrawRuleInteger("Cards", "charlie_cards", ref _config.CharlieCardCount, 3, 9, 5);
            Highlight(Place.Cards);
            MultiplierInput("Payout", ref _config.MultiplierCharlieWin, 1.5f, "v3_charlie_payout");
        });

        SettingsSection("Split", Tour.Split, () =>
        {
            DrawSettingsToggle("Enabled", "split", ref _config.EnableSplit);
            DrawSettingsToggle("Identical Split only", "identical_split", ref _config.IdenticalSplitOnly);
            DrawRuleInteger("Max Hands", "max_hands", ref _config.MaxHandsPerPlayer, 2, 10, 3);
            MultiplierInput("Payout", ref _config.MultiplierSplitWin, 1f, "v3_split_payout");
        });

        SettingsSection("Double Down", Tour.Double, () =>
        {
            DrawSettingsToggle("Enabled", "double_down", ref _config.EnableDoubleDown);
            DrawSettingsToggle("Allow DD after Split", "double_after_split", ref _config.AllowDoubleDownAfterSplit);
            DrawSettingsToggle("Refund DD on Push", "refund_double_down", ref _config.RefundFullDoubleDownOnPush);
            MultiplierInput("Payout", ref _config.MultiplierDoubleDownWin, 1f, "v3_dd_payout");
        });

        SettingsSection("Triple Down", Tour.Triple, () =>
        {
            DrawSettingsToggle("Enabled", "triple_down", ref _config.EnableTripleDown);
            DrawTripleDownStateRepairNotice();
            DrawTripleDownPointsLimit();
            DrawSettingsToggle("Allow TD after Split", "triple_after_split", ref _config.AllowTripleDownAfterSplit);
            DrawSettingsToggle("Refund TD on Push", "refund_triple_down", ref _config.RefundFullTripleDownOnPush);
            MultiplierInput("Payout", ref _config.MultiplierTripleDownWin, 1f, "v3_td_payout");
        });

        SettingsSection("Result", Tour.ShortResults, () =>
        {
            DrawSettingsToggle("Short Result Messages", "short_results", ref _config.SmallResult);
            SettingsSection("Short-Result configuration##short_result_configuration", DrawShortResultEditor);
        });
    }

    private void DrawBlackjackRules()
    {
        var tie = (int)_config.BlackjackTieRule;
        ImGui.TextUnformatted("BlackJack Priority");
        _tutorial.Mark(Tour.Priority);
        ImGui.SameLine(260f);
        DrawEnumButtons(
            "bj_tie_v3",
            ref tie,
            new[] { "Push", "Player", "Dealer", "Regular" },
            idx =>
            {
                _config.BlackjackTieRule = (BlackjackTieRule)idx;
                _save();
            }
        );

        SettingsSection("Natural", Tour.Natural, () =>
            MultiplierInput("Payout", ref _config.MultiplierBlackjackWin, 1.5f, "v3_natbj"));

        SettingsSection("Dirty", () =>
        {
            DrawSettingsToggle("Enabled", "dirty", ref _config.EnableDirtyBlackjack);
            MultiplierInput("Payout", ref _config.MultiplierDirtyBlackjackWin, 1f, "v3_dirtybj");
        });
    }

    private void DrawTripleDownPointsLimit()
    {
        ImGui.TextUnformatted("Allow TD only with");
        ImGui.SameLine(260f);
        if (BJBOnOffSwitch.Draw("v3_triple_down_point_limit", ref _config.LimitTripleDownToMaxPoints)) _save();
        ImGui.SameLine();
        ImGui.SetNextItemWidth(90f);
        if (BJBGui.InputInt("##v3_triple_down_max_points", ref _config.TripleDownMaxPoints, 1, defaultValue: 10))
        {
            _config.TripleDownMaxPoints = Math.Clamp(_config.TripleDownMaxPoints, 2, 21);
            _save();
        }
        ImGui.SameLine();
        ImGui.TextUnformatted("Points or less");
    }

    private void DrawDealingOrderSelector(string id, float labelColumn = 260f)
    {
        ImGui.TextUnformatted("Dealing order");
        _tutorial.Mark(Tour.DealOrder);
        ImGui.SameLine(labelColumn);
        var individual = !_config.FirstDealThenPlay;
        if (BJBOnOffSwitch.Draw(id, ref individual, "Individual", "Party", 68f))
        {
            _config.FirstDealThenPlay = !individual;
            _save();
        }
    }

    private void DrawSettingsToggle(string label, string id, ref bool value, float labelColumn = 260f)
    {
        ImGui.TextUnformatted(label);
        ImGui.SameLine(labelColumn);
        if (BJBOnOffSwitch.Draw($"v3_{id}", ref value)) _save();
    }

    private void DrawRuleActionButton(string label, string id, ref bool value)
    {
        var wasActive = value;
        if (wasActive)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, ThemeButtonColor("SwitchSelected", new Vector4(1f, .5f, 0f, 1f)));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, ThemeButtonColor("SwitchSelectedHovered", new Vector4(1f, .6f, .1f, 1f)));
            ImGui.PushStyleColor(ImGuiCol.Text, ThemeButtonColor("SwitchSelectedText", Vector4.Zero));
        }
        var clicked = wasActive ? ImGui.Button($"{label}##v3_rule_{id}") : BJBGui.Button($"{label}##v3_rule_{id}");
        if (wasActive) ImGui.PopStyleColor(3);
        if (clicked)
        {
            value = !value;
            _save();
        }
    }

    private void DrawRuleInteger(string label, string id, ref int value, int min, int max, int defaultValue)
    {
        ImGui.TextUnformatted(label);
        ImGui.SameLine(260f);
        ImGui.SetNextItemWidth(90f);
        if (BJBGui.InputInt($"##v3_rule_{id}", ref value, 1, defaultValue: defaultValue))
        {
            value = Math.Clamp(value, min, max);
            _save();
        }
    }
}
