# BlackJack Buttler

**Version 2.0.3.0** | [Release notes](changelog.md) | [Project Discord](https://discord.gg/HBh4nSbuJp) | [Buy Me a Coffee](https://buymeacoffee.com/mindconstructor)

Learn to deal with BJB at the [Blackjack Academy venue](https://ffxivvenues.com/venue/XRwvJ3Dbm5xS) in Golem, Shirogane, Ward 14, Plot 15, or [join their Discord](https://discord.com/invite/ZdmeUcNqz).

BlackJack Buttler (BJB) is a Dalamud plugin for blackjack dealers in Final Fantasy XIV. It reads dice rolls and trades, tracks each hand and bank, sends table messages and helps you pay players. You decide when to deal manually and which actions BJB can take from chat.

**New dealer?** Start with [BJB First Day](#15-bjb-first-day), then follow [your first round](#16-your-first-round). **Running a venue?** Set [bet limits](#113-betting-and-vip-limits), check [Party Finder](#26-party-finder) and schedule your shift with the [Club Assistant](#214-club-assistant).

**Upgrading from 2.0.0.7?** Your current setup stays in place. The [navigation guide](#13-user-levels) shows where tools moved. See [what changed](#201-upgrading-to-2030) before applying a bundled preset.

## Table of Contents

| Chapter | Sections |
|---|---|
| [1 Getting Started](#1-getting-started) | [1.1 Installation](#11-installation), [1.2 Opening the Plugin](#12-opening-the-plugin), [1.3 User Levels](#13-user-levels), [1.4 Title Bar Tools](#14-title-bar-tools), [1.5 BJB First Day](#15-bjb-first-day), [1.6 Your First Round](#16-your-first-round) |
| [2 Main Game Page](#2-main-game-page) | [2.1 Group Detector](#21-group-detector), [2.2 Auto Toggles](#22-auto-toggles), [2.3 Dealer Section](#23-dealer-section), [2.4 Player Table](#24-player-table), [2.5 Game Phases](#25-game-phases), [2.6 Party Finder](#26-party-finder), [2.7 Emergency and Utility Controls](#27-emergency-and-utility-controls), [2.8 Status Bar and News Ticker](#28-status-bar-and-news-ticker) |
| [3 Player Actions](#3-player-actions) | [3.1 Hit](#31-hit), [3.2 Stand](#32-stand), [3.3 Double Down](#33-double-down), [3.4 Split](#34-split), [3.5 Charlie](#35-charlie), [3.6 Triple Down](#36-triple-down), [3.7 Imaginary Players (Ghosts)](#37-imaginary-players-ghosts) |
| [4 Betting and Bank](#4-betting-and-bank) | [4.1 Bet Limits](#41-bet-limits), [4.2 Bank Input and Trade Detection](#42-bank-input-and-trade-detection), [4.3 Ghost Bank Routing](#43-ghost-bank-routing), [4.4 Bank Tell and Withdrawals](#44-bank-tell-and-withdrawals) |
| [5 Payouts](#5-payouts) | [5.1 Pay Out Button](#51-pay-out-button), [5.2 Payout Management](#52-payout-management), [5.3 Payout Helper](#53-payout-helper), [5.4 Bank to Tips](#54-bank-to-tips) |
| [6 Round History](#6-round-history) | [6.1 Timeline and Snapshots](#61-timeline-and-snapshots), [6.2 Rewinding](#62-rewinding), [6.3 Session Recovery](#63-session-recovery) |
| [7 Backup Viewer](#7-backup-viewer) | External tools |
| [8 Statistics](#8-statistics) | [8.1 Bank Session](#81-bank-session), [8.2 Round Log](#82-round-log), [8.3 User Statistics](#83-user-statistics) |
| [9 Notepad](#9-notepad) | Notes and Messenger |
| [10 Settings Guide](#10-settings-guide) | [10.1 User Level](#101-user-level), [10.2 Main View and Navigation](#102-main-view-and-navigation), [10.3 Command Speed and Recall Unlock](#103-command-speed-and-recall-unlock), [10.4 Bet Limits](#104-bet-limits), [10.5 Button Style](#105-button-style) |
| [11 Settings Reference](#11-settings-reference) | [11.1 Gameplay Rules](#111-gameplay-rules), [11.2 Automation](#112-automation), [11.3 Betting and VIP Limits](#113-betting-and-vip-limits), [11.4 Table Layout](#114-table-layout), [11.5 Visual Settings](#115-visual-settings), [11.6 System Settings](#116-system-settings), [11.7 Player Sounds](#117-player-sounds), [11.8 Short Results](#118-short-results) |
| [12 Messages](#12-messages) | [12.1 Message Batches](#121-message-batches), [12.2 Selection Modes](#122-selection-modes), [12.3 Standard vs Custom Batches](#123-standard-vs-custom-batches), [12.4 Default Batch List](#124-default-batch-list) |
| [13 Commands](#13-commands) | [13.1 Command Groups and Steps](#131-command-groups-and-steps), [13.2 Message References](#132-message-references), [13.3 Context Tokens](#133-context-tokens), [13.4 Processing Pipeline](#134-processing-pipeline), [13.5 Built-in Command Groups](#135-built-in-command-groups), [13.6 Command Line Groups](#136-command-line-groups) |
| [14 Own Buttons](#14-own-buttons) | Custom command shortcuts |
| [15 Draw Logic](#15-draw-logic) | [15.1 Entries and Start Entry](#151-entries-and-start-entry), [15.2 Script Files and Auto-Reload](#152-script-files-and-auto-reload), [15.3 Debug Mode](#153-debug-mode) |
| [16 Presets](#16-presets) | [16.1 Bundled Presets and General Setup](#161-bundled-presets-and-general-setup), [16.2 Preview and Apply](#162-preview-and-apply), [16.3 Save and Share](#163-save-and-share) |
| [17 Regex](#17-regex) | [17.1 Regex Entries](#171-regex-entries), [17.2 SetVariable Mode](#172-setvariable-mode), [17.3 Trigger Actions](#173-trigger-actions), [17.4 Default Patterns](#174-default-patterns) |
| [18 Variables](#18-variables) | [18.1 Variable Syntax](#181-variable-syntax), [18.2 Built-in Variables](#182-built-in-variables), [18.3 Manual Variables](#183-manual-variables) |
| [19 Debug](#19-debug) | [19.1 Debug Mode and Test Data](#191-debug-mode-and-test-data), [19.2 Party Finder Diagnostics](#192-party-finder-diagnostics), [19.3 Log Viewer](#193-log-viewer) |
| [20 Upgrading and Support](#20-upgrading-and-support) | [20.1 Upgrading to 2.0.3.0](#201-upgrading-to-2030), [20.2 Help and Academy](#202-help-and-academy), [20.3 News Feed Format](#203-news-feed-format) |
| [21 Timers](#21-timers) | [21.1 Schedules and Situations](#211-schedules-and-situations), [21.2 Rules and Actions](#212-rules-and-actions), [21.3 Opening a Table on a Schedule](#213-opening-a-table-on-a-schedule), [21.4 Club Assistant](#214-club-assistant) |
| [Appendix](#appendix) | [A - Processing Pipeline Summary](#a---processing-pipeline-summary), [B - Cross-Reference Index](#b---cross-reference-index), [C - Technical Notes](#c---technical-notes) |
| [Commands](#commands) | Chat shortcuts |
| [License](#license) | Repository license |

## 1 Getting Started

### 1.1 Installation

1. In Dalamud settings, open **Experimental** and find **Custom Plugin Repositories**.
2. Add the repository URL below, enable it and save your settings.
3. Open the Dalamud plugin installer, search for **BlackJack Buttler** and install the release.

```text
https://raw.githubusercontent.com/NeoGriever/BlackJackButtler/main/pluginmaster.json
```

BJB includes its own trade support. The optional Dropbox plugin provides another [payout method](#52-payout-management).

### 1.2 Opening the Plugin

Type `/bjb` to open **Main**. Type `/bjb chat` to open the [BJB Messenger](#9-notepad) directly. Opening the window and opening a blackjack table are separate actions. The button labeled **Closed** starts the table.

If you see **RESTORE PREVIOUS SESSION**, [review the saved session](#63-session-recovery) before opening a new table.

### 1.3 User Levels

Choose **Settings > Main > User Level**. The level controls navigation. The same [Settings tabs](#10-settings-guide) are available at all three standard levels.

| Level | Pages |
|---|---|
| Beginner | Main, Settings, Stats and Thanks to |
| Advanced | Beginner pages plus Presets, Timers, Messages and Commands |
| Profi | Advanced pages plus Regex, Draw Logic and Debug |
| Custom | Main plus the pages you select using the navigation edit button |

**Settings > Main > Menu Style** offers **Side** for a left sidebar, **Burger** for a popout menu and **Tabs** for the top bar. Tabs are the default on new installations. [Other Settings](#116-system-settings) can hide **Thanks to** separately.

Looking for [Own Buttons](#14-own-buttons)? Open **Commands**. [Round History](#6-round-history) is under **Stats** and [Variables](#18-variables) is under **Debug**.

### 1.4 Title Bar Tools

| Button | What it opens |
|---|---|
| Question mark | **Full tour** from Main or **This section only** for the open tab |
| Sticky note | [Notepad](#9-notepad) |
| Chat bubble | [BJB Messenger](#9-notepad) for group chat and dice rolls |
| Discord | [Project support](https://discord.gg/HBh4nSbuJp) |
| Coffee | [Buy Me a Coffee](https://buymeacoffee.com/mindconstructor) |

In a tutorial, use **EN/DE** to switch languages. Drag the tutorial by its heading. **Previous** and **Next** move between explanations. **Skip** ends the tour. The full tour temporarily reveals hidden pages without changing your saved navigation. Its examples let you explore tools such as [Timers](#21-timers) without running real actions.

### 1.5 BJB First Day

BJB First Day opens automatically on a fresh installation. To run it again, expand **Settings > System > Other Settings** and select **Launch Setup Assist**. It starts in English. Use **EN/DE** for German.

**Next step** applies the current choices. **Skip** leaves that step unchanged and moves on. **Previous** lets you revisit a page. Closing the window keeps the steps already applied. **Where?** opens the relevant page and outlines the control for three seconds. The page stays open. The guide follows the main window until you drag it elsewhere.

| Step | What you choose |
|---|---|
| 1. Welcome | Review how the guide works. |
| 2. Layout | Choose a menu and the [number of options](#13-user-levels) to display. |
| 3. Automation | Choose [APH, ADD, AR and AC](#22-auto-toggles). Enabling automation checks the standard chat triggers and repairs missing entries. |
| 4. Dealer | Choose the stand total, Soft or Hard, and the [Charlie](#35-charlie) card count. |
| 5. Bets | Pick a default range or select **Custom** to edit **Default** in [Settings > Bet](#113-betting-and-vip-limits). |
| 6. Messages | Compare Fast Message Preset and Quick Play using a sample round. Applying one replaces commands, custom buttons, messages and regexes. Skip this step to keep your edits. |
| 7. Venue | Open the separate [Club Assistant](#214-club-assistant) to prepare a venue schedule and optional limits. |
| 8. Finish | Save the current setup as [General Setup](#161-bundled-presets-and-general-setup). Yes is preselected and replaces an existing preset of that name. |

All four suggested ranges start at 50,000 gil. Choose 500,000 or 1,000,000 as the maximum without VIP. The VIP options pair a 500,000 maximum with 1,000,000 for VIPs or a 1,000,000 maximum with 2,000,000 for VIPs. A venue preset can still override Default.

### 1.6 Your First Round

1. Form a party, or [recruit through PF](#26-party-finder). Confirm the dealer and table rules.
2. On Main, click **Closed**. The button changes to **Open**. Check the [player rows](#24-player-table).
3. Confirm each deposit in **Bank** and each stake in **Bet**. Use **J** to join a player manually. See [Betting and Bank](#4-betting-and-bank).
4. Click **Start New Round** in Dealer Controls. Hover over the disabled button for the reason if the round cannot start.
5. On a new installation, BJB deals the starting hands, responds to [player chat](#174-default-patterns) and draws for the dealer. Watch **Controls** for [manual decisions](#3-player-actions).
6. After settlement, check the banks. Start another round or use [Pay Out](#5-payouts) for a departing player. Finish any trades before closing the table.
7. Click **Open** to close the table. If you started a [bank statistics session](#81-bank-session), stop it separately and copy your report.

For a practice run, use the [Debug test table](#191-debug-mode-and-test-data) before inviting players.

## 2 Main Game Page

### 2.1 Group Detector

**Closed** opens the table, synchronizes your group, captures your facing direction and starts a [player statistics session](#83-user-statistics). **Open** stops group detection and closes the table. Bank tracking has its own [start option](#81-bank-session).

BJB uses the party leader as dealer in a normal party. In an alliance, the local BJB user deals for up to 23 other members. Cross-world groups use the members' home worlds for identification. BJB adjusts party and alliance chat and dice channels at runtime, leaving your [saved commands](#13-commands) intact.

### 2.2 Auto Toggles

Use **Settings > Auto > Enable automation** for the master switch. The buttons on Main control separate tasks.

| Button | Fresh installation | Effect |
|---|---|---|
| APH | On | Deals initial player hands. Players still choose how to play them. |
| ADD | On | Draws for the dealer until the [stand rule](#111-gameplay-rules) is met. |
| AR | On | Reacts to matching player messages. The button requires an enabled player action trigger. |
| AC | Off | Starts the next round after a countdown if the table is ready. |

AR can start a round from ready votes even when AC is off. To control round starts manually, check both **AC** and the **NextRound** triggers in [Regex](#173-trigger-actions). See [automation settings](#112-automation) for timing and group changes.

### 2.3 Dealer Section

The dealer row shows Name, Cards, Points and Dealer Controls. Between rounds, click **Start New Round**. On the dealer turn, choose **Hit** or **Stand** if ADD is off. The popout icon at the right of **Dealer Controls** moves both tables to a [separate window](#114-table-layout).

The [custom button bar](#14-own-buttons) above the table has its own popout control.

### 2.4 Player Table

| Column | How to use it |
|---|---|
| V | Cycle the player's active [VIP tier](#113-betting-and-vip-limits). |
| J | Join or remove a player from the active table. |
| R | Toggle Ready Skip. The player counts as having voted for the next round, including at a solo table. |
| P | Hold a player between rounds, move them to the bench during play or bring them back. Hold Ctrl to reveal **i** for a [linked ghost](#37-imaginary-players-ghosts). |
| Name | Click the name to edit the alias. Use the adjacent [sound selector](#117-player-sounds) for turn notifications. |
| Bank | Unlock manual editing in the column header. **T** sends an individual [Bank Tell](#44-bank-tell-and-withdrawals). |
| Bet | Set the stake. Check a red warning against the current [limits](#41-bet-limits). The max shortcut caps the bet at the available balance. |
| Cards and Points | Review each hand separately after a split. Soft hands show the possible totals. |
| S | Appears when Player Self Rolling is enabled. Choose which players roll their own cards. |
| Controls | Deal a hand, take an action, repeat a state command or pay a player, depending on the phase. |

### 2.5 Game Phases

| Phase | What happens |
|---|---|
| Waiting | Verify players and bets before starting. |
| InitialDeal | The dealer takes an opening card. Player hands follow the configured [dealing order](#111-gameplay-rules). |
| PlayersTurn | Each active hand receives a prompt listing the [available actions](#3-player-actions). |
| DealerTurn | The dealer draws or stands. The [rewind timeline](#62-rewinding) locks after the dealer draws. |
| Payout | BJB evaluates hands, updates balances and sends [result messages](#118-short-results). Use Pay Out to trade a balance back to a player. |

See the [command group reference](#135-built-in-command-groups) for the messages and rolls associated with each phase.

### 2.6 Party Finder

Configure **Settings > PF** before pressing **PF** on Main. Hover over **PF** to check the selected duty, world scope and password status.

| Setting | Default | Effect |
|---|---|---|
| Recruitment | My World | Choose My World or Cross-world. |
| Password | On, `7777` | Enter four digits, including any leading zeros. Turn Password off for a public listing. |
| Alliance | Off | Switch from one party to three parties of eight. |
| Raid | The Labyrinth of the Ancients, if unlocked | The list shows raids unlocked by this character. If the preferred raid is unavailable, BJB selects the first available one. |

With no unlocked raid, the Alliance switch is unavailable. If a saved configuration still requests an alliance, BJB stops and reports the problem instead of opening a normal party.

BJB requests all four game languages and unrestricted roles. It checks the form on two consecutive frames before submitting, including after switching recruitment type. Wait for the game to confirm recruitment. Hold **Ctrl** and click **END** to stop your own listing.

[Scheduled openings](#213-opening-a-table-on-a-schedule) use the same settings. For failed attempts, see [Party Finder diagnostics](#192-party-finder-diagnostics). A full [configuration export](#116-system-settings) includes the password. Shared [presets](#16-presets) omit it.

### 2.7 Emergency and Utility Controls

| Control | Effect |
|---|---|
| STOP | Cancels the running command chain. Messages already sent remain in chat. |
| Ctrl and Shift | Reveals **PANIC** only while the table is open. It takes two confirmations to restore the state before the round. Closing the table cancels pending confirmations. |
| Clear | While closed, clears residual player, dealer and drawing test data after confirmation. |
| BNK | Optional [Bank Tell cycle](#44-bank-tell-and-withdrawals) for active players between rounds. Hidden by default. |
| Facing direction | Adjust the stored rotation used by the table. |
| RESTORE PREVIOUS SESSION | Restores a [saved session](#63-session-recovery) after a restart. |

Confirmation windows let you keep using BJB. Check which table or preset a confirmation refers to before accepting it. PANIC and [rewinding](#62-rewinding) cannot reverse completed trades.

### 2.8 Status Bar and News Ticker

The bottom bar stays visible across pages. It shows the signed manager result, unique players, hands, table time and game phase. Green means zero or positive, orange means negative. Table time reads `--:--:--` while the table is closed or bank statistics are inactive. Click the location to copy the housing address.

The strip above it shows the next countdown and a 24-hour [timer timeline](#21-timers). The orange line marks the current time. Hover for details and scroll for more rows. Filtering the Timers page leaves the timeline unchanged.

The ticker uses the space between the phase and the location when at least 250 pixels are free. It scrolls active messages in random order, separated by `+++`. BJB checks [newsticker.json](newsticker.json) when the window opens and every 30 minutes while open. An unavailable or invalid feed, or a schedule with no current messages, leaves the space empty.

Enable **Settings > System > Other Settings > Disable news ticker** to stop both scrolling and downloads. See [news scheduling](#203-news-feed-format) for the file format.

## 3 Player Actions

The **Controls** column shows the actions available to the current hand. Wait for the running [command chain](#131-command-groups-and-steps) to finish. With [AR](#22-auto-toggles) on, the player can also use [chat commands](#174-default-patterns). Check [Round History](#6-round-history) before correcting a move.

### 3.1 Hit

Draw one card. A total above 21 busts the hand. A total of 21 ends the hand and can trigger the dirty blackjack announcement. Otherwise BJB offers the remaining actions.

### 3.2 Stand

Keep the current total and move to the next hand. The dealer plays after the last active hand.

### 3.3 Double Down

On a two-card hand, double the stake, draw one card and stand. If the bank cannot cover the additional stake, follow the payment prompt. Check the [push refund rule](#111-gameplay-rules) before offering this game.

### 3.4 Split

Separate a pair into two hands and stake the original bet again. Each hand starts with one of the original cards and receives a second card. BJB tracks the hands separately. By default J and J qualify, while J and K require **Identical Split Only** to be off. The [hand limit](#111-gameplay-rules) applies across all splits by the same player.

### 3.5 Charlie

Reach the configured card count without busting. New installations use five cards, instant win and a separate 1.50x Charlie multiplier. Change the count in [BJB First Day](#15-bjb-first-day) or adjust all three options in [Rules](#111-gameplay-rules). The [Charlie Notify](#135-built-in-command-groups) group announces the hand.

### 3.6 Triple Down

With Triple Down enabled, a two-card hand can triple its stake, take two compulsory cards and stand. You can limit the starting score, allow the action after a split and set a separate win multiplier and push refund. Check the [chat triggers](#173-trigger-actions) when adding this option to a custom setup.

### 3.7 Imaginary Players (Ghosts)

Hold **Ctrl** beside the player's Hold or Bench control and click **i**. Each real player can have one linked ghost. It joins immediately as `<FirstName> Ghost` with its own alias, hands, bet and bank.

The owner sends messages and rolls for the ghost on its turn. Tells and physical trades go to the owner. Removing the owner removes the ghost. Taking a ghost with an empty bank out of the round removes it too. See [Ghost Bank Routing](#43-ghost-bank-routing) before moving funds.

## 4 Betting and Bank

### 4.1 Bet Limits

The **Bank** is the player's balance. The **Bet** is the stake for a hand. New installations start at 50,000 to 500,000 gil. Check the active [bet preset and VIP tier](#113-betting-and-vip-limits) if the allowed maximum differs between players.

Use the maximum bet shortcut to stake up to the player's limit or remaining bank, whichever is lower. The Fast Message Preset understands `bet 100k`, `100k bet` and `all in`. The [automation settings](#112-automation) control follow-up tells.

### 4.2 Bank Input and Trade Detection

Confirm the trading partner and amount before completing a trade. BJB uses [trade triggers](#173-trigger-actions) to track the pending exchange and updates the bank on completion. A cancelled trade clears the pending exchange. **Auto Activate Trading Players** can bring a depositing player into the game.

To correct a balance, unlock the **Bank** column in the header, edit the amount and lock it again. Editing the display cannot transfer gil in game. When several dealers share a party, review [detached tracking](#81-bank-session) before accepting trades.

### 4.3 Ghost Bank Routing

With [AR](#22-auto-toggles) enabled, the owner can move funds between the linked accounts. Transfers stop at the available balance and send an updated balance for each account.

| Message | Effect |
|---|---|
| `transfer 25k` | Send up to 25,000 gil to the ghost. |
| `transfer -25k` | Move up to 25,000 gil back to the owner. |
| `transfer half` or `transfer 50%` | Move half the owner's balance to the ghost, rounded down to a multiple of 1,000 gil. |
| `transfer min` or `transfer max` | Top up the ghost to the applicable bet limit. Any surplus stays with the ghost. |

### 4.4 Bank Tell and Withdrawals

Click **T** on a row to report just that account. A player asking for `bank` or `bank please` receives the owner's balance followed by the ghost's balance, if linked. Both tells go to the owner. BJB spaces the messages in the command queue.

With the [standard triggers](#174-default-patterns), `withdraw 25k` requests a partial [payout](#52-payout-management) from the owner's bank. `withdraw everything` and `payout all` include both linked accounts in sequence.

To cycle through active players between rounds, enable **Show BNK cycle button** in [Other Settings](#116-system-settings). The **BNK** button is hidden by default and scheduled for removal. Individual Bank Tells, requests and automatic tells remain available.

## 5 Payouts

### 5.1 Pay Out Button

Settlement updates the table ledger. To return gil, click **Pay Out** on the player's row during the payout phase. Verify the name and balance. A [ghost](#37-imaginary-players-ghosts) pays its real owner.

### 5.2 Payout Management

BJB uses its internal trade support or the active Dropbox integration. It targets the recipient and splits a large balance into trades of up to 1,000,000 gil. Wait for each completed trade to reach the ledger before starting another payout. A balance of 2,300,000 gil takes two trades of 1,000,000 and a final trade of 300,000.

### 5.3 Payout Helper

Watch the remaining balance and current trade amount in **Payout Management**. **Cancel Payout** stops further automatic trades. Check the last completed exchange against the [round log](#82-round-log) and the bank before retrying.

### 5.4 Bank to Tips

During a running [bank session](#81-bank-session), use the Ctrl option when clearing or removing a player to record a donated balance as tips. **Undo** is available for ten seconds. Use [Pay Out](#51-pay-out-button) if the player expects the gil back.

## 6 Round History

### 6.1 Timeline and Snapshots

Open **Stats > Round History** for the last 100 snapshots. Each captures the whole table. Look for the step immediately before an incorrect action and check the other hands too. **Clear History** removes the available rewind points. The [Round Log](#82-round-log) has separate controls.

### 6.2 Rewinding

Select the earlier snapshot and rewind to resume from that point. Rewinding locks once the dealer draws an additional card. If the entire round must be abandoned, review [PANIC](#27-emergency-and-utility-controls). Reconcile any completed trades and explain corrections in chat. Messages already sent stay visible to players.

### 6.3 Session Recovery

After an interruption, check **RESTORE PREVIOUS SESSION** on Main before opening another table. Review the saved players, balances and elapsed session time. Compare them with the last completed exchanges before resuming play. A pending recovery blocks [scheduled table opening](#213-opening-a-table-on-a-schedule) until you restore or dismiss it.

## 7 Backup Viewer

Use the separate [BackupViewer for Windows and Linux](https://github.com/NeoGriever/BlackJackButtler-BackupViewer/releases) to inspect plugin configuration, saved sessions, logs and statistics outside FFXIV. Back up the data before editing it. BJB also offers [configuration export](#116-system-settings), [preset sharing](#16-presets) and [HTML log export](#82-round-log).

## 8 Statistics

### 8.1 Bank Session

Open **Stats** and switch **Stats activated** on at the start of a shift. Switch it off to record the closing time and balance. Opening a table starts [player statistics](#83-user-statistics) separately. To start both together, enable **Start statistics at table open** in [System](#116-system-settings).

Choose the tracking mode before starting. It stays locked during recording.

| Mode | How it counts gil |
|---|---|
| Inventory | Uses your character's balance. Other inventory changes during the shift affect the difference. |
| Detached | Adds deposits from active players and subtracts payouts to them. The internal balance can fall below zero. |

For a shared party, disable **Auto Activate Trading Players** and join blackjack players manually. Detached tracking counts every trade with an active player, including payments intended for another game.

When starting detached tracking manually, **Start new at 0** clears the balance, tips and time. **Continue** resumes the last stopped session and excludes the break from wages. **Cancel** keeps recording off. **Clear Statistics** removes the option to continue and retains the archived report. [Scheduled openings](#213-opening-a-table-on-a-schedule) start fresh when automatic statistics are enabled and preserve running sessions.

Expand **Settings** to adjust the report. **Old Layout** includes corrections for the start time and starting inventory balance.

| Control | How it affects the report |
|---|---|
| Tips | Click the ring to add, hold Shift to subtract or enter a signed amount with **+ Custom**. |
| Cut or Payout % | Calculate the share of positive profit. |
| Wage | Choose Fixed or intervals of 1, 15, 30, 60 or 120 minutes. Up, Down and Even round partial intervals up, down or to the nearest interval. Even rounds halves up. |
| Subtract player banks from profit | Deduct active balances still owed to players. |
| House Bank | Account for the starting float and include it in the return to the manager. Turning it off retains the amount. |
| Hashed Stats | Include a hash in copied output. |

**Result** uses the manager's perspective. **Extra Stats > Profit** shows the opposite sign for the dealer. A manager result of -50,000 gil means a dealer profit of 50,000 gil. Each report has its own **Copy** button.

### 8.2 Round Log

In **Stats > Round Log**, choose **Normal Log** for the game record or **Debug Log** for diagnostics. They have separate numbering. Use **Copy All** or **Export HTML** to keep a record. **Erase Log** clears the normal log after confirmation. Run any [historical analysis](#83-user-statistics) you need first.

### 8.3 User Statistics

Each table opening starts a new player session. Open **Stats > User Statistics** to review individual results. **Analyze** reads older round log entries and checks for duplicates. Historical figures are estimates when logs are incomplete. Use the [bank report](#81-bank-session) to settle a shift.

## 9 Notepad

Open the sticky note in the [title bar](#14-title-bar-tools) to keep table notes handy. The chat bubble opens **BJB Messenger**. You can also type `/bjb chat` to follow group chat and dice rolls while the main window is closed. An open Messenger can keep [scheduled shouts](#214-club-assistant) running.

## 10 Settings Guide

### 10.1 User Level

Start in **Settings > Main**. [User Level](#13-user-levels) changes which pages appear in navigation. All standard levels have access to the settings below. Expand a section to see its controls. In [BJB First Day](#15-bjb-first-day), **Where?** takes you straight to the matching control.

| Tab | Use it to |
|---|---|
| Main | Choose the [menu style and user level](#13-user-levels). |
| Bet | Set [default, VIP and venue limits](#113-betting-and-vip-limits). |
| PF | Prepare [Party Finder recruitment](#26-party-finder). |
| Rules | Choose [game rules](#111-gameplay-rules), payouts and [short results](#118-short-results). |
| Auto | Set [automation](#112-automation), [command timing](#103-command-speed-and-recall-unlock) and [player sounds](#117-player-sounds). |
| Time | Select the time zone used for displayed timestamps. |
| Theme | Style the interface and [buttons](#105-button-style). |
| System | Adjust the Money Ring and [Other Settings](#116-system-settings). |
| Visual | Position the [button bar and in-game hands](#115-visual-settings). |

### 10.2 Main View and Navigation

Switch between **Tabs**, **Side** and **Burger** without changing table state. Use Custom to keep only the pages you need. The [player table](#114-table-layout) and [custom button bar](#14-own-buttons) can be positioned separately.

Under **Time**, filter the city list and check the offset and summer time when reviewing timestamps. [Timers](#21-timers) follow your computer's local clock. The [news feed](#203-news-feed-format) uses timestamps with a time zone.

### 10.3 Command Speed and Recall Unlock

Under **Settings > Auto**, **Command Speed** multiplies the delay after each [step](#131-command-groups-and-steps). A one-second wait becomes 0.90 seconds at the default 0.90x, half a second at 0.50x and two seconds at 2.00x. Choose 0.10x to 4.00x in increments of 0.05. Fixed delays keep their set duration. The executor enforces a minimum of 0.05 seconds.

**Recall Unlock** sets how long to wait before repeating the last state command for its original target. Choose 1 to 60 seconds, with a default of 20. Use [Rewinding](#62-rewinding) to restore an earlier table state.

### 10.4 Bet Limits

Edit **Default** at the bottom of **Settings > Bet** for your usual game. Use a separate [betting preset](#113-betting-and-vip-limits) for each venue. [Message presets](#161-bundled-presets-and-general-setup) let you change chat style independently.

### 10.5 Button Style

Under **Settings > Theme**, expand a theme and open **Buttons**. Browse the locked **Base** theme to see the defaults. **Modernized** and **Modernized Pro** are included. Missing properties inherit from Base.

**General Buttons** has Default, Active and Highlight styles. **Custom Buttons** sets the shared style for [Own Buttons](#14-own-buttons). Set text and background colors, font, size and padding on each side. Individual overrides take precedence on Main and the detached bar.

## 11 Settings Reference

### 11.1 Gameplay Rules

Open **Settings > Rules**. The defaults below describe a fresh installation. Check your active rules before announcing them.

| Rule | Default | Effect |
|---|---|---|
| First Deal, then Play | On | Deal all starting hands before taking decisions. Turn it off to deal and play one player at a time. |
| Dealer Stands on | Soft 17 | Stand on Ace and 6. Hard 17 draws again on that soft 17. Set the threshold separately. |
| Hide Card Suits | Off | Hide suit information in the displayed card text. |
| [Split](#34-split) | On, identical ranks | Allow equal scores across different ranks by turning off Identical Split Only. Max Hands starts at 3 and accepts 2 to 10. |
| [Double Down](#33-double-down) | On, off after split | A push returns only the original stake unless Refund DD on push is on. |
| [Triple Down](#36-triple-down) | Off, off after split | A push refunds the full stake by default. Turn off Refund TD on push to return one third. The optional score limit starts at 10. |
| Blackjack Tie Rule | Always Push | Choose whether the player or dealer natural wins, or give naturals priority over dirty blackjack. |
| Dirty Blackjack | On | Treat a 21 with three or more cards as dirty blackjack. |
| [Charlie](#35-charlie) | On, 5 cards, instant win | Set the card count from 3 to 9 and choose whether the hand wins immediately. |
| [Short Result Messages](#118-short-results) | On | Combine results into a single announcement. |

For a win BJB returns the stake plus `stake * multiplier`. A 50,000 gil natural at 1.50x returns 125,000 gil including the stake. Only the first applicable multiplier is used.

| Priority | Hand | Default |
|---|---|---|
| 1 | Natural blackjack | 1.50x |
| 2 | Charlie | 1.50x |
| 3 | Other 21 | 1.00x |
| 4 | Triple Down | 1.00x |
| 5 | Double Down | 1.00x |
| 6 | Split | 1.00x |
| 7 | Normal win | 1.00x |

### 11.2 Automation

**Settings > Auto > Enable automation** is the master switch for the [Main toggles](#22-auto-toggles). If AR is unavailable, check the enabled [action triggers](#173-trigger-actions). Under **Message Reaction**, use **Create standard Automation Regex Entries** to add missing triggers. You can also rerun the automation step in [First Day](#15-bjb-first-day).

- Use Player Draw (APH) for opening hands and Dealer Draw (ADD) for dealer draws. Enable Player Self Rolling under **Settings > Rules** to show **S** on [player rows](#24-player-table). Players can roll with `/dice 13` or `/dice alliance 13` in the corresponding group.
- Use Message Reaction (AR) for chat actions and ready votes. With **Stop ready detection at party change** enabled, the dealer must start one round manually after the group size changes. Ready Skip counts as a vote even for a solo player.
- Use Continue after (AC) for timed starts. Choose a countdown of 10 to 300 seconds and a minimum of 1 to 4 active players. The defaults are 10 seconds and 2 players. AC starts off.
- Configure automatic [Bank Tells](#44-bank-tell-and-withdrawals) after bet changes or for insufficient funds. Review automatic player activation if your party runs several games.

### 11.3 Betting and VIP Limits

**Settings > Bet** keeps **Default** at the bottom. One checked preset can override it. Uncheck or delete the override to return to Default. Changes to the active limits take effect immediately.

1. Choose **Add new Preset** to copy the effective limits to the top of the list. Set a name and color. Expand it to edit limits and VIP tiers.
2. Set the minimum and maximum. For a VIP, check the player's name and home world. BJB uses the highest active matching VIP maximum, falling back to the highest active regular maximum. Use **V** on the [player row](#24-player-table) to cycle tiers.
3. For automatic selection, use **Set from current** or enter the housing address. The left checkbox binds the address. **Activate on entry** on the right selects the preset on arrival, even with the BJB window closed.
4. Use the arrows to resolve conflicts. The first matching automatic preset wins. **D** makes an inactive copy with automatic activation off. Hold **Ctrl** and click **X** to delete a preset.

The [Club Assistant](#214-club-assistant) can create a matching preset alongside a schedule. Use `<betrange>` in an announcement to show [current limits](#133-context-tokens).

### 11.4 Table Layout

Click the popout icon at the right of the **Dealer Controls** header to detach the dealer and player rows. Resize the table independently. Use the same control to bring it back. See [Player Table](#24-player-table) for column controls.

### 11.5 Visual Settings

| Area | Controls |
|---|---|
| Popout Bar | Lock the position, choose horizontal or vertical layout, set a fixed width and change the background. |
| Ingame Drawer | Adjust scale, rotation in degrees, offsets and vertical split-hand spacing in yalms. The default spacing at normal scale is 0.30 yalms. |
| Suits | Choose a color for each suit and preview it on black and white. |

To change the hand drawing itself, see [Draw Logic](#15-draw-logic). For button colors, open [Theme](#105-button-style).

### 11.6 System Settings

Expand **Money Ring** to adjust the amount selector. Expand **Other Settings** for the following controls.

| Control | Effect |
|---|---|
| Launch Setup Assist | Reopen [BJB First Day](#15-bjb-first-day). |
| Show BNK cycle button | Restore the optional [cycle button](#44-bank-tell-and-withdrawals). |
| Start statistics at table open | Start [bank tracking](#81-bank-session) automatically. |
| Disable news ticker | Stop fetching and displaying [news](#28-status-bar-and-news-ticker). |
| Disable Update Popup and Open Changelog | Suppress the update window or read [release notes](changelog.md) on demand. |
| Hide Thanks page | Remove [Thanks to](#202-help-and-academy) from navigation. |
| Allow 0 bet | Allow a zero stake for this session. |
| Wait Range Expanded | Raise the [command delay](#131-command-groups-and-steps) ceiling from 12 to 30 seconds. |
| Hashed Stats | Add a hash to copied [reports](#81-bank-session). |

**Export Config File as JSON** saves configuration, including the [PF password](#26-party-finder) even if password protection is off. Presets and tutorial progress are excluded. Keep full exports private. To share a message style, [export a preset](#16-presets).

Before using **Import Config File as JSON**, save a current export. Choose **Full Replace** to replace configuration or **Merge** to combine it with your existing settings. Check the active limits, automation and recruitment settings afterwards.

### 11.7 Player Sounds

Player sounds are enabled on fresh installations. Choose which effects players may use and preview them with **Play**. Use the selector by a player's name or let the player request `setsound 7` in chat or a tell. Zero turns the sound off. Values 1 to 16 select an allowed game sound.

The [Player Sound trigger](#173-trigger-actions) uses the **Sound confirm** and **Sound failed** batches for replies. Use `${snd}` in a player turn prompt for the selected `<se.N>` effect. The sound is restricted to eligible player prompts so other group messages stay quiet.

### 11.8 Short Results

Open **Settings > Rules > Game Settings > Result > Short-Result configuration**. Edit Winners, Pushed, Lost and Busted independently with `${winners}`, `${pushed}`, `${lost}` and `${busted}`. Empty categories disappear by default. Add fallback text to show one even when it has no names.

Check several outcomes in the live preview. Reset restores the templates. Use `${results}` or `<results>` for the combined line. The older `${loosers}` spelling still works. Turn off **Short Result Messages** for [individual announcements](#135-built-in-command-groups). [Presets](#16-presets) include the templates.

## 12 Messages

Open **Messages** at [Advanced](#13-user-levels) or higher to edit what players read. For the order of rolls, chat lines and waits, open [Commands](#13-commands).

### 12.1 Message Batches

A batch holds alternative lines for one purpose. For example, edit **Player Draw Messages** to change what the dealer says when someone hits. Keep dynamic values such as `<t>` in the line. Use the reference button for available [tokens](#133-context-tokens) and [variables](#18-variables).

### 12.2 Selection Modes

| Mode | Selection |
|---|---|
| First | Always use the first line. Useful for fixed instructions. |
| Random | Pick a line each time the batch is requested. |
| Iterative | Use the next line in order, then wrap to the first. |

### 12.3 Standard vs Custom Batches

**Standard** contains the supplied batches. Under **Custom**, choose **+ New Batch**, give it a unique name and add lines. Reference it by name in a [command step](#132-message-references). If you rename it, update each reference.

Save your edits as a [preset](#16-presets) before resetting standard messages or commands. The Ctrl and Shift reset restores the standard definitions.

### 12.4 Default Batch List

These are the exact names supplied by the [Fast Message Preset](#161-bundled-presets-and-general-setup). A batch appears in chat when a command or trigger calls it. Some steps contain their own text.

| Purpose | Batch names |
|---|---|
| Opening | `Dividor`, `Player Deal Hand`, `Player Hand Preview Messages`, `Dealer First Card Messages` |
| Turn options | `Player State Messages HS`, `Player State Messages HSD`, `Player State Messages HSDS`, `Player State Messages HST`, `Player State Messages HSTS`, `Player State Messages HSDT`, `Player State Messages HSDTS` |
| Player decisions | `Player Draw Messages`, `Player Stand Messages`, `Player Split Messages`, `Player Split Draw Messages` |
| Double Down | `Player DD Messages`, `Player DD Messages Stand`, `Player DD Forced Stand Messages` |
| Triple Down | `Player TD Messages`, `Player TD First Card Messages`, `Player TD Messages Stand`, `Player TD Forced Stand Messages` |
| Special hands | `Player BlackJack Messages`, `Player BlackJack Messages Shout`, `Player Dirty BlackJack Messages`, `Player Charlie Messages`, `Player Busts Messages` |
| Dealer | `Dealer Draw Messages`, `Dealer Hit Messages`, `Dealer Stands Messages`, `Dealer Blackjack Messages`, `Dealer Busts Messages` |
| Results | `Match Results`, `Hand Reaction Messages`, `Win Messages`, `Push Messages`, `Bust Messages`, `Lost Messages` |
| Banking | `Payment Reminder`, `Bank Tell Messages` |
| Venue and sounds | `Venue Shout`, `Invitations`, `Sound confirm`, `Sound failed` |

## 13 Commands

### 13.1 Command Groups and Steps

On the **Commands** page, open the **Commands** tab for the [event groups](#135-built-in-command-groups). Each group runs its enabled steps in order. Use [Own Buttons](#14-own-buttons) to run a sequence yourself.

| Control | Purpose |
|---|---|
| Act | Temporarily skip a step without deleting it. |
| Text | Enter a command such as `/dice party 13` or a chat line such as `/p #{Player Draw Messages}`. |
| C | Reference an existing command group. Check nested references before running the chain. |
| Wait | Set the delay after the step. The editor allows 0.01 to 12 seconds or up to 30 with [Wait Range Expanded](#116-system-settings). |
| Fixed delay | Keep this wait independent of [Command Speed](#103-command-speed-and-recall-unlock). |
| Grp | Select [alternative steps](#136-command-line-groups) within the group. |
| AD | Skip a party or alliance line that matches the last one after processing. Unavailable for group references. |

BJB routes group chat and group rolls to the current party or alliance. A dice step waits for the roll before continuing. Use [STOP](#27-emergency-and-utility-controls) to cancel a chain and [Debug > Log](#193-log-viewer) to inspect its output.

### 13.2 Message References

To send a line from [Player Draw Messages](#124-default-batch-list), enter the following step.

```text
/p #{Player Draw Messages}
```

To send an announcement from a custom batch called **Opening**, enter `/shout #{Opening}`. Edit the batch once to update each shortcut or [timer](#21-timers) that uses that command.

### 13.3 Context Tokens

| Token | Value |
|---|---|
| `<t>` | Target player's alias, or the shortest unambiguous first/full/world-qualified name. |
| `<n>` | Target player's display name, including an Imaginary Player's name when applicable. |
| `<points>` | Current hand's point total (e.g., `15` or `11/21` for soft hands). |
| `<cards>` | Card string (e.g., `Spades A, Hearts 5 and Clubs K`). |
| `<dealerHand>` | Dealer card string. |
| `<minbet>` | Configured minimum bet formatted as Gil. |
| `<maxbet>` | Configured global maximum bet formatted as Gil. |
| `<betrange>` | Bet range summary including active VIP limits. |
| `<winners>` | Formatted winner list from round results. |
| `<pushed>` | Formatted push list. |
| `<lost>`, `<loosers>` | Formatted loss list. |
| `<busted>` | Formatted bust list. |
| `<results>` | Combined result string (all categories joined by ` \| `). |
| `+{PlayerScore}` | Best score of the current target player. |
| `<s_t>`, `<s_a>` | Target and amount supplied by a [situation timer](#211-schedules-and-situations), when available. |
| `${snd}` | Selected [player sound](#117-player-sounds) for an eligible turn prompt. |

In `/t <.> #{Bank Tell Messages}`, `<.>` keeps the game's physical target token. Use `<n>` in the text to identify the account. This allows [ghost tells](#44-bank-tell-and-withdrawals) to show a ghost's balance while reaching the owner.

`${isSinglePlayer}` is `1` with exactly one active player off hold and `0` otherwise. To skip a line and its delay when dealing to just one player, use the following conditional.

```text
/if ${isSinglePlayer} 0 | /p Please wait for your turn. | skip
```

`${runUnlessSinglePlayer}` is empty for a single player and `1` otherwise. Existing chains can still use `/if ${runUnlessSinglePlayer} | command | skip`.

### 13.4 Processing Pipeline

1. BJB resolves [context tokens](#133-context-tokens) against the current hand and table.
2. `+{PlayerScore}` supplies the target's best score.
3. `#{Batch Name}` selects a [message](#121-message-batches). Its text can use the same hand and score values.
4. BJB reads [one-time and persistent variables](#181-variable-syntax) and sends the resulting command.

See [Appendix A](#a---processing-pipeline-summary) for a complete example.

### 13.5 Built-in Command Groups

Use the internal names to trace events in the [debug log](#193-log-viewer). The state groups correspond to the actions available on the current hand.

| Internal Name | Display Name | Trigger |
|---|---|---|
| `Initial` | Player Start | Player's initial hand is dealt. |
| `Hit` | Player Hit | Player chooses to hit. |
| `Stand` | Player Stand | Player chooses to stand. |
| `DD` | Player Double Down | Player chooses to double down. |
| `TD` | Player Triple Down | Player chooses Triple Down. Two compulsory cards follow. |
| `Split` | Player Split | Player chooses to split. |
| `SplitDraw` | *(internal)* | Drawing second card for a split hand. |
| `Natural BlackJack Notify` | Player has Natural Blackjack | Player gets 21 with 2 cards during initial deal. |
| `Dirty BlackJack Notify` | Player has Dirty Blackjack | Player gets 21 with 3+ cards. |
| `Charlie Notify` | Player has Charlie | Player reaches the configured Charlie card count without busting. |
| `PlayerBust` | Player Busted | Player's hand exceeds 21. |
| `PlayerDDForcedStand` | *(internal)* | DD hand auto-stands after card draw. |
| `PlayerTDForcedStand` | *(internal)* | TD hand auto-stands after its second card. |
| `DealStart` | Dealer Start | Dealer draws the opening card for a new round. |
| `DealHit` | Dealer Hit | Dealer draws another card. |
| `DealStand` | Dealer Stand | Dealer stops drawing. |
| `DealerBJ` | Dealer Has Blackjack | Dealer gets 21. |
| `DealerBust` | Dealer Busted | Dealer exceeds 21. |
| `ResultSmall` | *(internal)* | Compressed result message (when Short Result Messages is on). |
| `ResultPlayerWin` | *(internal)* | Individual player win (when Short Result Messages is off). |
| `ResultPlayerPush` | *(internal)* | Individual player push. |
| `ResultPlayerBusted` | *(internal)* | Individual player bust result. |
| `ResultPlayerLost` | *(internal)* | Individual player loss. |
| `StateHSDTS` | *(internal)* | Options include Hit, Stand, DD, TD, Split. |
| `StateHSTS` | *(internal)* | Options include Hit, Stand, TD, Split. |
| `StateHSDT` | *(internal)* | Options include Hit, Stand, DD, TD. |
| `StateHST` | *(internal)* | Options include Hit, Stand, TD. |
| `StateHSDS` | *(internal)* | Options include Hit, Stand, DD, Split. |
| `StateHSD` | *(internal)* | Options include Hit, Stand, DD. |
| `StateHS` | *(internal)* | Options include Hit, Stand. |
| `BankTell` | Bank Tell (Individual) | Bank/bet info tell for a player. |

### 13.6 Command Line Groups

Leave **Grp** at 0 to run every enabled step. Assign several alternatives the same number from 1 to 9 to run one enabled step from that number per invocation. Choose **Random** or **Iterative** in the group header.

For example, put three possible greetings in group 1 and leave both dice commands at 0. BJB sends one greeting and makes both rolls. To vary only the wording, a [message batch](#122-selection-modes) is easier to maintain.

## 14 Own Buttons

Open **Commands > Own Buttons**. The supplied shortcuts include Shout, Betrange, Ask for join, Rules, System and Player State Info. Check your venue text before announcing it.

1. Enter a unique name and click **Add Group**. Add [steps](#131-command-groups-and-steps) or reference an existing command.
2. Enable the group with **Active** and show it on Main with **O**. Leave **Label** empty to display the group name. Reorder entries and use **Add Break** to start a new row.
3. Set individual style overrides or inherit [theme defaults](#105-button-style). You can detach and lock the [button bar](#115-visual-settings).
4. Click the button to run it for the current player or, between player turns, the dealer. Hold Ctrl and click **X** to remove a group.

A [regex trigger](#173-trigger-actions) or [timer](#212-rules-and-actions) can also call a custom button. Check both before removing or renaming a shortcut.

## 15 Draw Logic

Use [Profi or Custom](#13-user-levels) to open **Draw Logic**. The included **Player Hands** script centers single cards and fans larger hands toward the camera. [Visual settings](#115-visual-settings) control offsets, spacing, scale, rotation and suit colors.

### 15.1 Entries and Start Entry

Give each entry a name and a script path relative to the `drawlogic/` folder in the plugin configuration directory. **Active** enables an entry. **Iterate** runs it for each active player and the dealer. **Start Entry** selects what runs each frame. Choose **(None)** to stop drawing without removing scripts.

### 15.2 Script Files and Auto-Reload

| Control | Effect |
|---|---|
| Reload | Read the current file again. |
| Create Default | Hold Ctrl and click to load Player Hands. BJB preserves edited files. |
| Edit | Open the inline editor and save changes to the file. |
| Auto-Reload | In Debug Mode, watch a selected file and reload it after edits. |
| Delete | Where possible, rename the script with a `.del.DATE.TIME.txt` suffix. |

### 15.3 Debug Mode

Use the debug hand panel to test scripts without a live table. The **?** button opens the syntax reference. The [English](DrawCodeDocs.en.md) and [German](DrawCodeDocs.de.md) guides cover `<cameraPosition>`, `<HandSpacing>` and the other drawing instructions.

## 16 Presets

Open **Presets** at [Advanced](#13-user-levels) or higher. Compare a sample round on the left with the presets listed on the right. To test a different outcome, change the [debug dice sequence](#191-debug-mode-and-test-data).

### 16.1 Bundled Presets and General Setup

| Preset | When to use it |
|---|---|
| Fast Message Preset | The fresh installation default. Hand announcements use separate lines for the player, points and cards. |
| QuickPlay | Labeled **Quick Play** in First Day. Compact lines combine the hand and points. |
| Old Style | Restore the previous default commands, messages and regexes. |
| General Setup | Save your own starting point on the last page of [BJB First Day](#15-bjb-first-day). It includes your layout, level, rules, default limits, automation and message setup. |

The three bundled styles include standard commands, [Own Buttons](#14-own-buttons), [messages](#12-messages) and [regexes](#17-regex). Switching styles can replace edits in those categories. Save a personal copy first. Check the preview and your [player commands](#174-default-patterns) before opening the table.

### 16.2 Preview and Apply

Use **Show Assignment Rule Options** to choose which categories each preset applies. Hover over an option to locate its page. **Use** applies one preset.

For a combination, select `>` beside **Use** to add a preset to the numbered preview. Each starts from the previous result, so the last assignment to a category wins. Use `<` to remove a selection. **Back to current** clears the preview. **Use as shown** applies the stack in order. An asterisk by the active preset indicates subsequent changes.

### 16.3 Save and Share

Create a preset from your current settings, update a saved one or duplicate it before editing. Hold Ctrl to delete. Import or export individual presets or a combined JSON file. Review the destination name before confirming an import.

[Timers](#21-timers), the [betting preset list](#113-betting-and-vip-limits) and [Party Finder settings](#26-party-finder) are managed separately. Older presets with different limits can still offer a Bet assignment. Applying it selects a matching betting preset or creates one. For a full configuration backup, see [System](#116-system-settings).

## 17 Regex

Open **Regex** at [Profi](#13-user-levels) or add it to Custom. A regular expression decides which incoming text matches. The entry's mode determines what BJB does with a match.

### 17.1 Regex Entries

Choose **Standard** for supplied entries or **Custom** for your own. Set a name, enabled state, chat sources, case sensitivity and one or more patterns. Check the source before testing a pattern in party chat, a tell or say.

BJB strips game-specific private characters and collapses extra spaces. Within each entry the first matching pattern wins. Other enabled entries can still match the same line. If one message runs two commands, check for overlapping entries in both lists. Use `^` and `$` to anchor a whole message, as in `^hit$`.

### 17.2 SetVariable Mode

**SetVariable** stores the cleaned message under the entry's name. An entry named `request` makes the text available as `${request}` in [commands](#13-commands). Inspect it under [Debug > Variables](#18-variables) before adding it to public chat.

### 17.3 Trigger Actions

**Trigger** runs the selected action. Some actions need a parameter such as the name of a batch or button. For automated player decisions, enable both [automation and AR](#112-automation). Trade detection and variable capture can still run when AR is off.

| Action | Use |
|---|---|
| `WantHit`, `WantStand`, `WantDD`, `WantSplit`, `AutoTripleDown` | Request an available [player action](#3-player-actions) on the current turn. Add a Triple Down trigger if your preset lacks one. |
| `NextRound` | Record readiness for the next round. See [Ready Skip](#24-player-table). |
| `SetBet`, `BankTell`, `BankTransfer`, `Withdraw` | Handle [bet changes](#41-bet-limits), [balances and withdrawals](#44-bank-tell-and-withdrawals) or [ghost transfers](#43-ghost-bank-routing). |
| `SetSound` | Handle a [Player Sound](#117-player-sounds) request. |
| `BetInformationChange`, `BankOut` | Highlight the Bet or Pay Out control for the dealer. |
| `HighlightBet`, `HighlightPayout`, `HighlightAlias`, `HighlightPause`, `HighlightLeave`, `HighlightJoin` | Mark the corresponding player control for manual attention. |
| `HighlightHit`, `HighlightStand`, `HighlightDD`, `HighlightSplit` | Highlight a decision for the dealer to take manually. |
| `Payout` | Start an actual [full payout](#52-payout-management). This action can run with AR off. Use `BankOut` for a visual prompt. |
| `TradePartner`, `TradeGilIn`, `TradeGilOut` | Capture the partner or amount in group 1 and track the pending [trade](#42-bank-input-and-trade-detection). |
| `TradeCommit`, `TradeCancel` | Apply the pending balance change or clear it. |
| `DiceRollValue` | Read the roll from group 1 and apply the card to the current hand. |
| `TakeBatch`, `ExecuteOwnButton` | Send a line from a [batch](#12-messages) or run a named [shortcut](#14-own-buttons). |
| `None` | Take no trigger action. |

### 17.4 Default Patterns

These examples use the **Fast Message Preset**. Send them in party chat. Bet and sound requests also accept tells. Other presets can change the patterns and sources.

| Player message | Request |
|---|---|
| `ready`, `r` | Vote to start a round. |
| `hit`, `hit me`, `h` | Draw a card. |
| `stand`, `stay`, `s` | Keep the current hand. |
| `dd`, `double down`, `split` | Double down or split when allowed. |
| `bet 100k`, `100k bet`, `bet min`, `bet max`, `all in` | Set the stake within the [active limits](#113-betting-and-vip-limits). |
| `bank`, `bank please` | Ask for a private balance update. |
| `transfer 25k`, `transfer -25k`, `transfer half` | Move funds between owner and ghost. |
| `withdraw 25k`, `withdraw everything`, `payout all` | Request a trade for part or all of the balance. |
| `setsound 7`, `setsound 0` | Choose a turn sound or switch it off. |

## 18 Variables

Open **Debug > Variables**. **Session Variables** shows live values. **Reference** lists available names and syntax. Compare [context tokens](#133-context-tokens) when choosing how to show a hand or target.

### 18.1 Variable Syntax

| Syntax | Effect |
|---|---|
| `${name}` | Read a value and leave it available. |
| `$${name}` | Read a value once and clear it. |

One-time reads happen first. Avoid using both forms for the same value in one line. See the [processing order](#134-processing-pipeline).

### 18.2 Built-in Variables

| Variable | Set By | Value |
|---|---|---|
| `bankamount` | Player turn start / bank tell | Formatted bank (e.g., `120,000 Gil`). |
| `betamount` | Player turn start / bank tell | Formatted bet (e.g., `50,000 Gil`). |
| `lastwin` | Payout evaluation | Formatted last round result. |
| `dealerpoints` | Dealer card draw | Dealer's current best score. |
| `dealerHand` | Dealer card draw | Dealer card string. |
| `HandIndex` | Command execution | `[Hand N] ` for split hands, empty string for single hands. |
| `playerCards` | Context token processing | Card string for the current hand. |
| `winners` | Payout evaluation | Formatted winner names (e.g., `Winner: Alice`). |
| `pushed` | Payout evaluation | Formatted push names. |
| `lost`, `loosers` | Payout evaluation | Formatted loss names. |
| `busted` | Payout evaluation | Formatted bust names. |
| `results` | Payout evaluation | All categories joined (e.g., `Winner: Alice \| Lost: Bob`). |
| `missingGil` | Payment reminder | Amount owed for DD/Split. |
| `action` | Payment reminder | `Double Down` or `Split`. |
| `isSinglePlayer`, `runUnlessSinglePlayer` | Command step | [Conditions](#133-context-tokens) for solo tables. |
| `snd` | Player turn prompt | Allowed [sound effect](#117-player-sounds) for the player. |

Use the spelling shown, including capitalization. For example, `/p ${HandIndex}${playerCards}` prints the hand number when applicable, followed by the cards.

### 18.3 Manual Variables

Use **+ Add Manual Variable** to create a named value. Edit its name and text, copy the persistent or one-time form, or remove the row when finished. To populate a value from chat, use [SetVariable](#172-setvariable-mode).

## 19 Debug

### 19.1 Debug Mode and Test Data

Before a live shift, open **Debug** and enable **Debug Mode**. **Generate new Players** fills the test group to seven. Start with the first two active players. Turn on automatic players to follow a round or make decisions yourself. Debug dice rolls are simulated. **Fast Tests** reduces waits to 0.2 seconds.

Enter comma-separated rolls to reproduce a hand. Use `?` for a random value, repeat the sequence to replay it or end it with `*` for random rolls afterwards. The [preset preview](#162-preview-and-apply) uses this sequence too. Turn off Debug Mode before opening a live table.

### 19.2 Party Finder Diagnostics

Each manual or [scheduled recruitment](#213-opening-a-table-on-a-schedule) attempt gets its own text file under `DEBUGPF/` in the plugin configuration folder. Recording starts with the request and ends at success or failure. No debug switch is required.

For an alliance problem, identify the file by time. Check the selected raid and world scope, the switch to alliance, the language and role settings, then the two consecutive form checks and the game's response. Compare the last successful step with [Settings > PF](#26-party-finder). Passwords are redacted. Review the file for unrelated game notifications before sharing it with support.

### 19.3 Log Viewer

Use **Debug > Log** to trace incoming messages, regex matches, changes of target, command output and game phases. Enable **Verbose**, then **Full Debug** to see how each command changes during processing. You can also detach the log. **Copy All** preserves the current view before **Clear**. For additional Dalamud messages use `/xllog`. For the player's round record, see [Stats > Round Log](#82-round-log).

## 20 Upgrading and Support

### 20.1 Upgrading to 2.0.3.0

Coming from 2.0.0.7, save a [configuration export](#116-system-settings) and your [personal presets](#163-save-and-share) before switching styles. Existing installations can open **Launch Setup Assist** manually. Skip the message step to keep your command and regex edits.

| Looking for | Where to go in 2.0.3.0 |
|---|---|
| Main layout and hidden tools | [Settings > Main](#13-user-levels) controls menu style and page visibility. All levels share one [Settings guide](#10-settings-guide). |
| Previous chat defaults | Choose [Old Style](#161-bundled-presets-and-general-setup). New installations start with Fast Message Preset. |
| Venue assignments | Manage [Bet](#113-betting-and-vip-limits) and [Timers](#21-timers) separately. Use the [Club Assistant](#214-club-assistant) to prepare both. |
| Tbl and BNK | Use the [Dealer Controls icon](#114-table-layout) to detach the table. The [BNK cycle](#44-bank-tell-and-withdrawals) is optional. |
| Custom shortcuts and variables | Open [Commands > Own Buttons](#14-own-buttons) and [Debug > Variables](#18-variables). There is no separate Macro Import page. |
| Reports and recovery | Find [Round Log](#82-round-log), [User Statistics](#83-user-statistics) and [Round History](#6-round-history) under Stats. |
| Nearby Players | Nearby detection, alerts, the invitation queue, the invite trigger and the Draw Logic nearby variable have been removed. |

Read the [2.0.3.0 changes](changelog.md) and [earlier changes](changelog-archive.md) for the full release history covered here.

### 20.2 Help and Academy

Use the [question mark](#14-title-bar-tools) to tour the current page in English or German. For help from other dealers, visit the [academy venue](https://ffxivvenues.com/venue/XRwvJ3Dbm5xS) or [join the academy Discord](https://discord.com/invite/ZdmeUcNqz). Click the address on **Thanks to** to copy `Golem, Shirogane, w14, p15`. The page also credits contributors and supporters. Its background and name animations pause when you leave.

For plugin issues, contact the [BJB Discord](https://discord.gg/HBh4nSbuJp) with your version, reproduction steps and the relevant [log](#193-log-viewer). For recruitment failures include the matching [DEBUGPF file](#192-party-finder-diagnostics).

### 20.3 News Feed Format

The [status bar](#28-status-bar-and-news-ticker) reads the repository's [newsticker.json](newsticker.json) from [GitHub Raw](https://raw.githubusercontent.com/NeoGriever/BlackJackButtler/refs/heads/main/newsticker.json). Each item has a start, an optional end, a single line of text and an optional color.

```json
{
  "news": [
    {
      "start": "2026-12-29T16:27:00Z",
      "end": "",
      "message": "Visit the academy for dealer training.",
      "color": "#FF9900"
    }
  ]
}
```

Use ISO 8601 timestamps. The `Z` suffix means UTC. A message is eligible from its start until just before its end. An empty end leaves it active indefinitely. Leave color empty for the default or use `#RRGGBB`. Allow up to 30 minutes for an open client to fetch a changed file.

## 21 Timers

### 21.1 Schedules and Situations

Choose **Timers > + Create**. Timers use the computer's local clock. Enter times and durations as `HH:MM`. An asterisk marks saved sub-minute precision, which remains until you edit that field. Use the [status timeline](#28-status-bar-and-news-ticker) to check upcoming runs.

| Trigger | When it runs |
|---|---|
| Interval | After each configured interval within the allowed hours. |
| SpecificTime | At a chosen local time. Use this for [opening a table](#213-opening-a-table-on-a-schedule). |
| Situation | On PlayerCount, PlayerJoined, PlayerAction, Trade, Withdraw or PlayerLeft. PlayerCount checks the exact in-party count excluding the dealer and ghosts. |

Use delay and execution window settings to control when a trigger can run. Active time ranges can cross midnight. Situation actions can use `<s_t>` and `<s_a>` for the target and amount when supplied.

### 21.2 Rules and Actions

Under **Location**, use **Set from current** or enter the address. Check the left box to bind the timer to the plot. **Activate on entry** switches it on when you arrive. Leaving pauses bound timers and cancels pending automatic actions. Several timers can use the same address.

Use Ignore, Active or Inactive to decide which table, player count and statistics conditions matter. BJB tests the rules once per trigger, then runs the actions from top to bottom.

| Action | Effect |
|---|---|
| Command, CustomButton, SystemEvent | Run the chosen [command group](#13-commands), [shortcut](#14-own-buttons) or system event. |
| Chat | Send the configured chat line. |
| PayoutAll | Start a [payout sequence](#52-payout-management) for active players. |
| TableOpen, PFOpen | Open the table or start [Party Finder](#26-party-finder) recruitment. |

**Try runs every action immediately, including real payouts and recruitment.** It bypasses location, schedule and rule checks. For a safe example, open the question mark on Timers and choose **This section only**.

Use **Add action**, then **Up** and **Down** to reorder steps. Hold Ctrl and click **D** to remove an action. **D** on a timer makes an independent copy with Enable and Activate on entry off. Hold Ctrl and click **X** to delete the timer.

### 21.3 Opening a Table on a Schedule

1. Create a SpecificTime timer and choose your opening time.
2. Set the table condition to closed and the rule to Active.
3. Put **TableOpen** first and **PFOpen** second. Check [PF settings](#26-party-finder) before enabling the timer.
4. Bind the address if needed and enable the timer. Verify its next run in the [status bar](#28-status-bar-and-news-ticker).

TableOpen preserves an open session and skips opening while [session recovery](#63-session-recovery) is pending. PFOpen leaves an active listing alone. A timer containing either action can run its entire list with the BJB window closed. Keep FFXIV and the plugin running. See [bank tracking](#81-bank-session) for automatic statistics at opening.

### 21.4 Club Assistant

Choose **Club Assistant** beside **+ Create** or open it from [BJB First Day](#15-bjb-first-day). It creates two editable timers, one for opening and one for advertising, with an optional [betting preset](#113-betting-and-vip-limits).

1. Enter the club name and local opening time. Enable **Duration** to preview closing time. Leave the address blank for any location or use **Set from current** at the venue.
2. In **Betting**, edit limits or choose **Skip**. The suggested range is 50,000 to 500,000 gil with a disabled 1,000,000 gil VIP limit. The saved preset takes priority on your next visit. Without an address select it manually in **Settings > Bet**.
3. Pick a command or button for the shout. With no duration or a zero interval it runs once at opening. Otherwise it repeats until closing, including across midnight. Keep Main, Messenger or the table open for the first shout.
4. Choose whether to open the table and start recruitment. The default lead time is two minutes. Set **Minutes before opening** to zero for an exact start. The shout schedule stays at opening time.
5. Check both timers, choose a shared color and click **Create**. A timer with no selected action starts disabled. Edit the two timers independently afterwards.

The duration ends scheduled shouts. Close the table yourself after settling the last [payout](#5-payouts).

## Appendix

### A - Processing Pipeline Summary

Suppose a player sends `hit` with automation and AR enabled.

1. The [Draw pattern](#174-default-patterns) matches. `WantHit` requests a [Hit](#31-hit) for the current player.
2. The [Hit group](#135-built-in-command-groups) calls `#{Player Draw Messages}` in a party chat step. The [batch](#124-default-batch-list) chooses a line, and `<t>` becomes the player's name or alias.
3. The dice step waits for the result. BJB applies the card and updates `<cards>` and `<points>` for the next line.
4. A bust ends the hand. Otherwise BJB checks for 21 or [Charlie](#35-charlie) before offering the remaining actions.

If the sequence stops, compare the [log](#193-log-viewer) with the [command steps](#131-command-groups-and-steps).

### B - Cross-Reference Index

| Task | Start here | Related controls |
|---|---|---|
| Set up a new dealer | [First Day](#15-bjb-first-day) | [Navigation](#13-user-levels), [first round](#16-your-first-round), [academy](#202-help-and-academy) |
| Change chat style | [Bundled presets](#161-bundled-presets-and-general-setup) | [Preview](#162-preview-and-apply), [batches](#124-default-batch-list), [short results](#118-short-results) |
| Prepare a venue | [Club Assistant](#214-club-assistant) | [Limits](#113-betting-and-vip-limits), [shouts](#14-own-buttons), [opening](#213-opening-a-table-on-a-schedule) |
| Check recruitment | [Party Finder](#26-party-finder) | [Diagnostics](#192-party-finder-diagnostics), [scheduled actions](#212-rules-and-actions) |
| Troubleshoot player requests | [Auto toggles](#22-auto-toggles) | [Chat examples](#174-default-patterns), [actions](#173-trigger-actions), [sounds](#117-player-sounds) |
| Resolve a missing payment | [Trade detection](#42-bank-input-and-trade-detection) | [Bank Tell](#44-bank-tell-and-withdrawals), [ghosts](#43-ghost-bank-routing), [payouts](#52-payout-management) |
| Correct a round | [Rewind](#62-rewinding) | [PANIC](#27-emergency-and-utility-controls), [recovery](#63-session-recovery), [round log](#82-round-log) |
| Settle a shift | [Bank session](#81-bank-session) | [Tips](#54-bank-to-tips), [player statistics](#83-user-statistics) |
| Customize the display | [Theme](#105-button-style) | [Table popout](#114-table-layout), [cards](#15-draw-logic), [ticker](#28-status-bar-and-news-ticker) |
| Write a shortcut | [Own Buttons](#14-own-buttons) | [Tokens](#133-context-tokens), [variables](#18-variables), [command groups](#136-command-line-groups) |

### C - Technical Notes

BJB runs inside Dalamud and uses ECommons. Keep custom drawing scripts with your configuration backups. A [full JSON export](#116-system-settings), a [shared preset](#163-save-and-share) and a [round log export](#82-round-log) each cover different data. For display times, distinguish the [Time settings](#102-main-view-and-navigation), [local schedules](#211-schedules-and-situations) and [UTC news](#203-news-feed-format).

## Commands

| Command | Opens |
|---|---|
| `/bjb` | [Main window](#2-main-game-page) |
| `/bjb chat` | [BJB Messenger](#9-notepad) |

## License

See the [repository license](LICENSE).
