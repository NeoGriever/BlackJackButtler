using System;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.Gui.PartyFinder.Types;
using ECommons.Automation.UIInput;
using ECommons.DalamudServices;
using ECommons.UIHelpers.AddonMasterImplementations;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using static ECommons.GenericHelpers;
using Agent = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentLookingForGroup;

namespace BlackJackButtler;

internal sealed unsafe class PartyFinderRecruitment
{
    private const ushort NoPassword = 10000; // Native sentinel. 0000 is a numeric entry.
    private const Agent.Language Languages = Agent.Language.Japanese | Agent.Language.English
        | Agent.Language.German | Agent.Language.French;

    private enum Step { Idle, OpenForm, Configure, AwaitType, ResetRoles, Submit, AwaitListing, OpenDetails, EndListing, AwaitEnd }
    private PartyFinderDebug? trace;
    private Step step;
    private int validFrames;
    private long settleUntil;

    private long deadline;
    private bool myWorldOnly;
    private ushort password;
    private PartyFinderRaid? raid;
    private bool closeFinder;

    private bool loggedForm;

    private void Transition(Step next)
    {
        trace?.Write($"STEP {step} -> {next}");
        step = next;
        loggedForm = false;
    }

    private void Finish(string result)
    {
        trace?.Finish($"{result} (step={step})");
        trace = null;
        step = Step.Idle;
        password = NoPassword;
    }

    internal void Cancel() => Finish("CANCEL plugin disposed");

    private void Wait(string reason) => trace?.Wait($"{step}: {reason}");

    internal static bool IsRecruiting => Svc.Condition[ConditionFlag.UsingPartyFinder];
    internal bool IsBusy => step != Step.Idle;
    private int RecruitmentTypeIndex => raid == null ? 0 : 1;

    internal void Start(PartyFinderSettings settings, bool timer)
    {
        if (IsBusy) return;
        trace = new PartyFinderDebug();
        try
        {
            trace.Write($"START source={(timer ? "timer" : "button")} BJB={typeof(Plugin).Assembly.GetName().Version} " +
                $"alliance={settings.Alliance} requestedDuty={settings.RaidId} worldOnly={settings.MyWorldOnly} private={settings.UsePassword}");
            if (IsRecruiting) { Finish("SKIP already recruiting"); return; }
            BeginRecruitment(settings);
        }
        catch (Exception ex) { FailException(ex); }
    }

    private void BeginRecruitment(PartyFinderSettings settings)
    {
        // Freeze the settings for the entire multi-frame submission.
        password = NoPassword;
        if (settings.UsePassword && !settings.TryGetPassword(out password))
        {
            Fail("Enter a four-digit password in Settings > PF.");
            return;
        }
        myWorldOnly = settings.MyWorldOnly;
        raid = settings.Alliance ? PartyFinderRaid.Selected(settings.RaidId) : null;
        if (settings.Alliance && raid == null)
        {
            Fail("No alliance raid is available. Check Settings > PF.");
            return;
        }
        trace?.Write($"Resolved type={RecruitmentTypeIndex} duty={raid?.DutyId ?? 0} name={raid?.Name ?? "none"} highEnd={raid?.HighEnd} " +
            $"fallback={raid != null && settings.RaidId != raid.DutyId} partySize={Plugin.PartyList.Length}");
        OpenFinder(Step.OpenForm);
    }

    internal void Stop()
    {
        if (IsBusy || !IsRecruiting) return;
        OpenFinder(Step.OpenDetails);
    }

    private void OpenFinder(Step firstStep)
    {
        var agent = Agent.Instance();
        trace?.Write($"Finder agent={agent != null} loggedIn={Plugin.ClientState.IsLoggedIn}");
        if (agent == null || !Plugin.ClientState.IsLoggedIn || (!agent->IsAgentActive() && !agent->IsActivatable()))
        {
            Fail("Party Finder is unavailable.");
            return;
        }

        if (TryGetAddonMaster<AddonMaster.LookingForGroupCondition>(out var draft) && draft.IsAddonReady)
        {
            Fail("Close the existing recruitment form first.");
            return;
        }

        deadline = Environment.TickCount64 + 10000;
        Transition(firstStep);
        closeFinder = firstStep == Step.OpenForm || !agent->IsAgentActive();
        trace?.Write($"No existing form. Finder active={agent->IsAgentActive()} closeOnSuccess={closeFinder} timeout=10000ms");
        if (!agent->IsAgentActive())
        {
            trace?.Write("Show finder agent");
            agent->Show();
        }
    }

