using System;
using System.Collections.Generic;

namespace BlackJackButtler.Windows;

[Serializable]
public sealed class TutorialPreferences
{
    public bool FirstDayPending;
    public bool StartOnMain;
    public bool German;
    public bool HintShown;
}

internal sealed class TutorialSection(string name, BlackJackButtlerWindow.Page page)
{
    internal string Name => name;
    internal BlackJackButtlerWindow.Page Page => page;
    internal readonly List<TutorialStep> Steps = [];

    internal TutorialStep Add(string english, string german)
    {
        var step = new TutorialStep(this, Steps.Count, english, german);
        Steps.Add(step);
        return step;
    }
}

internal sealed class TutorialStep(TutorialSection section, int order, string english, string german)
{
    internal TutorialSection Section => section;
    internal int Order => order;
    internal string Text(bool useGerman) => useGerman ? german : english;
}

// Progress is local to this window. Only first use, language and the hint survive a reload.
internal sealed class TutorialSession(TutorialPreferences preferences, Action save)
{
    private readonly Dictionary<TutorialSection, int> positions = [];
    private readonly List<TutorialStep> available = [];
    internal TutorialSection? RequestedTab { get; private set; }
    internal bool FullTour { get; private set; }
    internal int SectionIndex { get; private set; }
    internal bool HasNext => Current != null && (Index + 1 < Count || (FullTour && SectionIndex + 1 < Tour.FullTour.Length));
    internal bool HasPrevious => Current != null && (Index > 0 || (FullTour && SectionIndex > 0));
    private bool running;
    private bool restart;
    private bool enterAtEnd;

    internal bool Guides(TutorialSection section) =>
        restart || running || (preferences.StartOnMain && section == Tour.Main);

    internal bool RestartRequested => restart;

    internal void ResumeAt(TutorialStep step)
    {
        if (running && !restart) positions[step.Section] = step.Order;
    }

    internal bool German => preferences.German;
    internal bool ShowHint { get; private set; }
    internal int Index { get; private set; }
    internal int Count => available.Count;
    internal TutorialStep? Current => running && RequestedTab == null && Count > 0 ? available[Index] : null;
    internal bool NeedsTargets => running || restart || preferences.StartOnMain;

    internal void ToggleLanguage()
    {
        preferences.German = !preferences.German;
        save();
    }

    internal void Restart(bool fullTour = false)
    {
        positions.Clear();
        available.Clear();
        FullTour = fullTour;
        RequestedTab = fullTour ? Tour.Main : null;
        running = enterAtEnd = false;
        restart = true;
        ShowHint = false;
    }

    internal void SelectSection(TutorialSection section, Predicate<TutorialStep> present,
        IReadOnlyList<TutorialStep>? layout = null)
    {
        // Nested tab bars can submit several intermediate tabs before SetSelected takes effect.
        if (RequestedTab != null && section != RequestedTab) return;
        RequestedTab = null;
        available.Clear();
        if (!Guides(section)) return;

        // Keep the same step across layout changes. If hidden, use the next visible step.
        int order = restart ? 0 : positions.GetValueOrDefault(section);
        Index = 0;
        foreach (var step in layout ?? section.Steps)
        {
            if (step.Order == order) Index = available.Count;
            if (present(step)) available.Add(step);
        }
        if (Count == 0) return;

        if (preferences.StartOnMain)
        {
            preferences.StartOnMain = false;
            save();
        }

        running = true;
        SectionIndex = Array.IndexOf(Tour.FullTour, section);
        ShowHint = false;
        restart = false;
        Index = enterAtEnd ? Count - 1 : Math.Min(Index, Count - 1);
        enterAtEnd = false;
        positions[section] = available[Index].Order;
    }

    internal void Previous()
    {
        if (Current is not { } step) return;
        if (Index > 0)
            positions[step.Section] = available[--Index].Order;
        else if (FullTour && SectionIndex > 0)
        {
            enterAtEnd = true;
            RequestedTab = Tour.FullTour[SectionIndex - 1];
        }
    }

    internal void Next()
    {
        if (Current is not { } step) return;
        if (Index + 1 < Count)
        {
            positions[step.Section] = available[++Index].Order;
            return;
        }

        if (FullTour && SectionIndex + 1 < Tour.FullTour.Length)
        {
            RequestedTab = Tour.FullTour[SectionIndex + 1];
            positions.Remove(RequestedTab);
            return;
        }

        // Paused sections belong to this run. Finish must not start another tour.
        Stop();
    }

    internal void Stop()
    {
        positions.Clear();
        RequestedTab = null;
        running = restart = enterAtEnd = FullTour = false;
        ShowHint = !preferences.HintShown;
    }

    internal void MarkHintShown()
    {
        if (preferences.HintShown) return;
        preferences.HintShown = true;
        save();
    }

    internal void DismissHint() => ShowHint = false;
}
