using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.IO;
using System.Text;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private int _clipHoursMode = -1;
    private string? _selectedReportPath;
    private bool _startTimeEdited;
    private DateTime _lastReportWrite = DateTime.MinValue;
    private long _editStartBankValue;
    private bool _confirmEraseNormalStatsLog;
    private long _customTipValue = 100000;
    private string? _selectedUserStatisticsPath;
    private bool _editingTips;
    private bool _focusTipsInput;
    private string _tipsInput = string.Empty;
    private PieAmountOption[] StatisticsRingOptions()
    {
        var configured = GetMoneyRingOptions();
        return configured.Length > 0 ? configured : new[]
        {
            new PieAmountOption(1_000, "1k"), new PieAmountOption(5_000, "5k"),
            new PieAmountOption(10_000, "10k"), new PieAmountOption(50_000, "50k"),
            new PieAmountOption(100_000, "100k"), new PieAmountOption(250_000, "250k"),
            new PieAmountOption(500_000, "500k"), new PieAmountOption(1_000_000, "1m"),
        };
    }
    private bool DrawStatisticsRing(string id, ref long value)
    {
        ImGui.SameLine();
        var selected = _moneyRing.Draw("stats_" + id, StatisticsRingOptions());
        if (selected == null) return false;
        value = Math.Max(0, selected.Value.ApplyTo(value));
        return true;
    }


    private void DrawStatsPage()
    {
        if (_clipHoursMode < 0)
            _clipHoursMode = _config.ClipHoursMode;

        if (ImGui.BeginTabBar("##stats_tabs"))
        {
            if (ImGui.BeginTabItem("Stats"))
            {
                DrawStatsTab();
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem("Round Log"))
            {
                DrawRoundLogTab();
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem("Round History"))
            {
                DrawRoundLogPage();
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem("User Statistics"))
            {
                DrawUserStatisticsTab();
                ImGui.EndTabItem();
            }
            ImGui.EndTabBar();
        }
    }

    private void StartBankStatistics()
    {
        StatsManager.StartSession();
        _selectedReportPath = null;
        _startTimeEdited = false;
    }

    private void DrawStatsTab()
    {
        ImGui.Spacing();

        var reports = StatsReportArchive.Files;
        if (reports.Count > 0)
        {
            var preview = _selectedReportPath == null ? "Current statistics" : Path.GetFileName(_selectedReportPath);
            ImGui.SetNextItemWidth(310f);
            if (ImGui.BeginCombo("##statistics_reports", preview))
            {
                if (ImGui.Selectable("Current statistics", _selectedReportPath == null)) _selectedReportPath = null;
                foreach (var path in reports)
                    if (ImGui.Selectable(Path.GetFileName(path), path == _selectedReportPath)) _selectedReportPath = path;
                ImGui.EndCombo();
            }
            if (_selectedReportPath != null && File.Exists(_selectedReportPath))
            {
                DrawStatisticsReportLines(File.ReadAllLines(_selectedReportPath)
                    .Select(line => (text: line, color: (Vector4?)null)).ToArray());
            }
        }
        var olderSelection = _selectedReportPath != null &&
            !Path.GetFileName(_selectedReportPath).StartsWith(DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), StringComparison.Ordinal);
        if (!StatsManager.IsRunning && (StatsManager.StartTime != null || olderSelection) && BJBGui.Button("Clear Statistics"))
        {
            StatsManager.Clear();
            _selectedReportPath = null;
            _startTimeEdited = false;
            SaveSessionFromUI();
        }
        if (olderSelection) ImGui.TextDisabled("Clear Statistics before starting a new session.");
        ImGui.BeginDisabled(StatsManager.IsRunning || olderSelection);
        if (BJBGui.Button("Start Bank"))
        {
            StartBankStatistics();
            SaveSessionFromUI();
        }
        ImGui.EndDisabled();

        ImGui.SameLine();

        ImGui.BeginDisabled(!StatsManager.IsRunning);
        if (BJBGui.Button("End Bank"))
        {
            StatsManager.StopSession();
            SaveSessionFromUI();
        }
        ImGui.EndDisabled();

        DrawStartStatisticsToggle();

        if (StatsManager.StartTime != null)
        {
            ImGui.TextUnformatted($"Start Bank:      {StatsManager.StartBank:N0}");
            ImGui.SameLine();
            ImGui.PushFont(UiBuilder.IconFont);
            if (BJBGui.SmallButton(FontAwesomeIcon.PencilAlt.ToIconString() + "##edit_start_bank"))
            {
                _editStartBankValue = StatsManager.StartBank;
                ImGui.OpenPopup("edit_start_bank_popup");
            }
            ImGui.PopFont();
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Edit Start Bank");

            if (ImGui.BeginPopup("edit_start_bank_popup"))
            {
                ImGui.TextUnformatted("Start Bank:");
                ImGui.SetNextItemWidth(200f);
                BJBGui.InputLongFormatted("##edit_start_bank_input", ref _editStartBankValue);
                DrawStatisticsRing("start_bank", ref _editStartBankValue);
                if (BJBGui.SmallButton("OK##edit_start_bank_ok") || ImGui.IsKeyPressed(ImGuiKey.Enter))
                {
                    StatsManager.StartBank = _editStartBankValue;
                    SaveSessionFromUI();
                    ImGui.CloseCurrentPopup();
                }
                ImGui.EndPopup();
            }

            ImGui.TextUnformatted($"Start Time:      {StatsManager.StartTime.Value.ToString("M/d/yyyy h:mmtt", CultureInfo.InvariantCulture).ToLower()}");
            ImGui.SameLine();
            ImGui.SetNextItemWidth(180f);
            if (!_startTimeEdited)
                _startTimeInputBuffer = DateTime.Now.ToString("M/d/yyyy h:mmtt", CultureInfo.InvariantCulture).ToLowerInvariant();
            if (ImGui.InputText("##start_time_input", ref _startTimeInputBuffer, 32)) _startTimeEdited = true;
            ImGui.SameLine();
            if (BJBGui.SmallButton("X##reset_start_time")) _startTimeEdited = false;
            ImGui.SameLine();
            if (BJBGui.SmallButton("Last hour##last_hour"))
            {
                var now = DateTime.Now;
                _startTimeInputBuffer = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).ToString("M/d/yyyy h:mmtt", CultureInfo.InvariantCulture).ToLowerInvariant();
                _startTimeEdited = true;
            }
            ImGui.SameLine();
            if (BJBGui.SmallButton("Set##start_time_set"))
            {
                if (DateTime.TryParseExact(
                    _startTimeInputBuffer.Trim(),
                    new[] { "d.M.yyyy h:mmtt", "d.M.yyyy hh:mmtt", "d.M.yyyy h:mm tt", "d.M.yyyy hh:mm tt", "M/d/yyyy h:mmtt", "M/d/yyyy hh:mmtt", "M/d/yyyy h:mm tt", "M/d/yyyy hh:mm tt" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeLocal,
                    out var parsed
                ))
                {
                    var newStart = DateTime.SpecifyKind(parsed, DateTimeKind.Local);
                    if (StatsManager.StartTime is DateTime oldStart && oldStart != newStart) StatsReportArchive.MoveStart(oldStart, newStart);
                    StatsManager.StartTime = newStart;
                    _startTimeInputError = null;
                    _startTimeEdited = true;
                    SaveSessionFromUI();
                }
                else
                {
                    _startTimeInputError = "Invalid format. Expected: M/D/YYYY HH:MMam|pm";
                }
            }
            if (!string.IsNullOrEmpty(_startTimeInputError))
                ImGui.TextColored(new Vector4(1f, 0.4f, 0.4f, 1f), _startTimeInputError);
        }

        ImGui.Separator();

        ImGui.TextUnformatted("Tips:");
        ImGui.SameLine();
        if (_editingTips)
        {
            if (_focusTipsInput)
            {
                ImGui.SetKeyboardFocusHere();
                _focusTipsInput = false;
            }
            ImGui.SetNextItemWidth(180f);
            var submitted = ImGui.InputText("##tips_direct_input", ref _tipsInput, 32, ImGuiInputTextFlags.AutoSelectAll | ImGuiInputTextFlags.EnterReturnsTrue);
            ImGui.SameLine();
            var tipSelection = _moneyRing.Draw("stats_tips_direct", StatisticsRingOptions());
            if (tipSelection.HasValue)
            {
                long.TryParse(_tipsInput.Replace(",", "", StringComparison.Ordinal), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var currentTip);
                _tipsInput = Math.Max(0, tipSelection.Value.ApplyTo(currentTip)).ToString(CultureInfo.InvariantCulture);
            }
            ImGui.SameLine();
            if (submitted || BJBGui.SmallButton("OK##tips_direct_ok"))
            {
                var numeric = _tipsInput.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
                if (long.TryParse(numeric, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
                {
                    StatsManager.Tips = Math.Max(0, value);
                    SaveSessionFromUI();
                    _editingTips = false;
                }
            }
        }
        else
        {
            ImGui.TextUnformatted(StatsManager.Tips.ToString("N0", CultureInfo.InvariantCulture));
            if (ImGui.IsItemHovered() && ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left))
            {
                _tipsInput = StatsManager.Tips.ToString(CultureInfo.InvariantCulture);
                _editingTips = true;
                _focusTipsInput = true;
            }
        }

        var io = ImGui.GetIO();
        bool holdingShift = io.KeyShift;

        var tipButtons = new (string Label, long Amount)[]
        {
            ("1k", 1_000), ("5k", 5_000), ("10k", 10_000), ("50k", 50_000),
            ("100k", 100_000), ("250k", 250_000), ("500k", 500_000), ("1m", 1_000_000),
        };
        for (var i = 0; i < tipButtons.Length; i++)
        {
            if (i > 0) ImGui.SameLine();
            if (!BJBGui.SmallButton(tipButtons[i].Label)) continue;
            StatsManager.AddTip(holdingShift ? -tipButtons[i].Amount : tipButtons[i].Amount);
            SaveSessionFromUI();
        }
        ImGui.SameLine();
        if (BJBGui.SmallButton("Custom"))
            ImGui.OpenPopup("custom_tip_popup");

        if (ImGui.BeginPopup("custom_tip_popup"))
        {
            ImGui.TextUnformatted("Tip amount:");
            ImGui.SetNextItemWidth(180f);
            BJBGui.InputLongFormatted("##custom_tip_value", ref _customTipValue);
            DrawStatisticsRing("custom_tip", ref _customTipValue);
            if (_customTipValue < 0) _customTipValue = 0;
            if (BJBGui.SmallButton("Add##custom_tip_add") || ImGui.IsKeyPressed(ImGuiKey.Enter))
            {
                StatsManager.AddTip(holdingShift ? -_customTipValue : _customTipValue);
                SaveSessionFromUI();
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }

        if (holdingShift)
        {
            ImGui.SameLine();
            ImGui.TextColored(new Vector4(1f, 1f, 0f, 1f), "(Shift = subtract)");
        }

        ImGui.Separator();

        float payout = _config.PayoutPercent;
        if (BJBGui.SliderFloat("Payout %", ref payout, 0f, 100f, "%.0f%%"))
        {
            _config.PayoutPercent = payout;
            _save();
        }

        ImGui.TextUnformatted("Fixed Wage");
        ImGui.SameLine(170f);
        if (BJBOnOffSwitch.Draw("stats_fixed_wage", ref _config.UseFixedWage)) _save();
        ImGui.SameLine();
        ImGui.SetNextItemWidth(170f);
        if (_config.UseFixedWage)
        {
            var fixedWage = _config.FixedWage;
            var changedfixed_wage = BJBGui.InputLongFormatted("##fixed_wage", ref fixedWage);
            changedfixed_wage |= DrawStatisticsRing("fixed_wage", ref fixedWage);
            if (changedfixed_wage)
            {
                _config.FixedWage = Math.Max(0, fixedWage);
                _save();
            }
        }
        else
        {
            var gilPerInterval = _config.GilPerHour;
            var changedwage_rate = BJBGui.InputLongFormatted("##wage_rate", ref gilPerInterval);
            changedwage_rate |= DrawStatisticsRing("wage_rate", ref gilPerInterval);
            if (changedwage_rate)
            {
                _config.GilPerHour = Math.Max(0, gilPerInterval);
                _save();
            }
            ImGui.SameLine();
            var interval = (int)_config.WageIntervalMode;
            ImGui.SetNextItemWidth(130f);
            if (BJBGui.Combo("##wage_interval", ref interval, "Gil/Minute\0Gil/15 Min\0Gil/30 Min\0Gil/Hour\0Gil/2 Hours\0"))
            {
                _config.WageIntervalMode = (WageInterval)Math.Clamp(interval, 0, 4);
                _save();
            }
        }

        ImGui.Separator();

        var timePassed = StatsManager.GetTimePassed();
        ImGui.TextUnformatted($"Time passed:     {(int)timePassed.TotalHours:D2}:{timePassed.Minutes:D2}");

        if (!_config.UseFixedWage)
        {
            ImGui.TextUnformatted("Clip intervals:");
            ImGui.SameLine();

            string[] modes = { "Up", "Down", "Even" };
            for (int i = 0; i < 3; i++)
            {
                if (i > 0) ImGui.SameLine();
                bool selected = _clipHoursMode == i;
                if (selected)
                {
                    ImGui.PushStyleColor(ImGuiCol.Button, _config.HighlightColor);
                    ImGui.PushStyleColor(ImGuiCol.Text, _config.HighlightTextColor);
                }
                if (ImGui.SmallButton(modes[i]))
                {
                    _clipHoursMode = i;
                    _config.ClipHoursMode = i;
                    _save();
                }
                if (selected) ImGui.PopStyleColor(2);
            }
        }

        ImGui.Spacing();

        if (ImGui.CollapsingHeader("Stats Settings##stats_settings"))
        {
            if (ImGui.Checkbox("Subtract player banks from profit", ref _config.StatsSubtractPlayerBanks)) _save();
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("When enabled, the sum of all player banks is subtracted from\nthe manager's on-hand difference before profit is calculated.");

            ImGui.TextUnformatted("House Bank (gil)");
            ImGui.SameLine(200f);
            ImGui.SetNextItemWidth(200f);
            long houseVal = _config.StatsHouseBank;
            var changedhouse_bank = BJBGui.InputLongFormatted("##house_bank", ref houseVal);
            changedhouse_bank |= DrawStatisticsRing("house_bank", ref houseVal);
            if (changedhouse_bank)
            {
                _config.StatsHouseBank = Math.Max(0, houseVal);
                _save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("Amount kept aside as house float.\nSubtracted from diff, then added back after payout/wage\n(\"Return to mngr\" shows the final amount after refund).");
        }

        ImGui.Spacing();

        if (StatsManager.IsRunning && (DateTime.Now - _lastReportWrite).TotalMinutes >= 1)
        {
            StatsManager.SaveReport();
            _lastReportWrite = DateTime.Now;
        }
        if (StatsManager.StartTime != null && _selectedReportPath == null)
            DrawCalculation(timePassed);
    }

    private void DrawUserStatisticsTab()
    {
        DrawLifetimePlayerStatistics();
        ImGui.Separator();
        if (ImGui.CollapsingHeader("Session trade statistics"))
            DrawSessionTradeStatistics();
    }

    private void DrawLifetimePlayerStatistics()
    {
        var progress = PlayerHistoryManager.Progress;
        ImGui.BeginDisabled(progress.Running);
        if (BJBGui.Button("Analyze existing round log"))
            PlayerHistoryManager.StartImport(Plugin.PluginInterface.GetPluginConfigDirectory());
        ImGui.EndDisabled();
        if (progress.Running || progress.Total > 0)
        {
            ImGui.SameLine();
            ImGui.ProgressBar(progress.Total == 0 ? 0 : (float)progress.Done / progress.Total, new Vector2(220, 0), $"{progress.Done}/{progress.Total}");
            ImGui.TextWrapped($"Analyzing: {progress.Current}");
        }
        if (progress.Error.Length > 0) ImGui.TextColored(new Vector4(1, .3f, .3f, 1), progress.Error);
        ImGui.TextDisabled("Older round entries are reconstructed from their text. Tie rules and individual split payouts may be approximate.");
        var players = PlayerHistoryManager.Players;
        if (players.Count == 0) { ImGui.TextDisabled("No player rounds recorded yet."); return; }
        foreach (var p in players)
        {
            if (!ImGui.CollapsingHeader($"{p.Player}##playerstats_{p.Player}")) continue;
            ImGui.TextUnformatted($"Hands: {p.Hands:N0}    Hit: {p.Hits:N0}    Stand: {p.Stands:N0}    Split: {p.Splits:N0}    DD: {p.DoubleDowns:N0}");
            ImGui.TextUnformatted($"Wins: {p.Wins:N0}    Pushes: {p.Pushes:N0}    Losses: {p.Losses:N0}    Busts: {p.Busts:N0}");
            ImGui.TextUnformatted($"Charlies: {p.Charlies:N0}    Dirty Blackjacks: {p.DirtyBlackjacks:N0}    Natural Blackjacks: {p.NaturalBlackjacks:N0}");
            ImGui.TextUnformatted($"Highest win: {p.HighestWin:+#,0;-#,0;0} gil    Total profit/loss: {p.Profit:+#,0;-#,0;0} gil");
        }
    }

    private void DrawSessionTradeStatistics()
    {
        var sessions = UserStatisticsManager.GetSessions();
        if (sessions.Count == 0)
        {
            ImGui.TextDisabled("No user statistics sessions have been recorded yet.");
            ImGui.TextWrapped("A new text file is created under userstats when Group Detector starts.");
            return;
        }

        var currentPath = UserStatisticsManager.CurrentFilePath;
        if (string.IsNullOrWhiteSpace(_selectedUserStatisticsPath)
            || sessions.All(session => !session.FilePath.Equals(_selectedUserStatisticsPath, StringComparison.OrdinalIgnoreCase)))
        {
            _selectedUserStatisticsPath = UserStatisticsManager.IsActive
                                          && !string.IsNullOrWhiteSpace(currentPath)
                                          && sessions.Any(session => session.FilePath.Equals(currentPath, StringComparison.OrdinalIgnoreCase))
                ? currentPath
                : sessions[0].FilePath;
        }

        var selected = sessions.FirstOrDefault(
            session =>
                               session.FilePath.Equals(_selectedUserStatisticsPath, StringComparison.OrdinalIgnoreCase)
        )
                       ?? sessions[0];

        ImGui.TextUnformatted("Session");
        ImGui.SameLine(100f);
        ImGui.SetNextItemWidth(360f);
        var preview = FormatUserStatisticsSessionLabel(selected);
        if (ImGui.BeginCombo("##user_statistics_session", preview))
        {
            foreach (var session in sessions)
            {
                var isSelected = session.FilePath.Equals(selected.FilePath, StringComparison.OrdinalIgnoreCase);
                if (ImGui.Selectable(FormatUserStatisticsSessionLabel(session), isSelected))
                    _selectedUserStatisticsPath = session.FilePath;
                if (isSelected)
                    ImGui.SetItemDefaultFocus();
            }
            ImGui.EndCombo();
        }

        ImGui.SameLine();
        if (UserStatisticsManager.IsActive) ImGui.BeginDisabled();
        if (BJBGui.Button("Save As..."))
        {
            var sourcePath = selected.FilePath;
            var defaultName = Path.GetFileNameWithoutExtension(sourcePath);
            _fileDialogManager.SaveFileDialog(
                "Export User Statistics",
                "Text Files{.txt}",
                defaultName,
                ".txt",
                (ok, path) =>
                {
                    if (ok && !string.IsNullOrWhiteSpace(path))
                        File.Copy(sourcePath, path, true);
                }
            );
        }
        if (UserStatisticsManager.IsActive) ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(
                UserStatisticsManager.IsActive ? "Deactivate Group Detector before exporting user statistics." : "Export the selected user statistics text file."
            );

        ImGui.Spacing();
        ImGui.TextDisabled(
            selected.IsActive ? $"Live session started {selected.StartedAt:yyyy-MM-dd HH:mm:ss}" : $"Session {selected.StartedAt:yyyy-MM-dd HH:mm:ss} - {selected.EndedAt:yyyy-MM-dd HH:mm:ss}"
        );
        ImGui.TextDisabled(selected.FilePath);
        ImGui.Separator();

        if (selected.Players.Count == 0)
        {
            ImGui.TextDisabled("No completed player trades have been recorded in this session.");
            return;
        }

        var height = Math.Max(100f, ImGui.GetContentRegionAvail().Y);
        if (ImGui.BeginChild("##user_statistics_content", new Vector2(0, height), true))
        {
            ImGui.PushFont(UiBuilder.MonoFont);
            foreach (var player in selected.Players.OrderBy(player => player.Identity, StringComparer.OrdinalIgnoreCase))
            {
                var result = player.Result;
                ImGui.TextUnformatted(player.Identity);
                ImGui.TextUnformatted($"  Traded in: {player.TradedIn,18:N0}");
                ImGui.TextUnformatted($"  Paid out:  {player.PaidOut,18:N0}");
                ImGui.TextColored(
                    result >= 0 ? new Vector4(0.25f, 1f, 0.35f, 1f) : new Vector4(1f, 0.3f, 0.3f, 1f),
                    $"  Result:    {(result >= 0 ? "+" : "-")} {Math.Abs(result),16:N0}"
                );
                ImGui.Spacing();
            }
            ImGui.PopFont();
        }
        ImGui.EndChild();
    }

    private static string FormatUserStatisticsSessionLabel(UserStatisticsSession session)
    {
        var status = session.IsActive ? "LIVE" : "Completed";
        return $"{session.StartedAt:yyyy-MM-dd HH:mm:ss} ({status})";
    }

    private void DrawRoundLogTab()
    {
        ImGui.Spacing();

        if (ImGui.BeginTabBar("##stats_log_tabs"))
        {
            if (ImGui.BeginTabItem("Normal Log"))
            {
                DrawStatsLogViewer(debugLog: false);
                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem("Debug Log"))
            {
                DrawStatsLogViewer(debugLog: true);
                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }
    }

    private void DrawStatsLogViewer(bool debugLog)
    {
        var path = debugLog ? StatsLogManager.DebugLogPath : StatsLogManager.NormalLogPath;
        ImGui.TextUnformatted(string.IsNullOrWhiteSpace(path) ? "No statistics log active." : path);

        if (BJBGui.SmallButton($"Copy All##statslog_copy_{debugLog}"))
        {
            var sb = new StringBuilder();
            sb.AppendLine("```");
            foreach (var line in StatsLogManager.ReadCurrentLines(debugLog))
                sb.AppendLine(line);
            sb.AppendLine("```");
            ImGui.SetClipboardText(sb.ToString());
        }
        ImGui.SameLine();
        if (BJBGui.SmallButton($"Export HTML##statslog_html_{debugLog}"))
            StatsLogManager.ExportCurrentHtml(debugLog);

        if (!debugLog)
        {
            ImGui.SameLine();
            if (BJBGui.SmallButton("Erase Log##statslog_erase"))
            {
                _confirmEraseNormalStatsLog = true;
                ImGui.OpenPopup("Erase current normal statistics log?");
            }
        }

        if (ImGui.BeginPopupModal("Erase current normal statistics log?", ref _confirmEraseNormalStatsLog, ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.TextUnformatted("Delete the current normal statistics log file?");
            ImGui.TextDisabled("This does not reset numbering and does not affect the debug log.");
            ImGui.Spacing();

            if (BJBGui.Button("Delete", new Vector2(120, 0)))
            {
                StatsLogManager.EraseNormalLog();
                _confirmEraseNormalStatsLog = false;
                ImGui.CloseCurrentPopup();
            }
            ImGui.SameLine();
            if (BJBGui.Button("Cancel", new Vector2(120, 0)))
            {
                _confirmEraseNormalStatsLog = false;
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }

        ImGui.Spacing();

        float logHeight = ImGui.GetContentRegionAvail().Y;
        if (logHeight < 60) logHeight = 60;
        if (ImGui.BeginChild($"##persistent_stats_log_{debugLog}", new Vector2(0, logHeight), true))
        {
            ImGui.PushFont(UiBuilder.MonoFont);
            foreach (var line in StatsLogManager.ReadCurrentLines(debugLog))
                ImGui.TextUnformatted(line);
            ImGui.PopFont();
        }
        ImGui.EndChild();
    }

    private (long Now, long Start, long BankSum, long House, long Difference, long Tips, long Profit, long Wage, long Payout, long Result)
        CalculateBankStatistics()
    {
        var now = StatsManager.GetNowBank();
        var start = StatsManager.StartBank;
        var bankSum = _config.StatsSubtractPlayerBanks ? _players.Sum(player => player.Bank) : 0;
        var house = _config.StatsHouseBank;
        var difference = now - start - bankSum - house;
        var tips = StatsManager.Tips;
        var profit = difference - tips;
        var wageUnits = StatsManager.GetClippedWageUnits(_config.ClipHoursMode, _config.WageIntervalMode);
        var wage = _config.UseFixedWage ? _config.FixedWage : (long)Math.Round(wageUnits * _config.GilPerHour);
        var payout = profit < 0 ? 0 : (long)Math.Round(profit * _config.PayoutPercent / 100.0);
        var result = (profit < 0 ? profit : payout) - wage;
        return (now, start, bankSum, house, difference, tips, profit, wage, payout, result);
    }

    private List<(string text, Vector4? color)> BuildCalculationLines(TimeSpan timePassed)
    {
        var (now, start, bankSum, house, difference, tips, profit, wage, payout, result) = CalculateBankStatistics();
        const int width = 39;
        string row(string label, string value) => "│ " + label + value.PadLeft(Math.Max(1, width - label.Length)) + " │";
        string fixedAmount(long value)
        {
            var digits = Math.Abs(value).ToString(CultureInfo.InvariantCulture);
            if (digits.Length > 9) return Math.Abs(value).ToString("N0", CultureInfo.InvariantCulture);
            digits = digits.PadLeft(9, '-');
            return $"{digits[..3]},{digits[3..6]},{digits[6..]}";
        }
        string signed(long value) => (value < 0 ? "- " : "") + fixedAmount(value);
        string compactRate(long amount) => amount >= 1_000_000
            ? (amount / 1_000_000d).ToString("0.#", CultureInfo.InvariantCulture) + "m"
            : amount >= 1_000
                ? (amount / 1_000d).ToString("0.#", CultureInfo.InvariantCulture) + "k"
                : amount.ToString(CultureInfo.InvariantCulture);
        const string top = "╭─────────────────────────────────────────╮";
        const string middle = "├─────────────────────────────────────────┤";
        const string bottom = "╰─────────────────────────────────────────╯";
        var green = new Vector4(0f, 1f, 0f, 1f);
        var red = new Vector4(1f, 0f, 0f, 1f);
        var lines = new List<(string text, Vector4? color)>();
        void add(string text, Vector4? color = null) => lines.Add((text, color));
        void heading(string title) { add(top); add(row(title, "")); add(bottom); }
        void section(string title, params (string label, string value, Vector4? color)[] rows)
        {
            add(top); add(row(title, "")); add(middle);
            foreach (var (label, value, color) in rows) add(row(label, value), color);
            add(bottom);
        }
        heading("Dealing Result");
        add(top); add(row("Bank", "")); add(middle);
        add(row("Start Bank:", signed(start)));
        add(row("End Bank:", "- " + fixedAmount(now)));
        if (_config.StatsSubtractPlayerBanks && bankSum > 0) add(row("Player banks:", "- " + fixedAmount(bankSum)));
        if (house > 0) add(row("House bank:", "- " + fixedAmount(house)));
        add(middle); add(row("Difference:", signed(difference)), difference >= 0 ? green : red); add(bottom);
        section("Tips", ("", "- " + signed(tips), null));
        section("Profit", ("", signed(profit), profit >= 0 ? green : red));
        var rate = _config.UseFixedWage ? $"Fixed {compactRate(wage)}:" : $"{(int)timePassed.TotalHours:D2}:{timePassed.Minutes:D2} x {compactRate(_config.GilPerHour)}/{GetWageIntervalLabel(_config.WageIntervalMode)}";
        section("Calculation", ($"{_config.PayoutPercent:0}%:", signed(payout), null), (rate, "- " + signed(wage), null));
        section("Result", ("", signed(result), result >= 0 ? green : red));
        if (house > 0) section("Return to mngr", ("", signed(result + house), result + house >= 0 ? green : red));
        if (_config.HashedStats) add("Integrity:           " + StatsHashManager.C(lines.Select(line => line.text)));
        return lines;
    }

    private void DrawCalculation(TimeSpan timePassed)
    {
        var lines = BuildCalculationLines(timePassed);
        DrawStatisticsReportLines(lines);
        if (BJBGui.Button("Copy"))
            ImGui.SetClipboardText("```\n" + string.Join("\n", lines.Select(line => line.text)) + "\n```");
    }

    private static void DrawStatisticsReportLines(IReadOnlyList<(string text, Vector4? color)> lines)
    {
        ImGui.PushFont(UiBuilder.MonoFont);
        var lineHeight = ImGui.GetTextLineHeightWithSpacing();
        var contentWidth = lines.Where(line => line.text.StartsWith('│'))
            .Select(line => ImGui.CalcTextSize(line.text[2..^2]).X).DefaultIfEmpty(0f).Max();
        var width = Math.Max(320f, contentWidth + 24f);
        var draw = ImGui.GetWindowDrawList();
        var borderColor = ImGui.GetColorU32(ImGui.GetStyle().Colors[(int)ImGuiCol.Border]);
        Vector2? boxStart = null;
        foreach (var (line, color) in lines)
        {
            if (line.StartsWith('╭') && boxStart == null)
            {
                ImGui.Dummy(new Vector2(1f, 5f));
                boxStart = ImGui.GetCursorScreenPos();
            }
            var position = ImGui.GetCursorScreenPos();
            ImGui.Dummy(new Vector2(width, lineHeight));
            if (line.StartsWith('╰'))
            {
                if (boxStart.HasValue)
                    draw.AddRect(boxStart.Value, position + new Vector2(width, lineHeight), borderColor, 5f);
                boxStart = null;
            }
            else if (line.StartsWith('├'))
            {
                draw.AddLine(position + new Vector2(0f, lineHeight * .5f), position + new Vector2(width, lineHeight * .5f), borderColor);
            }
            else if (line.StartsWith('│'))
            {
                var content = line[2..^2];
                var textColor = ImGui.GetColorU32(color ?? ImGui.GetStyle().Colors[(int)ImGuiCol.Text]);
                draw.AddText(position + new Vector2(12f, 0f), textColor, content);
            }
            else if (!line.StartsWith('╭'))
            {
                var textColor = ImGui.GetColorU32(color ?? ImGui.GetStyle().Colors[(int)ImGuiCol.Text]);
                draw.AddText(position, textColor, line);
            }
        }
        ImGui.PopFont();
    }

    private static string GetWageIntervalLabel(WageInterval interval) => interval switch
    {
        WageInterval.Minute => "min",
        WageInterval.FifteenMinutes => "15m",
        WageInterval.ThirtyMinutes => "30m",
        WageInterval.TwoHours => "2h",
        _ => "h",
    };
}