    internal void Update()
    {
        if (step == Step.Idle) return;
        trace?.Tick();
        try { Advance(); }
        catch (Exception ex) { FailException(ex); }
    }

    private void FailException(Exception ex)
    {
        trace?.Write($"EXCEPTION {ex.GetType().Name} {ex.StackTrace}");
        Fail($"Unexpected Party Finder error ({step}).");
    }

    private void Advance()
    {
        if (!Plugin.ClientState.IsLoggedIn)
        {
            Finish("CANCEL logged out");
            return;
        }

        var stopping = step is Step.OpenDetails or Step.EndListing or Step.AwaitEnd;
        if (IsRecruiting != stopping)
        {
            if (!stopping && step != Step.AwaitListing)
            {
                Finish("ABORT recruitment became active before submission");
                return;
            }
            trace?.Write("Game confirmed recruitment. Check whether finder needs closing.");
            // Only close the finder after the game confirms our action.
            if (closeFinder && step is Step.AwaitListing or Step.AwaitEnd)
            {
                var finderAgent = Agent.Instance();
                if (finderAgent != null && finderAgent->IsAgentActive())
                {
                    trace?.Write("Hide finder agent");
                    finderAgent->Hide();
                }
            }
            Finish("SUCCESS recruitment confirmed");
            return;
        }

        if (Environment.TickCount64 >= deadline)
        {
            Fail($"Recruitment timed out ({step}).");
            return;
        }

        if (step is Step.AwaitListing or Step.AwaitEnd)
        {
            Wait("waiting for UsingPartyFinder condition to change");
            return;
        }
        var agent = Agent.Instance();
        if (agent == null) { Wait("finder agent missing"); return; }

        if (stopping && TryGetAddonMaster<AddonMaster.LookingForGroupDetail>(out var details) && details.IsAddonReady)
        {
            // The very same button sends a /tell when viewing somebody else's listing.
            var end = details.TellEndButton;
            if (end == null || end->ButtonTextNode == null || !end->IsEnabled
                || end->OwnerNode == null || !end->OwnerNode->AtkResNode.IsVisible()) return;
            var label = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Addon>().GetRow(2221).Text.ExtractText();
            if (label.Length == 0 || !string.Equals(end->ButtonTextNode->NodeText.ToString().Trim(), label.Trim(), StringComparison.Ordinal))
            {
                Fail("Close the other Party Finder listing first.");
                return;
            }
            if (details.TellEnd()) step = Step.AwaitEnd;
            return;
        }
        if (step == Step.EndListing) return;

        if (step is Step.OpenForm or Step.OpenDetails)
        {
            if (!TryGetAddonMaster<AddonMaster.LookingForGroup>(out var finder) || !finder.IsAddonReady)
            { Wait("LookingForGroup not ready"); return; }
            if (finder.RecruitMembersButton == null || !finder.RecruitMembersButton->IsEnabled)
            { Wait("finder recruitment button missing or disabled"); return; }
            if (!stopping) ApplyCriteria(agent);
            trace?.Write("Click Recruit Members");
            if (finder.RecruitMembersOrDetails()) Transition(stopping ? Step.EndListing : Step.Configure);
            else Wait("click rejected");
            return;
        }

        if (!TryGetAddonByName<AddonLookingForGroupCondition>("LookingForGroupCondition", out var form)
            || !IsAddonReady(&form->AtkUnitBase))
        {
            validFrames = 0;
            Wait("LookingForGroupCondition not ready");
            return;
        }

        if (step is Step.Configure or Step.AwaitType)
        {
            // The form can retain the previous recruitment type despite NumberOfGroups.
            var type = form->RecruitmentType[RecruitmentTypeIndex].Value;
            if (type == null) { Wait("type selector missing"); return; }
            if (step == Step.Configure && !loggedForm) Snapshot(agent, form, "initial form");
            if (!type->IsSelected)
            {
                if (step == Step.AwaitType) { Wait($"type {RecruitmentTypeIndex} not selected yet"); return; }
                var node = type->OwnerNode;
                if (node == null || !node->IsVisible() || !type->IsEnabled
                    || !node->IsEventRegistered(AtkEventType.ButtonClick))
                { Wait($"type node={node != null} visible={node != null && node->IsVisible()} enabled={type->IsEnabled} click={node != null && node->IsEventRegistered(AtkEventType.ButtonClick)}"); return; }
                trace?.Write($"Activate radio index={RecruitmentTypeIndex}");
                if (!type->SetActive()) { Wait("SetActive rejected"); return; }

                // A native click selects the radio group, then tells the form to rebuild its fields.
                var click = new AtkEventDispatcher.Event();
                click.State.EventType = AtkEventType.ButtonClick;
                Transition(Step.AwaitType);
                trace?.Write("Dispatch recruitment type ButtonClick");
                node->DispatchEvent(&click);
                return;
            }

            Snapshot(agent, form, "type selected");
            ApplyCriteria(agent);
            trace?.Write("PopulateRecruitmentCriteriaPopup(false, false)");
            agent->PopulateRecruitmentCriteriaPopup(false, false);
            validFrames = 0;
            Transition(Step.ResetRoles);
            return;
        }

        // The native popup does not always refresh role restrictions from SlotFlags.
        var roles = form->RemoveRoleRestrictionsCheckBox;
        var checkRoles = raid == null || (roles != null && roles->OwnerNode != null
            && roles->OwnerNode->AtkResNode.IsVisible() && roles->IsEnabled);
        if (checkRoles && roles == null) { Wait("role checkbox missing"); return; }
        if (step == Step.ResetRoles)
        {
            if (!loggedForm)
            {
                Snapshot(agent, form, "after population");
                trace?.Write($"Check role restrictions={checkRoles}");
            }
            if (checkRoles && !roles->IsChecked)
            {
                var node = roles->OwnerNode;
                if (!roles->IsEnabled || node == null || !node->AtkResNode.IsVisible()
                    || node->AtkResNode.AtkEventManager.Event == null)
                { Wait("role checkbox not clickable"); return; }

                // ECommons dispatches the event to the addon. A normal UI click
                // also toggles the checkbox itself before the addon reads it.
                trace?.Write("Set remove-role-restrictions checkbox and dispatch click");
                roles->SetChecked(true);
                roles->ClickCheckBox(&form->AtkUnitBase);
            }
            settleUntil = Environment.TickCount64 + 750;
            Transition(Step.Submit);
            return;
        }

        var mismatch = checkRoles && !roles->IsChecked ? "role restrictions" : FindMismatch(agent, form);
        if (mismatch != null)
        {
            validFrames = 0;
            Wait($"criteria mismatch: {mismatch}");
            if (Environment.TickCount64 < settleUntil) return;
            Snapshot(agent, form, "validation failed");
            Fail($"Recruitment setting not applied: {mismatch}.");
            return;
        }

        var button = form->RecruitMembersButton;
        if (button == null || !button->IsEnabled || button->OwnerNode == null
            || !button->OwnerNode->AtkResNode.IsVisible()
            || button->OwnerNode->AtkResNode.AtkEventManager.Event == null)
        {
            validFrames = 0;
            Wait($"submit button present={button != null} enabled={button != null && button->IsEnabled} " +
                $"visible={button != null && button->OwnerNode != null && button->OwnerNode->AtkResNode.IsVisible()} " +
                $"event={button != null && button->OwnerNode != null && button->OwnerNode->AtkResNode.AtkEventManager.Event != null}");
            return;
        }
        // A type switch can rebuild the form over several frames.
        if (++validFrames < 2) { Wait("first valid frame, rechecking before submit"); return; }
        Snapshot(agent, form, "validated before submit");
        Transition(Step.AwaitListing);
        trace?.Write("Click form Recruit Members");
        button->ClickAddonButton(&form->AtkUnitBase);
    }

