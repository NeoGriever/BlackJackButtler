using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using BlackJackButtler.Regex;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private void DrawAutomationSettings()
    {
        DrawAutomationToggle("Enable automation", ref _config.EnableAutomation, "master",
            enabled => Plugin.Instance.ResetAutoActionState(cancelCurrentGroup: !enabled));
        Highlight(Place.Automation);

        DrawAutomationToggle(
            "Message Reaction",
            ref _config.AutoRun,
            "message_reaction",
            enabled =>
            {
                _config.ShowAutoRunButton = true;
                if (enabled) _config.EnableAutomation = true;
                Plugin.Instance.ResetAutoActionState(cancelCurrentGroup: !enabled);
            },
            drawAfter: () =>
            {
                _tutorial.Mark(Tour.Reactions);
                if (BJBGui.Button("Create standard Automation Regex Entries"))
                    InsertRegularGameplayRegexEntries();
                _tutorial.Mark(Tour.AddReactions);
                Highlight(Place.Regex);
            }
        );

        DrawAutomationToggle(
            "Stop ready detection at party change",
            ref _config.StopReadyDetectionAtPartyChange,
            "stop_ready_at_party_change",
            _ => { }
        );
        ImGui.TextDisabled("A party or alliance size change requires a manual round start before ready votes can start a round again.");

        DrawAutomationToggle(
            "Dealer Draw",
            ref _config.AutoDealerDraw,
            "dealer_draw",
            enabled =>
            {
                _config.ShowAutoDealerDrawButton = true;
                if (enabled) _config.EnableAutomation = true;
            }
        );
        DrawAutomationToggle(
            "Player Draw",
            ref _config.AutoInitialDeal,
            "player_draw",
            enabled =>
            {
                _config.ShowAutoPlayerHandButton = true;
                if (enabled) _config.EnableAutomation = true;
            }
        );
        DrawAutomationToggle("Auto Activate Trading Players", ref _config.AutoActivateTradingPlayers, "auto_activate_trading_players", _ => { });
        _tutorial.Mark(Tour.Trading);
        DrawAutomationToggle(
            "Continue after",
            ref _config.AutoContinue,
            "auto_continue",
            enabled =>
            {
                _config.ShowAutoContinueButton = true;
                if (enabled) _config.EnableAutomation = true;
            },
            drawAfter: () =>
            {
                ImGui.SameLine();
                ImGui.SetNextItemWidth(100f);
                if (ImGui.InputFloat("##v3_auto_continue_delay", ref _config.AutoContinueDelay, 0f, 0f, "%.0f"))
                {
                    _config.AutoContinueDelay = Math.Clamp(MathF.Round(_config.AutoContinueDelay), 10f, 300f);
                    _save();
                }
                _tutorial.Mark(Tour.Delay);
                ImGui.SameLine();
                ImGui.TextUnformatted("Seconds");
            }
        );

        DrawAutoContinueMinimumPlayersSelector("v3_auto_continue_min_players");

        ImGui.Spacing();
        DrawCommandSelector("Command after Bet-Change", ref _config.AutoBetPostCommandName);
        _tutorial.Mark(Tour.BetCommands);
        DrawCommandSelector("Command on insufficient Bank", ref _config.InsufficientBetCommandName);

        ImGui.TextUnformatted("Command Speed");
        _tutorial.Mark(Tour.Speed);
        ImGui.SameLine(260f);
        ImGui.SetNextItemWidth(220f);
        if (BJBGui.SliderFloat("##v3_command_speed", ref _config.CommandSpeedMultiplier, 0.1f, 4f, "%.2fx"))
        {
            _config.CommandSpeedMultiplier = Math.Clamp((float)Math.Round(_config.CommandSpeedMultiplier / 0.05f) * 0.05f, 0.1f, 4f);
            _save();
        }
        ImGui.SameLine();
        if (BJBGui.SmallButton("Reset##v3_command_speed"))
        {
            _config.CommandSpeedMultiplier = 1f;
            _save();
        }

        ImGui.TextUnformatted("Recall Unlock");
        _tutorial.Mark(Tour.Recall);
        ImGui.SameLine(260f);
        ImGui.SetNextItemWidth(220f);
        if (BJBGui.SliderFloat("##v3_recall_unlock", ref _config.RecallUnlockSeconds, 1f, 60f, "%.0fs"))
        {
            _config.RecallUnlockSeconds = Math.Clamp(MathF.Round(_config.RecallUnlockSeconds), 1f, 60f);
            _save();
        }
        ImGui.SameLine();
        if (BJBGui.SmallButton("Reset##v3_recall_unlock"))
        {
            _config.RecallUnlockSeconds = 20f;
            _save();
        }

        DrawPlayerSoundSettings();
    }

    private void DrawAutomationToggle(string label, ref bool value, string id, Action<bool> changed, Action? drawAfter = null)
    {
        if (BJBOnOffSwitch.Draw(id, ref value))
        {
            changed(value);
            _save();
        }
        ImGui.SameLine();
        ImGui.TextUnformatted(label);
        _tutorial.Mark(id switch
        {
            "stop_ready_at_party_change" => Tour.ReadyChange,
            "dealer_draw" => Tour.DealerDraw,
            "player_draw" => Tour.PlayerDraw,
            _ => null
        });
        switch (id)
        {
            case "message_reaction": Highlight(Place.Reaction); break;
            case "dealer_draw": Highlight(Place.DealerDraw); break;
            case "player_draw": Highlight(Place.Hands); break;
            case "auto_continue": Highlight(Place.Continue); break;
        }
        drawAfter?.Invoke();
    }

    private void InsertRegularGameplayRegexEntries(bool repair = false)
    {
        var entries = new[]
        {
            CreateGameplayRegex("Draw", true, RegexChatSource.Party, RegexAction.WantHit, "^hit\\!*$", "^hit me\\!*$", "^h\\!*$"),
            CreateGameplayRegex("Stand", true, RegexChatSource.Party, RegexAction.WantStand, "^stand\\!*$", "^stando\\!*$", "^standy\\!*$", "^stay\\!*$", "^s\\!*$"),
            CreateGameplayRegex("Double Down", true, RegexChatSource.Party, RegexAction.WantDD, "^dd\\!*$", "^double down\\!*$"),
            CreateGameplayRegex("Triple Down", true, RegexChatSource.Party, RegexAction.AutoTripleDown, "^td$", "^triple down$"),
            CreateGameplayRegex("Split", true, RegexChatSource.Party, RegexAction.WantSplit, "^split\\!*$"),
            CreateGameplayRegex("Ready", false, RegexChatSource.Party | RegexChatSource.Tell | RegexChatSource.Say, RegexAction.NextRound, "^ready\\!*$", "^i\\'m ready\\!*$", "^r\\!*$"),
            CreateGameplayRegex("Set Bet", false, RegexChatSource.Party | RegexChatSource.Tell, RegexAction.SetBet, "^bet\\s+((?:\\d[\\d.,]*\\s*[km]?)|max|all|full|min)$"),
            CreateGameplayRegex("Bank Tell", false, RegexChatSource.Party | RegexChatSource.Tell | RegexChatSource.Say, RegexAction.BankTell, "^bank\\?*$", "^what\\'*s my bank\\?*$", "^what is my bank\\?*$"),
            CreateGameplayRegex("Withdraw", false, RegexChatSource.Party, RegexAction.Withdraw, "^withdraw\\s+((?:\\d[\\d.,]*\\s*[km]?)|all|everything)$"),
        };

        var changed = false;
        foreach (var entry in entries)
        {
            var existing = _config.UserRegexes.FirstOrDefault(r => r.Name.Equals(entry.Name, StringComparison.OrdinalIgnoreCase));
            if (repair && existing == null)
                existing = _config.UserRegexes.FirstOrDefault(r => r.Action == entry.Action && r.Mode == entry.Mode);
            if (existing != null)
            {
                if (!repair || !entry.Enabled) continue;
                if (existing.Action != entry.Action || existing.Mode != entry.Mode ||
                    !existing.Patterns.Any(p => !string.IsNullOrWhiteSpace(p)))
                {
                    existing.Action = entry.Action;
                    existing.Mode = entry.Mode;
                    existing.Patterns = entry.Patterns;
                    changed = true;
                }
                if (!existing.Enabled || !existing.Sources.HasFlag(entry.Sources))
                {
                    existing.Enabled = true;
                    existing.Sources |= entry.Sources;
                    changed = true;
                }
                continue;
            }
            _config.UserRegexes.Add(entry);
            changed = true;
        }

        if (!changed) return;
        RegexEngine.InvalidateCache();
        _save();
    }

    private static UserRegexEntry CreateGameplayRegex(string name, bool enabled, RegexChatSource sources, RegexAction action, params string[] patterns)
        => new()
        {
            Name = name,
            Enabled = enabled,
            CaseSensitive = false,
            Sources = sources,
            Mode = RegexEntryMode.Trigger,
            Action = action,
            Patterns = new List<string>(patterns),
        };
}
