using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    private static readonly string[] Testers = {
        "Sleip",
        "Xia Dove",
        "Hadesyra Ravenshadow",
        "LG",
        "Amystra",
        "Saph",
        "Lydia",
        "Dissendra Blackthorn",
        "Club: Calisto",
        "Xi Mal",
        "Vampfaia Mal"
    };

    private static readonly string[] Supporters = { "Xi Mal", "@crabwithknifee", "Xajson Vespucci" };

    private static readonly Vector4 ThanksGold = new(1f, .84f, .38f, 1f);
    private static readonly Vector4 ThanksBody = new(.79f, .82f, .92f, 1f);

    private const float ThanksTextScale = 1.12f;
    private const string AcademyAddress = "Golem, Shirogane, w14, p15";
    private float _thanksTime;
    private float _nextSparkle = 1.5f;
    private float _sparkleStart = -2f;
    private int _sparkleIndex = -1;
    private double _academyAddressCopiedUntil;

    private void DrawThanksPage()
    {
        var line = ImGui.GetTextLineHeight();
        ImGui.PushStyleColor(ImGuiCol.ChildBg, new Vector4(.045f, .05f, .14f, .97f));
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(line * .7f, line * .2f));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, line * .28f);
        if (ImGui.BeginChild("##thanks_bg", Vector2.Zero, false))
        {
            ImGui.SetWindowFontScale(ThanksTextScale);
            var draw = ImGui.GetWindowDrawList();
            var pos = ImGui.GetWindowPos();
            var size = ImGui.GetWindowSize();
            uint top = ImGui.GetColorU32(new Vector4(.19f, .23f, .48f, .46f));
            draw.AddRectFilledMultiColor(pos, pos + size, top, top, 0, 0);

            // Only advance while this child is being rendered. Never catch up after a pause.
            _thanksTime += Math.Min(ImGui.GetIO().DeltaTime, .1f);
            DrawThanksBokeh(pos, size, line);
            if (_thanksTime >= _nextSparkle)
            {
                int count = Testers.Length + Supporters.Length;
                _sparkleIndex = _sparkleIndex < 0 ? Random.Shared.Next(count)
                    : (_sparkleIndex + Random.Shared.Next(1, count)) % count;
                _sparkleStart = _thanksTime;
                _nextSparkle = _thanksTime + 2.5f + Random.Shared.NextSingle() * 2f;
            }

            void Section(string title, TutorialStep? step = null)
            {
                ImGui.Dummy(new Vector2(0, line * .32f));
                var left = ImGui.GetCursorScreenPos().X;
                ImGui.SetWindowFontScale(1.4f);
                CenterThanksText(title, ThanksGold, new Vector4(1f, .52f, .05f, .13f));
                _tutorial.Mark(step);
                ImGui.SetWindowFontScale(ThanksTextScale);

                var start = ImGui.GetItemRectMin();
                var end = ImGui.GetItemRectMax();
                float y = (start.Y + end.Y) * .5f;
                float length = Math.Min(line * 8, start.X - left - 2 * line);
                if (length <= 0) return;
                uint gold = ImGui.GetColorU32(new Vector4(1f, .79f, .35f, .65f));
                draw.AddRectFilledMultiColor(new(start.X - line - length, y), new(start.X - line, y + 1), 0, gold, gold, 0);
                draw.AddRectFilledMultiColor(new(end.X + line, y), new(end.X + line + length, y + 1), gold, 0, 0, gold);
            }

            Section("A big thank you to our testers", Tour.Testers);
            CenterThanksText("Thank you for testing BJB, tracking down bugs and helping me fix them.", ThanksBody);
            DrawThanksNames(Testers, 0, new(1f, .74f, .75f, 1f), new(.96f, .08f, .19f, .21f));

            Section("Buy Me a Coffee supporters", Tour.Supporters);
            CenterThanksText("Thank you for supporting the time I put into BlackJack Buttler.", ThanksBody);
            DrawThanksNames(Supporters, Testers.Length, new(.46f, .96f, .83f, 1f), new(.04f, .78f, .62f, .17f));
            DrawThanksLinks("Buy me a coffee and join the supporter list", "https://buymeacoffee.com/mindconstructor");

            Section("Learn to deal with BJB");
            CenterThanksText("I was delighted to find an academy where dealers teach each other how to use BlackJack Buttler.", ThanksBody);
            CenterThanksText("If you need help while I'm away, visit the team in Shirogane or ask in their Discord.", ThanksBody);
            ImGui.BeginGroup();
            CenterThanksText(AcademyAddress, new(.69f, .86f, 1f, 1f));
            ImGui.EndGroup();
            if (ImGui.IsItemHovered())
            {
                ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                if (ImGui.IsItemClicked())
                {
                    ImGui.SetClipboardText(AcademyAddress);
                    _academyAddressCopiedUntil = ImGui.GetTime() + 1.5;
                }
                ImGui.SetTooltip(ImGui.GetTime() < _academyAddressCopiedUntil ? "Address copied" : "Click to copy the address");
            }
            DrawThanksLinks("View venue", "https://ffxivvenues.com/venue/XRwvJ3Dbm5xS",
                "Join the academy's Discord", "https://discord.com/invite/ZdmeUcNqz");

            Section("About the project");
            CenterThanksText("BlackJack Buttler is a hobby project. Your feedback helps me make it more reliable.", ThanksBody);
            CenterThanksText("Tips are always optional and appreciated.", ThanksBody);
            DrawThanksLinks("Join my Discord", "https://discord.gg/HBh4nSbuJp",
                "Tip me", "https://buymeacoffee.com/mindconstructor");
            ImGui.Spacing();
            ImGui.SetWindowFontScale(1f);
        }
        ImGui.EndChild();
        ImGui.PopStyleVar(2);
        ImGui.PopStyleColor();
    }

    private void DrawThanksBokeh(Vector2 pos, Vector2 size, float line)
    {
        var draw = ImGui.GetWindowDrawList();
        for (int i = 0; i < 16; i++)
        {
            float phase = i * 2.4f;
            float drift = _thanksTime * (.08f + .012f * (i % 5));
            float x = i * .618034f % 1f + .045f * MathF.Sin(phase + drift);
            float y = (i * .414214f + .17f) % 1f + .08f * MathF.Cos(phase - drift);
            var center = pos + size * new Vector2(x, y);
            float radius = line * (.7f + .38f * (i % 6));
            var tint = i % 4 == 0 ? ThanksGold : new Vector4(.39f, .64f, 1f, 1f);
            tint.W = .012f + .006f * MathF.Sin(phase + 2 * drift);
            uint color = ImGui.GetColorU32(tint);
            for (int layer = 0; layer < 5; layer++)
                draw.AddCircleFilled(center, radius * (1f - .12f * layer), color, 24);
        }
    }

    private static void CenterThanksText(string text, Vector4 color, Vector4? glow = null)
    {
        float width = ImGui.GetContentRegionAvail().X;
        float limit = Math.Max(1f, width - ImGui.GetTextLineHeight());
        // Wrap at word boundaries so each line stays centered in narrow windows.
        while (ImGui.CalcTextSize(text).X > limit)
        {
            int split = text.LastIndexOf(' ');
            while (split > 0 && ImGui.CalcTextSize(text[..split]).X > limit)
                split = text.LastIndexOf(' ', split - 1);
            if (split <= 0) break;
            CenterThanksText(text[..split], color, glow);
            text = text[(split + 1)..];
        }
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0, (width - ImGui.CalcTextSize(text).X) / 2));
        if (glow.HasValue) DrawThanksGlow(text, glow.Value);
        ImGui.TextColored(color, text);
    }

    private static void DrawThanksGlow(string text, Vector4 glow)
    {
        var draw = ImGui.GetWindowDrawList();
        var pos = ImGui.GetCursorScreenPos();
        float radius = Math.Max(1, ImGui.GetTextLineHeight() * .1f);
        uint color = ImGui.GetColorU32(glow);
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                if (x != 0 || y != 0)
                    draw.AddText(pos + new Vector2(x, y) * radius, color, text);
    }

    private void DrawThanksNames(string[] names, int offset, Vector4 color, Vector4 glow)
    {
        float width = ImGui.GetContentRegionAvail().X;
        float line = ImGui.GetTextLineHeight();
        float cell = 0;
        foreach (var name in names)
            cell = Math.Max(cell, ImGui.CalcTextSize(name).X + line * 2);
        int columns = Math.Clamp((int)(width / cell), 1, 3);
        cell = Math.Min(width / columns, line * 16);
        float left = ImGui.GetCursorPosX();
        for (int row = 0; row < names.Length; row += columns)
        {
            int count = Math.Min(columns, names.Length - row);
            for (int i = 0; i < count; i++)
            {
                var name = names[row + i];
                float center = left + width / 2 + (i - (count - 1) / 2f) * cell;
                float x = Math.Max(left, center - ImGui.CalcTextSize(name).X / 2);
                if (i == 0) ImGui.SetCursorPosX(x);
                else ImGui.SameLine(x);
                DrawThanksGlow(name, glow);
                float age = _thanksTime - _sparkleStart;
                float pulse = 0;
                if (offset + row + i == _sparkleIndex && age < 1.2f)
                {
                    pulse = MathF.Sin(MathF.PI * age / 1.2f);
                    pulse *= pulse;
                    var light = Vector4.Lerp(glow, color, .45f);
                    light.W = .38f * pulse;
                    DrawThanksGlow(name, light);
                }
                ImGui.TextColored(Vector4.Lerp(color, Vector4.One, pulse), name);
            }
        }
    }

    private static void DrawThanksLinks(string label, string url, string? second = null, string? secondUrl = null)
    {
        var style = ImGui.GetStyle();
        float width = ImGui.GetContentRegionAvail().X;
        float left = ImGui.GetCursorPosX();
        float ButtonWidth(string text) => ImGui.CalcTextSize(text).X + style.FramePadding.X * 2;
        float total = ButtonWidth(label) + (second == null ? 0 : style.ItemSpacing.X + ButtonWidth(second));
        if (total > width && second != null)
        {
            DrawThanksLinks(label, url);
            DrawThanksLinks(second, secondUrl!);
            return;
        }

        static void Link(string text, string target)
        {
            if (ImGui.Button(text)) Dalamud.Utility.Util.OpenLink(target);
            if (!ImGui.IsItemHovered()) return;
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
            ImGui.SetTooltip(target);
        }

        ImGui.PushStyleColor(ImGuiCol.Text, ThanksGold);
        ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(.22f, .24f, .40f, .84f));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(.35f, .35f, .54f, 1f));
        ImGui.SetCursorPosX(left + Math.Max(0, (width - total) / 2));
        Link(label, url);
        if (second != null)
        {
            ImGui.SameLine();
            Link(second, secondUrl!);
        }
        ImGui.PopStyleColor(3);
    }
}