    private Agent.DutyCategory Category => raid == null ? Agent.DutyCategory.None
        : raid.HighEnd ? Agent.DutyCategory.HighEndDuty : Agent.DutyCategory.Raids;

    private static readonly ulong AnyJob = GetAnyJob();

    private static ulong GetAnyJob()
    {
        ulong flags = 0;
        foreach (var job in Enum.GetValues<JobFlags>()) flags |= (ulong)job;
        return flags;
    }

    private void ApplyCriteria(Agent* agent)
    {
        ref var info = ref agent->StoredRecruitmentInfo;
        trace?.Write($"Apply criteria: previous groups={info.NumberOfGroups} category={info.SelectedCategory} duty={info.SelectedDutyId}");
        info.NumberOfGroups = (byte)(raid == null ? 1 : 3);
        info.NumberOfSlotsInMainParty = 8;
        info.SelectedCategory = Category;
        info.SelectedDutyId = raid?.DutyId ?? 0;
        info.Objective = Agent.Objective.None;
        info.CompletionStatus = Agent.CompletionStatus.None;
        info.DutyFinderSettingFlags = Agent.DutyFinderSetting.None;
        info.LootRule = Agent.LootRule.Normal;
        info.BeginnerFriendly = 0;
        info.OnePlayerPerJob = 0;
        agent->AvgItemLvEnabled = 0;
        info.Comment.Clear();
        info.LimitRecruitingToWorld = (byte)(myWorldOnly ? 0 : 1); // Inverse of the checkbox.
        info.Password = password;
        info.LanguageFlags = Languages;

        trace?.Write($"Set groups={info.NumberOfGroups} slots=8 category={Category} duty={info.SelectedDutyId} languages={Languages} " +
            $"worldFlag={info.LimitRecruitingToWorld} private={password != NoPassword} objective=none completion=none flags=none " +
            "loot=normal beginner=off uniqueJobs=off itemLevel=off comment=cleared");
        for (int i = 0; i < info.NumberOfGroups * 8; i++)
        {
            bool free = info.MemberContentIds[i] == 0;
            trace?.Write($"slot {i + 1:D2}: flags={info.SlotFlags[i]:X} " + (free ? $"set any job {AnyJob:X}" : "occupied, unchanged"));
            if (free) info.SlotFlags[i] = AnyJob;
        }
    }

