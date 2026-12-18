using System.Numerics;
using BlackJackButtler.Chat;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private const float ShortResultPreviewWidth = 400f;
    private const float ShortResultInputWidth = 220f;

    private void DrawShortResultEditor()
    {
        if (!ImGui.CollapsingHeader("Short-Result configuration##short_result_configuration"))
            return;

        var height = 5f * ImGui.GetFrameHeightWithSpacing() + ImGui.GetStyle().ScrollbarSize;
        ImGui.BeginGroup();
        ImGui.TextUnformatted("Example output");
        if (ImGui.BeginChild("##short_result_preview", new Vector2(ShortResultPreviewWidth, height), true, ImGuiWindowFlags.HorizontalScrollbar))
        {
            ImGui.PushTextWrapPos(-1f);
            DrawShortResultExamples();
            ImGui.PopTextWrapPos();
        }
        ImGui.EndChild();
        ImGui.EndGroup();

        ImGui.SameLine(0f, 12f);
        var editorHeight = height + ImGui.GetTextLineHeightWithSpacing();
        if (ImGui.BeginChild("##short_result_fields", new Vector2(0f, editorHeight), false, ImGuiWindowFlags.HorizontalScrollbar))
        {
            ImGui.TextUnformatted("Check a box to use the text on the right for an empty category.");
            var settings = _config.ShortResults;
            DrawShortResultSection("Winners", "${winners}", settings.Winners);
            DrawShortResultSection("Pushed", "${pushed}", settings.Pushed);
            DrawShortResultSection("Lost", "${lost}", settings.Lost);
            DrawShortResultSection("Busted", "${busted}", settings.Busted);

            if (BJBGui.SmallButton("Reset templates##short_results"))
            {
                _config.ShortResults = new ShortResultSettings();
                _save();
            }
        }
        ImGui.EndChild();
    }

    private void DrawShortResultExamples()
    {
        ImGui.TextUnformatted(ShortResultFormatter.Render(_config,
            ["Alice Winner", "Bob Winner"], ["Cara Push", "Dorian Push"], ["Eve Lost", "Finn Lost"], ["Gina Bust", "Hugo Bust"]));
        ImGui.Separator();
        ImGui.TextUnformatted(ShortResultFormatter.Render(_config, [], ["Cara Push", "Dorian Push"], [], ["Gina Bust", "Hugo Bust"]));
        ImGui.Separator();
        ImGui.TextUnformatted(ShortResultFormatter.Render(_config, ["Alice Winner"], ["Cara Push"], [], ["Gina Bust"]));
        ImGui.Separator();
        ImGui.TextUnformatted(ShortResultFormatter.Render(_config, ["Gina Bust", "Hugo Bust"], [], [], []));
    }

    private void DrawShortResultSection(string label, string token, ShortResultSection section)
    {
        ImGui.PushID(label);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(label + ":");

        ImGui.SameLine(ImGui.CalcTextSize("Winners:").X + ImGui.GetStyle().ItemSpacing.X);
        ImGui.SetNextItemWidth(ShortResultInputWidth);
        if (ImGui.InputText("##template", ref section.Template, 512)) _save();
        if (ImGui.IsItemHovered()) ImGui.SetTooltip($"Use {token} for the player names.");

        ImGui.SameLine();
        if (ImGui.Checkbox("##use_empty_text", ref section.UseEmptyText)) _save();
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Show the alternative text when there are no names.");

        ImGui.SameLine();
        ImGui.SetNextItemWidth(ShortResultInputWidth);
        if (ImGui.InputText("##empty_text", ref section.EmptyText, 512)) _save();
        ImGui.PopID();
    }
}
