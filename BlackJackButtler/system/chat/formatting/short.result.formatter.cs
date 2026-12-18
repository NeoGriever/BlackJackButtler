using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJackButtler.Chat;

public static class ShortResultFormatter
{
    public static string Render(
        Configuration cfg,
        IReadOnlyList<string> winners,
        IReadOnlyList<string> pushed,
        IReadOnlyList<string> lost,
        IReadOnlyList<string> busted
    )
    {
        var settings = cfg.ShortResults;
        var winnerNames = JoinNames(winners);
        var pushedNames = JoinNames(pushed);
        var lostNames = JoinNames(lost);
        var bustedNames = JoinNames(busted);
        var sections = new List<string>(4);

        void Add(ShortResultSection section, string names)
        {
            if (names.Length == 0 && !section.UseEmptyText) return;
            var template = names.Length == 0 ? section.EmptyText : section.Template;
            if (string.IsNullOrWhiteSpace(template)) return;

            // Section tokens contain only names. The editable template supplies the label.
            var text = template
                .Replace("${winners}", winnerNames)
                .Replace("${pushed}", pushedNames)
                .Replace("${lost}", lostNames)
                .Replace("${loosers}", lostNames)
                .Replace("${busted}", bustedNames)
                .Trim();
            if (text.Length > 0) sections.Add(text);
        }

        Add(settings.Winners, winnerNames);
        Add(settings.Pushed, pushedNames);
        Add(settings.Lost, lostNames);
        Add(settings.Busted, bustedNames);
        return string.Join(" | ", sections);
    }

    private static string JoinNames(IReadOnlyList<string> names)
        => string.Join(", ", names.Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.OrdinalIgnoreCase));
}