    private static bool Active(AtkComponentCheckBox* box) =>
        box != null && box->OwnerNode != null && box->OwnerNode->AtkResNode.IsVisible() && box->IsEnabled;

    private static string Check(AtkComponentCheckBox* box) => box == null ? "missing"
        : $"{box->IsChecked}({(Active(box) ? "active" : "inactive")})";

    private static int Selection(AtkComponentDropDownList* list) =>
        list == null || list->List == null ? -1 : list->GetSelectedItemIndex();

    private void Snapshot(Agent* agent, AddonLookingForGroupCondition* form, string phase)
    {
        if (trace == null) return;
        loggedForm = true;
        ref var info = ref agent->StoredRecruitmentInfo;
        trace.Write($"SNAPSHOT {phase} groups={info.NumberOfGroups} slots={info.NumberOfSlotsInMainParty} " +
            $"category={info.SelectedCategory} duty={info.SelectedDutyId} objective={info.Objective} completion={info.CompletionStatus} " +
            $"flags={info.DutyFinderSettingFlags} loot={info.LootRule} beginner={info.BeginnerFriendly} uniqueJobs={info.OnePlayerPerJob} " +
            $"itemLevelEnabled={agent->AvgItemLvEnabled} worldFlag={info.LimitRecruitingToWorld} languages={info.LanguageFlags} passwordMatches={info.Password == password}");
        // Duties may exclude some jobs even with role restrictions removed.
        for (int slot = 0; slot < Math.Min(info.NumberOfGroups * 8, info.SlotFlags.Length); slot++)
            if (info.MemberContentIds[slot] == 0 && (info.SlotFlags[slot] & AnyJob) != AnyJob)
                trace.Write($"Free slot {slot + 1} differs from any-job mask: {info.SlotFlags[slot]:X}");
        int i = 0;
        foreach (var radio in form->RecruitmentType)
        {
            var type = radio.Value;
            trace.Write($"type[{i++}] present={type != null} selected={type != null && type->IsSelected} enabled={type != null && type->IsEnabled}");
        }
        trace.Write($"UI indices category={Selection(form->DutyCategoryDropDown)} duty={Selection(form->DutyDropDown)} " +
            $"objective={Selection(form->ObjectiveDropDown)} completion={Selection(form->CompletionStatusDropDown)} loot={Selection(form->LootRulesDropDown)}");
        trace.Write($"UI private={Check(form->FormPrivatePartyCheckbox)} worldOnly={Check(form->LimitToWorldServerCheckbox)} " +
            $"passwordMatches={password == NoPassword || (form->PasswordNumericInput != null && form->PasswordNumericInput->Value == password)} " +
            $"commentEmpty={form->CommentTextInput != null && form->CommentTextInput->RawString.Length == 0}");
        trace.Write($"UI roles={Check(form->RemoveRoleRestrictionsCheckBox)} uniqueJobs={Check(form->OnePlayerPerJobCheckbox)} " +
            $"unselectClasses={Check(form->UnselectClassesCheckbox)} itemLevel={Check(form->AvgItemLevelCheckbox)} " +
            $"beginner={Check(form->BeginnersWelcomeCheckBox)} recordable={Check(form->RecordableCheckBox)} " +
            $"completion={Check(form->CompletionStatusCheckBox)} unrestricted={Check(form->UnrestrictedPartyCheckBox)} " +
            $"minimumLevel={Check(form->MinimumItemLevelCheckBox)} silenceEcho={Check(form->SilenceEchoCheckbox)}");
        i = 0;
        foreach (var language in form->Languages) trace.Write($"language[{i++}]={Check(language.Value)}");
    }

