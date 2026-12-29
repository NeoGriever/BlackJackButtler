using System;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Newtonsoft.Json.Linq;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private enum Day { Welcome, Layout, Automation, Dealer, Bets, Messages, Venue, Finish }
    private enum Place { Menu, Level, Automation, Hands, DealerDraw, Reaction, Continue, Regex, Stand, Charlie, Cards, Bets, Style, Venue, Save }
    private Day _day;
    private Place? _where;
    private Page? _revealedPage;
    private double _highlightUntil;
    private bool _german, _detached, _saveSetup = true, _venue, _quick;
    private uint _dayId;
    private int _dock, _range;
    private string? _example;
    private MenuStyleMode _menu;
    private UserLevel _level;
    private bool _automation, _hands, _dealerDraw, _reaction, _continue, _soft, _charlie;
    private int _stand, _cards;
    private string T(string en, string de) => _german ? de : en;

    private void LaunchSetup()
    {
        _config.Tutorial.FirstDayPending = true;
        _german = _detached = _venue = false;
        _saveSetup = true;
        _dock = 0;
        _day = Day.Welcome;
        _where = null;
        _save();
    }

    private void EnterDay(Day day)
    {
        _day = day;
        _menu = _config.MenuStyle;
        _level = _config.CurrentLevel;
        _hands = _config.AutoInitialDeal;
        _dealerDraw = _config.AutoDealerDraw;
        _reaction = _config.AutoRun;
        _continue = _config.AutoContinue;
        _automation = _config.EnableAutomation && (_hands || _dealerDraw || _reaction || _continue);
        _soft = _config.DealerSoftRule;
        _stand = _config.DealerDrawsUntil;
        _charlie = _config.EnableCharlie;
        _cards = _config.CharlieCardCount;
        _range = Array.FindIndex(Ranges, r => _config.DefaultBettingPreset.Entries
            .Where(e => e.Active).Select(e => (e.Kind, e.Amount)).SequenceEqual(RangeEntries(r).Select(e => (e.Kind, e.Amount))));
        if (day == Day.Messages && (_config.PresetsMigrated || _config.Presets.Count == 0)) CreateMissingDefaultPresets();
        _quick = _config.ActivePresetName == QuickPlayPresetName;
        _example = null;
    }

    private static readonly (long Max, long Vip)[] Ranges = [(500000,0), (1000000,0), (500000,1000000), (1000000,2000000)];
    private static System.Collections.Generic.List<BetLimitEntry> RangeEntries((long Max, long Vip) range)
    {
        System.Collections.Generic.List<BetLimitEntry> entries =
        [
            new() { Active = true, Kind = BetLimitEntryKind.MinBet, Name = "Min", Amount = 50000 },
            new() { Active = true, Kind = BetLimitEntryKind.Normal, Name = "Max", Amount = range.Max }
        ];
        if (range.Vip > 0) entries.Add(new() { Active = true, Kind = BetLimitEntryKind.Vip, Name = "VIP", VipLevel = 1, Amount = range.Vip });
        return entries;
    }

    private void Advance(bool skip)
    {
        if (!skip) switch (_day)
        {
            case Day.Layout:
                _isSidebarVisible = true;
                _config.MenuStyle = _menu;
                _config.CurrentLevel = _level;
                _topTabsForceReselect = true;
                break;
            case Day.Automation:
                _config.EnableAutomation = _automation;
                _config.AutoInitialDeal = _automation && _hands;
                _config.AutoDealerDraw = _automation && _dealerDraw;
                _config.AutoRun = _automation && _reaction;
                _config.AutoContinue = _automation && _continue;
                if (_automation)
                {
                    _config.ShowAutoContinueButton = _config.ShowAutoDealerDrawButton =
                        _config.ShowAutoPlayerHandButton = _config.ShowAutoRunButton = true;
                    InsertRegularGameplayRegexEntries(repair: true);
                }
                Plugin.Instance.ResetAutoActionState(cancelCurrentGroup: !_config.AutoRun);
                break;
            case Day.Dealer:
                _config.DealerSoftRule = _soft;
                _config.DealerDrawsUntil = _stand;
                _config.EnableCharlie = _charlie;
                _config.CharlieCardCount = _cards;
                break;
            case Day.Bets when _range >= 0:
                _config.DefaultBettingPreset.Entries = RangeEntries(Ranges[_range]);
                BettingLimits.Select(_config, BettingLimits.Effective(_config));
                break;
            case Day.Messages:
                var style = _quick ? QuickPlayPresetName : FastMessagePresetName;
                var preset = _config.Presets.FirstOrDefault(p => p.Name == style) ?? NewStyle(style);
                ApplyPreset(preset);
                if (_config.EnableAutomation && _config.AutoRun) InsertRegularGameplayRegexEntries(repair: true);
                break;
            case Day.Venue when _venue: OpenClubAssistant(); break;
            case Day.Finish when _saveSetup: SaveGeneralSetup(); break;
        }
        if (_day == Day.Finish) _config.Tutorial.FirstDayPending = false;
        else EnterDay(_day + 1);
        _save();
    }

    private void SaveGeneralSetup()
    {
        const string name = "General Setup";
        var entry = _config.Presets.FirstOrDefault(p => p.Name == name);
        if (entry == null)
        {
            entry = new PresetEntry { Name = name, PresetId = Guid.NewGuid().ToString("N"), SortOrder = _config.Presets.Count };
            _config.Presets.Add(entry);
        }
        entry.CommandsCheckboxMigrated = entry.SettingsCategoryMigrated = entry.MessagesCategoryMigrated = true;
        entry.ApplySettingsAutomation = entry.ApplySettingsRules = entry.ApplySettingsGeneral = true;
        entry.ApplyStandardCommands = entry.ApplyOwnButtons = entry.ApplyRegexes = true;
        entry.ApplyMessagesDefault = entry.ApplyMessagesCustom = true;
        entry.ApplySettingsBetting = entry.ApplySettingsSystem = entry.ApplySettingsVisual = entry.ApplyDrawLogic = false;
        entry.ApplySettingsTimeDelay = entry.ApplySettingsMessageSettings = false;
        entry.SnapshotJson = new JObject { ["SetupLimits"] = JArray.FromObject(_config.DefaultBettingPreset.Entries) }.ToString();
        UpdatePresetSnapshot(entry);
        PresetStorage.Save(_config.Presets);
    }

    private void Where(Place place)
    {
        ImGui.SameLine(ImGui.GetWindowContentRegionMax().X - ImGui.CalcTextSize("Where?").X - 2 * ImGui.GetStyle().FramePadding.X);
        if (ImGui.SmallButton($"Where?##{place}")) Locate(place);
    }

    private void Locate(Place place)
    {
        _where = place;
        _highlightUntil = 0;
        _page = place switch { Place.Style or Place.Save => Page.Presets, Place.Venue => Page.Timers, _ => Page.Settings };
        _revealedPage = _page;
        _customEditMode = false;
        _topTabsForceReselect = true;
    }

    private bool Seeking(Place place) => _where == place && _highlightUntil == 0;
    private int WhereTab => _highlightUntil != 0 ? -1 : _where switch
    {
        Place.Menu or Place.Level => 0,
        Place.Stand or Place.Charlie or Place.Cards => 2,
        Place.Bets => 3,
        Place.Automation or Place.Hands or Place.DealerDraw or Place.Reaction or Place.Continue or Place.Regex => 1,
        _ => -1
    };

    private void Highlight(Place place)
    {
        if (_where != place) return;
        if (_highlightUntil == 0)
        {
            ImGui.SetScrollHereY(.5f);
            _highlightUntil = ImGui.GetTime() + 3;
        }
        if (ImGui.GetTime() >= _highlightUntil) { _where = null; return; }
        ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin() - new Vector2(2), ImGui.GetItemRectMax() + new Vector2(2),
            0xff42caff, 3f, ImDrawFlags.None, 2f);
    }

    private Vector2 DockPosition(Vector2 size, float gap)
    {
        var view = ImGui.GetWindowViewport();
        var min = view.WorkPos;
        var max = min + view.WorkSize - size;
        var pos = ImGui.GetWindowPos();
        var main = ImGui.GetWindowSize();
        var center = pos + (main - size) / 2;
        Span<Vector2> candidates = [
            new(pos.X + main.X + gap, Math.Clamp(pos.Y, min.Y, max.Y)),
            new(pos.X - size.X - gap, Math.Clamp(pos.Y, min.Y, max.Y)),
            new(center.X, pos.Y - size.Y - gap), new(center.X, pos.Y + main.Y + gap)];
        var ctx = ImGui.GetCurrentContext();
        for (int i = -1; i < candidates.Length; i++)
        {
            var index = i < 0 ? _dock : i;
            var p = candidates[index];
            if (p != Vector2.Clamp(p, min, max)) continue;
            bool blocked = false;
            for (int j = 0; j < ctx.Windows.Size; j++)
            {
                var w = ctx.Windows[j];
                if (w == ctx.CurrentWindow || w.ID == _dayId || w.Hidden || !(w.Active || w.WasActive)
                    || (w.Flags & (ImGuiWindowFlags.ChildWindow | ImGuiWindowFlags.Tooltip | ImGuiWindowFlags.NoInputs)) != 0) continue;
                if (w.Pos.X < p.X + size.X && w.Pos.Y < p.Y + size.Y && w.Pos.X + w.Size.X > p.X && w.Pos.Y + w.Size.Y > p.Y)
                { blocked = true; break; }
            }
            if (!blocked) { _dock = index; return p; }
        }
        return Vector2.Clamp(center, min, max);
    }

    private void DrawFirstDay()
    {
        if (_revealedPage != _page) _revealedPage = null;
        bool open = _config.Tutorial.FirstDayPending;
        if (!open) return;
        var line = ImGui.GetTextLineHeight();
        var size = Vector2.Min(new Vector2(32, 24) * line, ImGui.GetWindowViewport().WorkSize * .97f);
        var moving = ImGui.GetCurrentContext().MovingWindow;
        if (!moving.IsNull && moving.ID == _dayId && ImGui.IsMouseDragging(ImGuiMouseButton.Left)) _detached = true;
        if (!_detached)
        {
            ImGui.SetNextWindowViewport(ImGui.GetWindowViewport().ID);
            ImGui.SetNextWindowPos(DockPosition(size, line * .5f));
        }
        ImGui.SetNextWindowSize(size);
        ImGui.PushStyleColor(ImGuiCol.WindowBg, ImGui.GetStyle().Colors[(int)ImGuiCol.PopupBg]);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(line));
        if (ImGui.Begin("BJB First Day", ref open, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoCollapse))
        {
            _dayId = ImGui.GetCurrentContext().CurrentWindow.ID;
            ImGui.TextUnformatted($"{(int)_day + 1} / 8");
            ImGui.SameLine(ImGui.GetWindowContentRegionMax().X - ImGui.CalcTextSize("EN/DE").X - 2 * ImGui.GetStyle().FramePadding.X);
            if (ImGui.SmallButton("EN/DE")) _german = !_german;
            ImGui.Separator();
            if (ImGui.BeginChild($"##day{_day}", new Vector2(0, -ImGui.GetFrameHeightWithSpacing() - 6)))
                DrawStep();
            ImGui.EndChild();
            ImGui.Separator();
            ImGui.BeginDisabled(_day == Day.Welcome);
            bool back = ImGui.Button(T("Previous", "Zurück"));
            ImGui.EndDisabled();
            ImGui.SameLine();
            bool skip = ImGui.Button(T("Skip", "Überspringen"));
            var next = _day == Day.Finish ? T("Finish", "Fertig") : T("Next step", "Weiter");
            ImGui.SameLine(ImGui.GetWindowContentRegionMax().X - ImGui.CalcTextSize(next).X - 2 * ImGui.GetStyle().FramePadding.X);
            if (ImGui.Button(next) || skip) Advance(skip);
            else if (back) EnterDay(_day - 1);
        }
        ImGui.End();
        ImGui.PopStyleVar();
        ImGui.PopStyleColor();
        if (!open) { _config.Tutorial.FirstDayPending = false; _save(); }
    }

    private void Question(string en, string de, Place place)
    {
        ImGui.Spacing();
        ImGui.TextUnformatted(T(en, de));
        Where(place);
    }

    private void Choice(ref bool value)
    {
        if (ImGui.RadioButton(T("Yes", "Ja"), value)) value = true;
        ImGui.SameLine();
        if (ImGui.RadioButton(T("No", "Nein"), !value)) value = false;
    }

    private void DrawStep()
    {
        void Explain(string en, string de)
        {
            ImGui.Spacing();
            ImGui.TextWrapped(T(en, de));
            ImGui.Spacing();
        }
        switch (_day)
        {
            case Day.Welcome:
                Explain("Welcome to your first day as a blackjack dealer! Thanks for using BJB.",
                    "Willkommen zu deinem ersten Tag als Blackjack-Dealer! Danke, dass du BJB nutzt.");
                Explain("Let's set up your table together. We'll start with the menu, then walk through dealing, bets and chat. You can keep the defaults and explore the other settings whenever you're ready.",
                    "Wir richten gemeinsam deinen Tisch ein. Nach dem Menü geht es um das Austeilen, die Einsätze und den Chat. Du kannst die Vorgaben behalten und später in Ruhe alle Einstellungen entdecken.");
                if (ImGui.BeginTable("##firstDayControls", 2, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.NoSavedSettings))
                {
                    ImGui.TableSetupColumn("Button", ImGuiTableColumnFlags.WidthFixed);
                    ImGui.TableSetupColumn("Description", ImGuiTableColumnFlags.WidthStretch);
                    void GuideRow(string label, string description)
                    {
                        ImGui.TableNextRow();
                        ImGui.TableNextColumn();
                        ImGui.TextUnformatted(label);
                        ImGui.TableNextColumn();
                        ImGui.TextWrapped(description);
                    }

                    GuideRow(T("Next step", "Weiter"), T("Applies your choices and takes you to the next step.",
                        "Übernimmt deine Auswahl und führt dich zum nächsten Schritt."));
                    GuideRow(T("Skip", "Überspringen"), T("Moves to the next step without changing the current settings.",
                        "Führt dich zum nächsten Schritt, ohne die aktuellen Einstellungen zu ändern."));
                    GuideRow("Where?", T("Shows you where to find the setting in BJB.",
                        "Zeigt dir, wo du die Einstellung in BJB findest."));
                    ImGui.EndTable();
                }
                break;
            case Day.Layout:
                Question("Where should the menu appear?", "Wo möchtest du das Menü?", Place.Menu);
                if (ImGui.RadioButton(T("Left", "Links"), _menu == MenuStyleMode.Sidebar)) _menu = MenuStyleMode.Sidebar;
                ImGui.SameLine();
                if (ImGui.RadioButton("Popout", _menu == MenuStyleMode.BurgerMenu)) _menu = MenuStyleMode.BurgerMenu;
                ImGui.SameLine();
                if (ImGui.RadioButton(T("Tabs (default)", "Tabs (Standard)"), _menu == MenuStyleMode.TopTabs)) _menu = MenuStyleMode.TopTabs;
                Question("How many options do you want?", "Wie viele Optionen möchtest du?", Place.Level);
                if (ImGui.RadioButton(T("Just the essentials", "Nur das Nötigste"), _level == UserLevel.Beginner)) _level = UserLevel.Beginner;
                if (ImGui.RadioButton(T("Advanced settings", "Erweiterte Einstellungen"), _level == UserLevel.Advanced)) _level = UserLevel.Advanced;
                if (ImGui.RadioButton(T("Show me everything", "Gib mir alles"), _level == UserLevel.Dev)) _level = UserLevel.Dev;
                Explain("Change this later under Settings > Main > User Level.", "Das kannst du unter Settings > Main > User Level ändern.");
                break;
            case Day.Automation:
                Question("Set up automation?", "Automation einrichten?", Place.Automation);
                var before = _automation;
                Choice(ref _automation);
                if (!_automation) break;
                if (!before) { _hands = _dealerDraw = _reaction = true; _continue = false; }
                ImGui.Checkbox(T("APH   Deal player hands", "APH   Spielerhände austeilen"), ref _hands); Where(Place.Hands);
                ImGui.Checkbox(T("ADD   Draw for the dealer", "ADD   Für den Dealer ziehen"), ref _dealerDraw); Where(Place.DealerDraw);
                ImGui.Checkbox(T("AR   React to chat", "AR   Auf Chat reagieren"), ref _reaction); Where(Place.Reaction);
                ImGui.Checkbox(T("AC   Start the next round", "AC   Nächste Runde starten"), ref _continue); Where(Place.Continue);
                Question("Chat patterns (regex)", "Chatmuster (Regex)", Place.Regex);
                Explain("BJB checks for missing chat patterns and enables the standard player actions like hit and stand.",
                    "BJB ergänzt fehlende Chatmuster und aktiviert die üblichen Spieleraktionen wie Hit und Stand.");
                break;
            case Day.Dealer:
                Question("Dealer stands on", "Dealer bleibt stehen bei", Place.Stand);
                if (ImGui.RadioButton("Soft", _soft)) _soft = true;
                ImGui.SameLine();
                if (ImGui.RadioButton("Hard", !_soft)) _soft = false;
                ImGui.SameLine();
                ImGui.SetNextItemWidth(130);
                if (ImGui.InputInt("##stand", ref _stand)) _stand = Math.Clamp(_stand, 2, 21);
                Explain("A soft hand counts an ace as 11. Hard draws another card on a soft total at the chosen limit.",
                    "Bei Soft zählt ein Ass als 11. Mit Hard zieht der Dealer bei einem weichen Blatt am gewählten Grenzwert noch eine Karte.");
                ImGui.Checkbox(T("Enable Charlie", "Charlie aktivieren"), ref _charlie); Where(Place.Charlie);
                Explain("A player wins by reaching the card count without going over 21.", "Wer die Kartenzahl erreicht, ohne 21 zu überschreiten, gewinnt.");
                ImGui.SetNextItemWidth(130);
                if (ImGui.InputInt(T("Cards", "Karten"), ref _cards)) _cards = Math.Clamp(_cards, 3, 9);
                Where(Place.Cards);
                break;
            case Day.Bets:
                Question("Default bet limits", "Standard-Einsatzgrenzen", Place.Bets);
                Explain("These limits apply when no venue limits are active.", "Diese Grenzen gelten, wenn keine Venue-Grenzen aktiv sind.");
                for (int i = 0; i < Ranges.Length; i++)
                {
                    var max = i % 2 == 0 ? "500k" : "1m";
                    var vip = i < 2 ? T("no VIP", "ohne VIP") : i == 2 ? "VIP 1m" : "VIP 2m";
                    if (ImGui.RadioButton($"50k - {max}, {vip}", _range == i)) _range = i;
                }
                if (ImGui.RadioButton(T("Custom", "Eigene Grenzen"), _range < 0)) { _range = -1; Locate(Place.Bets); }
                Explain("Custom opens Settings > Bet. Edit Default there directly.", "Eigene Grenzen öffnet Settings > Bet. Bearbeite dort direkt den Eintrag Default.");
                break;
            case Day.Messages:
                Question("Chat style", "Nachrichtenstil", Place.Style);
                if (ImGui.RadioButton(FastMessagePresetName, !_quick)) { _quick = false; _example = null; }
                ImGui.SameLine();
                if (ImGui.RadioButton("Quick Play", _quick)) { _quick = true; _example = null; }
                Explain("Next step replaces commands, custom buttons, messages and regexes. Skip to keep your own.",
                    "Weiter ersetzt Befehle, eigene Buttons, Nachrichten und Regexes. Überspringe diesen Schritt, um deine zu behalten.");
                var name = _quick ? QuickPlayPresetName : FastMessagePresetName;
                _example ??= BuildPresetStackPreview([_config.Presets.FirstOrDefault(p => p.Name == name) ?? NewStyle(name)]);
                ImGui.Separator();
                ImGui.PushTextWrapPos(0);
                ImGui.TextUnformatted(_example);
                ImGui.PopTextWrapPos();
                break;
            case Day.Venue:
                Question("Open the Club Assistant?", "Venue-Assistent öffnen?", Place.Venue);
                Explain("If you deal at a regular venue, the Club Assistant under Timers can plan your shifts. Set opening times, optional bet limits, recurring announcements and actions for opening the table.",
                    "Wenn du regelmäßig in einer Venue dealst, hilft dir der Club Assistant unter Timers bei der Schichtplanung. Lege Öffnungszeiten, optionale Einsatzgrenzen, wiederkehrende Ansagen und Aktionen zum Tischstart fest.");
                Explain("Yes opens a separate window on the next step. Review the plan before you create any timers.",
                    "Ja öffnet im nächsten Schritt ein eigenes Fenster. Du prüfst den Plan, bevor du die Timer erstellst.");
                Choice(ref _venue);
                break;
            case Day.Finish:
                Question("Save as General Setup?", "Als General Setup speichern?", Place.Save);
                Explain("Keep a copy of your layout, automation, rules, default limits and chat setup under Presets. Your changes are already active.",
                    "Speichere Menü, Automation, Regeln, Standardgrenzen und Chat unter Presets. Deine Änderungen sind bereits aktiv.");
                if (HasPreset("General Setup")) Explain("This replaces the existing General Setup.", "Das vorhandene General Setup wird ersetzt.");
                Choice(ref _saveSetup);
                break;
        }
    }
}
