using System;
using System.Globalization;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private static readonly string[] WageTypes = ["1min", "15min", "30min", "1h", "2h", "Fixed"];
    private static readonly string[] RoundingModes = ["Up", "Down", "Even"];
    private static readonly string[] RoundingExamples =
    [
        "00:49 = 01:00 | 00:28 = 01:00",
        "00:49 = 00:00 | 00:28 = 00:00",
        "00:49 = 01:00 | 00:28 = 00:00"
    ];

    private const float StatsSwitchWidth = 108f;
    private const float StatsRingWidth = 18f;
    private string _tipAdjustment = "";
    private long EffectiveHouseBank => _config.StatsHouseBankEnabled ? _config.StatsHouseBank : 0;

    private static void AlignStatsRight(float width)
    {
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0, ImGui.GetContentRegionAvail().X - width));
    }

    private void DrawStatsLayoutChoice(bool sameLine)
    {
        const string label = "Old Layout";
        if (sameLine) ImGui.SameLine();
        var width = ImGui.CalcTextSize(label).X + ImGui.GetStyle().ItemInnerSpacing.X + ImGui.GetFrameHeight();
        if (sameLine && ImGui.GetContentRegionAvail().X < width) ImGui.NewLine();
        AlignStatsRight(width);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(label);
        ImGui.SameLine(0, ImGui.GetStyle().ItemInnerSpacing.X);
        if (ImGui.Checkbox("##old_stats_layout", ref _config.StatsOldLayout)) _save();
    }

    private static bool StatsSwitch(string id, ref bool enabled)
    {
        var off = !enabled;
        if (!BJBOnOffSwitch.Draw(id, ref off, "Off", "On", StatsSwitchWidth / 2)) return false;
        enabled = !off;
        return true;
    }

    private void DrawCompactStatsControls()
    {
        if (_tutorial.Guides(Tour.Reports)) _tutorial.Layout = Tour.CompactStatsOrder;
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted("Stats activated:");
        ImGui.SameLine();
        var running = StatsManager.IsRunning;
        ImGui.BeginDisabled(!running && RequiresStatsClear);
        ImGui.BeginGroup();
        if (StatsSwitch("stats_activated", ref running))
        {
            if (running) StartBankStatistics();
            else StopBankStatistics();
        }
        ImGui.EndGroup();
        _tutorial.Mark(Tour.StatsActivated);
        ImGui.EndDisabled();
        DrawStatsLayoutChoice(sameLine: true);

        ImGui.Spacing();
        if (_tutorial.Header("Settings##compact_stats_settings", Tour.CompactStatsSettings))
        {
            ImGui.Indent();
            DrawCompactStatsSettings();
            ImGui.Unindent();
        }
        ImGui.Separator();
        if (_tutorial.Header("Extra Stats##dealer_stats", Tour.DealerStats))
        {
            ImGui.Indent();
            DrawDealerStats();
            ImGui.Unindent();
        }
        ImGui.Separator();
    }

    private static void StatsField(string label, bool alignSwitch = false)
    {
        ImGui.TableNextRow();
        ImGui.TableNextColumn();
        ImGui.AlignTextToFramePadding();
        ImGui.TextWrapped(label);
        ImGui.TableNextColumn();
        if (alignSwitch) AlignStatsRight(StatsSwitchWidth);
    }

    private void DrawCompactStatsSettings()
    {
        var available = ImGui.GetContentRegionAvail().X;
        var stacked = available < ImGui.GetFontSize() * 29;
        if (!ImGui.BeginTable("##compact_stats", stacked ? 1 : 2, ImGuiTableFlags.SizingStretchProp)) return;
        if (!stacked)
        {
            var labelWidth = Math.Min(ImGui.CalcTextSize("Subtract player banks from profit").X + 8, available * .4f);
            ImGui.TableSetupColumn("Setting", ImGuiTableColumnFlags.WidthFixed, labelWidth);
        }
        ImGui.TableSetupColumn("Value", ImGuiTableColumnFlags.WidthStretch);

        StatsField("Auto-Stats at table Open", alignSwitch: true);
        if (StatsSwitch("stats_auto", ref _config.StartStatisticsAtTableOpen)) _save();
        _tutorial.Mark(Tour.StatsOnOpen);

        StatsField("Detached tracking", alignSwitch: true);
        var detached = StatsManager.IsRunning ? StatsManager.Detached != null : _config.DetachedTracking;
        ImGui.BeginDisabled(StatsManager.IsRunning);
        ImGui.BeginGroup();
        if (StatsSwitch("stats_tracking", ref detached))
        {
            _config.DetachedTracking = detached;
            _save();
        }
        ImGui.EndGroup();
        ImGui.EndDisabled();
        _tutorial.Mark(Tour.DetachedTracking);
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(StatsManager.IsRunning ? "Stop statistics before changing tracking mode."
                : "On tracks trades with active players. Off tracks your inventory gil.");

        StatsField("Wage");
        if (_config.UseFixedWage) DrawStatsAmount("fixed", ref _config.FixedWage);
        else DrawStatsAmount("rate", ref _config.GilPerHour);

        StatsField("Wage type");
        DrawWageType();

        StatsField("Cut");
        ImGui.SetNextItemWidth(-1);
        if (BJBGui.SliderFloat("##stats_cut", ref _config.PayoutPercent, 0, 100, "%.0f%%"))
        {
            _config.PayoutPercent = Math.Clamp(_config.PayoutPercent, 0, 100);
            _save();
        }
        _tutorial.Mark(Tour.Share);

        StatsField("Subtract player banks from profit", alignSwitch: true);
        if (StatsSwitch("stats_player_banks", ref _config.StatsSubtractPlayerBanks)) _save();
        _tutorial.Mark(Tour.Subtract);

        StatsField("House bank");
        var gap = ImGui.GetStyle().ItemSpacing.X;
        var inline = ImGui.GetContentRegionAvail().X >= StatsSwitchWidth + 160f + gap;
        if (inline) AlignStatsRight(StatsSwitchWidth + gap + 300f);
        if (StatsSwitch("stats_house_enabled", ref _config.StatsHouseBankEnabled)) _save();
        _tutorial.Mark(Tour.HouseBank);
        if (inline) ImGui.SameLine();
        ImGui.BeginDisabled(!_config.StatsHouseBankEnabled);
        DrawStatsAmount("house", ref _config.StatsHouseBank);
        ImGui.EndDisabled();

        StatsField("Tips:");
        DrawTipAdjustment();
        ImGui.EndTable();
    }

    private void DrawStatsAmount(string id, ref long value)
    {
        AlignStatsRight(300f);
        ImGui.SetNextItemWidth(-StatsRingWidth - ImGui.GetStyle().ItemSpacing.X);
        var changed = BJBGui.InputLongFormatted("##compact_stats_" + id, ref value);
        changed |= DrawStatisticsRing("compact_" + id, ref value);
        if (!changed) return;
        value = Math.Max(0, value);
        _save();
    }

    private void DrawWageType()
    {
        static float Width(string[] labels)
        {
            var width = 0f;
            foreach (var label in labels) width += ImGui.CalcTextSize(label).X + 2 * ImGui.GetStyle().FramePadding.X;
            return width;
        }

        var roundingWidth = Width(RoundingModes);
        var total = Width(WageTypes) + ImGui.GetStyle().ItemSpacing.X + roundingWidth;
        var inline = ImGui.GetContentRegionAvail().X >= total;
        AlignStatsRight(inline ? total : Width(WageTypes));
        var mode = _config.UseFixedWage ? WageTypes.Length - 1 : (int)_config.WageIntervalMode;
        ImGui.BeginGroup();
        DrawEnumButtons("stats_wage_type", ref mode, WageTypes, index =>
        {
            _config.UseFixedWage = index == WageTypes.Length - 1;
            if (!_config.UseFixedWage) _config.WageIntervalMode = (WageInterval)index;
            _save();
        });
        ImGui.EndGroup();
        _tutorial.Mark(Tour.WageType);
        if (inline) ImGui.SameLine();
        else AlignStatsRight(roundingWidth);
        ImGui.BeginDisabled(_config.UseFixedWage);
        ImGui.BeginGroup();
        DrawEnumButtons("stats_rounding", ref _config.ClipHoursMode, RoundingModes, _ => _save(), tooltips: RoundingExamples);
        ImGui.EndGroup();
        ImGui.EndDisabled();
        _tutorial.Mark(Tour.Rounding);
    }

    private void DrawTipAdjustment()
    {
        const string custom = "+ Custom";
        var text = BJBGui.FormatGil(StatsManager.Tips, _config.GilVisual);
        var width = ImGui.CalcTextSize(custom).X + 2 * ImGui.GetStyle().FramePadding.X
            + StatsRingWidth + 2 * ImGui.GetStyle().ItemSpacing.X;
        ImGui.PushFont(UiBuilder.MonoFont);
        AlignStatsRight(width + ImGui.CalcTextSize(text).X);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(text);
        ImGui.PopFont();
        ImGui.SameLine();
        var selection = _moneyRing.Draw("stats_tip_adjustment", StatisticsRingOptions(), adjustmentsOnly: true);
        _tutorial.Mark(Tour.TipRing);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Shift: subtract");
        if (selection is { } tip)
            ApplyTipAdjustment(tip.Operation == PieAmountOperation.Subtract ? -tip.Amount : tip.Amount);

        ImGui.SameLine();
        if (BJBGui.Button(custom))
        {
            _tipAdjustment = "";
            ImGui.OpenPopup("##adjust_tips");
        }
        _tutorial.Mark(Tour.TipCustom);
        if (!ImGui.BeginPopup("##adjust_tips")) return;
        if (ImGui.IsWindowAppearing()) ImGui.SetKeyboardFocusHere();
        ImGui.SetNextItemWidth(200f);
        var submit = ImGui.InputTextWithHint("##tip_amount", "e.g. 5000 or -5000", ref _tipAdjustment, 32, ImGuiInputTextFlags.EnterReturnsTrue);
        var valid = TryParseTipAdjustment(_tipAdjustment, out var adjustment);
        ImGui.SameLine();
        ImGui.BeginDisabled(!valid);
        if ((BJBGui.Button("Add##apply_tip") || submit) && valid)
        {
            ApplyTipAdjustment(adjustment);
            ImGui.CloseCurrentPopup();
        }
        ImGui.EndDisabled();
        if (!valid && _tipAdjustment.Length > 0) ImGui.TextDisabled("Enter a whole amount in gil.");
        ImGui.EndPopup();
    }

    private static bool TryParseTipAdjustment(string text, out long amount) =>
        long.TryParse(text.Replace('−', '-'), NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out amount);

    private void ApplyTipAdjustment(long delta)
    {
        StatsManager.AddTip(delta);
        SaveSessionFromUI();
    }

    private string[] BuildDealerStats(out long dealerProfit)
    {
        var elapsed = StatsManager.GetTimePassed();
        var totals = StatsManager.StartTime.HasValue ? CalculateBankStatistics() : default;
        // The detailed table reports what the manager receives, excluding the returned float.
        dealerProfit = -totals.Result;
        string Gil(long amount) => BJBGui.FormatGil(amount,
            amount < 0 && _config.GilVisual == GilVisualMode.FixedGroup ? GilVisualMode.Grouped : _config.GilVisual);
        string Row(string label, string value) => (label + ":").PadRight(13) + value.PadLeft(14);
        return
        [
            Row("Runtime", $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}"),
            Row("Hands", StatsManager.Activity.HandsPlayed.ToString(CultureInfo.InvariantCulture)),
            Row("Players", StatsManager.Activity.PlayerKeys.Count.ToString(CultureInfo.InvariantCulture)),
            Row("Traded in", Gil(StatsManager.TradedIn)),
            Row("Paid out", Gil(StatsManager.PaidOut)),
            Row("Tips", Gil(StatsManager.Tips)),
            Row("Cut", $"{_config.PayoutPercent:0}%"),
            Row("Cut amount", Gil(totals.Payout)),
            Row("Total Wage", Gil(totals.Wage)),
            Row("Profit", Gil(dealerProfit))
        ];
    }

    private void DrawDealerStats()
    {
        if (_selectedReportPath != null) ImGui.TextDisabled("Current session");
        var lines = BuildDealerStats(out var profit);
        ImGui.PushFont(UiBuilder.MonoFont);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(ImGui.GetStyle().ItemSpacing.X, 1f));
        for (var i = 0; i < lines.Length - 1; i++) ImGui.TextUnformatted(lines[i]);
        ImGui.TextColored(profit < 0 ? new Vector4(1f, .4f, .4f, 1f) : new Vector4(.35f, 1f, .55f, 1f), lines[^1]);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Positive profit goes to the dealer. Negative profit goes to the manager.");
        var width = ImGui.CalcTextSize(lines[0]).X;
        ImGui.PopStyleVar();
        ImGui.PopFont();
        var buttonWidth = ImGui.CalcTextSize("Copy").X + 2 * ImGui.GetStyle().FramePadding.X;
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0, width - buttonWidth));
        if (BJBGui.Button("Copy##dealer_stats"))
            ImGui.SetClipboardText("```\n" + string.Join("\n", lines) + "\n```");
    }
}
