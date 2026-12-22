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
    private Step step;
    private long deadline;
    private bool myWorldOnly;
    private ushort password;
    private PartyFinderRaid? raid;
    private bool closeFinder;

    internal static bool IsRecruiting => Svc.Condition[ConditionFlag.UsingPartyFinder];
    internal bool IsBusy => step != Step.Idle;
    private int RecruitmentTypeIndex => raid == null ? 0 : 1;

    internal void Start(PartyFinderSettings settings)
    {
        if (IsBusy || IsRecruiting) return;
        // Freeze the settings for the entire multi-frame submission.
        password = NoPassword;
        if (settings.UsePassword && !settings.TryGetPassword(out password))
        {
            Fail("Enter a four-digit password in Settings > PF.");
            return;
        }
        myWorldOnly = settings.MyWorldOnly;
        raid = settings.Alliance ? PartyFinderRaid.Selected(settings.RaidId) : null;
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
        step = firstStep;
        closeFinder = firstStep == Step.OpenForm || !agent->IsAgentActive();
        if (!agent->IsAgentActive()) agent->Show();
    }

    internal void Update()
    {
        if (step == Step.Idle) return;
        if (!Plugin.ClientState.IsLoggedIn)
        {
            step = Step.Idle;
            return;
        }

        var stopping = step is Step.OpenDetails or Step.EndListing or Step.AwaitEnd;
        if (IsRecruiting != stopping)
        {
            // Only close the finder after the game confirms our action.
            if (closeFinder && step is Step.AwaitListing or Step.AwaitEnd)
            {
                var finderAgent = Agent.Instance();
                if (finderAgent != null && finderAgent->IsAgentActive())
                    finderAgent->Hide();
            }
            step = Step.Idle;
            return;
        }

        if (Environment.TickCount64 >= deadline)
        {
            Fail($"Recruitment timed out ({step}).");
            return;
        }

        if (step is Step.AwaitListing or Step.AwaitEnd) return;
        var agent = Agent.Instance();
        if (agent == null) return;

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
            if (!TryGetAddonMaster<AddonMaster.LookingForGroup>(out var finder)
                || !finder.IsAddonReady || finder.RecruitMembersButton == null || !finder.RecruitMembersButton->IsEnabled) return;
            if (!stopping) ApplyCriteria(agent);
            if (finder.RecruitMembersOrDetails()) step = stopping ? Step.EndListing : Step.Configure;
            return;
        }

        if (!TryGetAddonByName<AddonLookingForGroupCondition>("LookingForGroupCondition", out var form)
            || !IsAddonReady(&form->AtkUnitBase)) return;

        if (step is Step.Configure or Step.AwaitType)
        {
            // The form can retain the previous recruitment type despite NumberOfGroups.
            var type = form->RecruitmentType[RecruitmentTypeIndex].Value;
            if (type == null) return;
            if (!type->IsSelected)
            {
                if (step == Step.AwaitType) return;
                var node = type->OwnerNode;
                if (node == null || !node->IsVisible() || !type->IsEnabled
                    || !node->IsEventRegistered(AtkEventType.ButtonClick) || !type->SetActive()) return;

                // A native click selects the radio group, then tells the form to rebuild its fields.
                var click = new AtkEventDispatcher.Event();
                click.State.EventType = AtkEventType.ButtonClick;
                step = Step.AwaitType;
                node->DispatchEvent(&click);
                return;
            }

            ApplyCriteria(agent);
            agent->PopulateRecruitmentCriteriaPopup(false, false);
            step = Step.ResetRoles;
            return;
        }

        // The native popup does not always refresh role restrictions from SlotFlags.
        var roles = form->RemoveRoleRestrictionsCheckBox;
        var checkRoles = raid == null || (roles != null && roles->OwnerNode != null
            && roles->OwnerNode->AtkResNode.IsVisible() && roles->IsEnabled);
        if (checkRoles && roles == null) return;
        if (step == Step.ResetRoles)
        {
            if (checkRoles && !roles->IsChecked)
            {
                var node = roles->OwnerNode;
                if (!roles->IsEnabled || node == null || !node->AtkResNode.IsVisible()
                    || node->AtkResNode.AtkEventManager.Event == null) return;

                // ECommons dispatches the event to the addon. A normal UI click
                // also toggles the checkbox itself before the addon reads it.
                roles->SetChecked(true);
                roles->ClickCheckBox(&form->AtkUnitBase);
            }
            step = Step.Submit;
            return;
        }

        if (checkRoles && !roles->IsChecked)
        {
            Fail("Could not reset the free slots to any role.");
            return;
        }

        var button = form->RecruitMembersButton;
        if (button == null || !button->IsEnabled || button->OwnerNode == null
            || !button->OwnerNode->AtkResNode.IsVisible()
            || button->OwnerNode->AtkResNode.AtkEventManager.Event == null) return;

        var mismatch = FindMismatch(agent, form);
        if (mismatch != null)
        {
            Fail($"Recruitment setting not applied: {mismatch}.");
            return;
        }

        // Use the form's own button instead of a fixed UI node ID.
        step = Step.AwaitListing;
        button->ClickAddonButton(&form->AtkUnitBase);
    }

    private void ApplyCriteria(Agent* agent)
    {
        ref var info = ref agent->StoredRecruitmentInfo;
        info.NumberOfGroups = (byte)(raid == null ? 1 : 3);
        info.NumberOfSlotsInMainParty = 8;
        info.SelectedCategory = raid == null ? Agent.DutyCategory.None
            : raid.HighEnd ? Agent.DutyCategory.HighEndDuty : Agent.DutyCategory.Raids;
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

        ulong anyJob = 0;
        foreach (var job in Enum.GetValues<JobFlags>()) anyJob |= (ulong)job;
        for (int i = 0; i < info.NumberOfGroups * info.NumberOfSlotsInMainParty; i++)
            if (info.MemberContentIds[i] == 0) info.SlotFlags[i] = anyJob;
    }

    private string? FindMismatch(Agent* agent, AddonLookingForGroupCondition* form)
    {
        var type = form->RecruitmentType[RecruitmentTypeIndex].Value;
        if (type == null || !type->IsSelected)
            return raid == null ? "normal party" : "alliance";
        if (raid == null && (form->DutyCategoryDropDown == null || form->DutyCategoryDropDown->GetSelectedItemIndex() != 0))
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
        if (form->ObjectiveDropDown == null || form->ObjectiveDropDown->GetSelectedItemIndex() != 0)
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
        step = Step.Idle;
        Plugin.ChatGui.PrintError($"[BJB] Party Finder: {message}");
    }
}