    private string? FindMismatch(Agent* agent, AddonLookingForGroupCondition* form)
    {
        ref var info = ref agent->StoredRecruitmentInfo;
        if (info.NumberOfGroups != (raid == null ? 1 : 3) || info.NumberOfSlotsInMainParty != 8) return "party size";
        if (info.SelectedCategory != Category || info.SelectedDutyId != (raid?.DutyId ?? 0)) return "stored category or duty";
        if (info.Objective != Agent.Objective.None || info.CompletionStatus != Agent.CompletionStatus.None) return "objective or completion";
        if (info.DutyFinderSettingFlags != Agent.DutyFinderSetting.None) return "duty finder flags";
        if (info.LootRule != Agent.LootRule.Normal) return "loot rule";
        if (info.BeginnerFriendly != 0 || info.OnePlayerPerJob != 0 || agent->AvgItemLvEnabled != 0) return "party requirements";
        if (info.LimitRecruitingToWorld != (myWorldOnly ? 0 : 1)) return "stored world restriction";
        if (info.Password != password) return "stored password";
        if (info.LanguageFlags != Languages) return "stored languages";

        static bool Unexpected(AtkComponentCheckBox* box) => Active(box) && box->IsChecked;
        if (Unexpected(form->OnePlayerPerJobCheckbox)) return "one player per job";
        if (Unexpected(form->AvgItemLevelCheckbox)) return "item level";
        if (Unexpected(form->BeginnersWelcomeCheckBox)) return "beginners welcome";
        if (Unexpected(form->CompletionStatusCheckBox)) return "completion status";
        if (Unexpected(form->UnrestrictedPartyCheckBox)) return "unrestricted party";
        if (Unexpected(form->MinimumItemLevelCheckBox)) return "minimum item level";
        if (Unexpected(form->SilenceEchoCheckbox)) return "silence echo";
        if (Unexpected(form->RecordableCheckBox)) return "recording";
        if (Unexpected(form->UnselectClassesCheckbox)) return "class restrictions";
        if (Selection(form->LootRulesDropDown) > 0) return "loot rule selection";
        var type = form->RecruitmentType[RecruitmentTypeIndex].Value;
        if (type == null || !type->IsSelected)
            return raid == null ? "normal party" : "alliance";
        var category = Selection(form->DutyCategoryDropDown);
        if (category < 0 || (raid == null && category != 0))
            return "duty category";
        if (raid != null)
        {
            var duty = form->DutyDropDown;
            if (agent->StoredRecruitmentInfo.SelectedDutyId != raid.DutyId || duty == null || duty->List == null)
                return "alliance raid";
            var index = duty->GetSelectedItemIndex();
            if (index < 0 || index >= duty->List->GetItemCount()
                || !duty->List->GetItemLabel(index).ToString().Contains(raid.Name, StringComparison.OrdinalIgnoreCase))
                return $"alliance raid ({raid.Name})";
        }
        if (Selection(form->ObjectiveDropDown) != 0)
            return "objective";
        if (form->CommentTextInput == null || form->CommentTextInput->RawString.Length != 0)
            return "empty comment";
        if (form->FormPrivatePartyCheckbox == null || form->FormPrivatePartyCheckbox->IsChecked != (password != NoPassword))
            return "private party";
        if (form->LimitToWorldServerCheckbox == null || form->LimitToWorldServerCheckbox->IsChecked != myWorldOnly)
            return "world restriction";
        if (password != NoPassword && (form->PasswordNumericInput == null || form->PasswordNumericInput->Value != password))
            return "password";
        foreach (var language in form->Languages)
            if (language.Value == null || !language.Value->IsChecked) return "languages";
        return null;
    }

    private void Fail(string message)
    {
        Plugin.Log.Warning($"Party Finder ({step}): {message}");
        Finish($"ERROR {message}");
        Plugin.ChatGui.PrintError($"[BJB] Party Finder: {message}");
    }
}
