`v2.0.0.7`

# BlackJack Buttler

BlackJack Buttler (BJB) is a Dalamud plugin for FFXIV that turns you into a fully automated Blackjack dealer. It tracks cards via `/dice party 13` rolls, manages player bankrolls through trade detection, sends customizable chat messages and emotes on your behalf, and can visualize the table directly in-world through Draw Logic scripts. The plugin handles the entire flow from initial deal through payout, including splits, double downs, triple downs, Charlie hands, imaginary players, multi-hand play, nearby player queueing, and payout assistance.

Whether you run a casual table for friends or a high-stakes venue for dozens of rounds per night, BJB removes the mental overhead of tracking points, calculating payouts, and remembering whose turn it is. Four user levels (Beginner, Advanced, Dev, Custom) progressively reveal more configuration so you can start simple and grow into full customization.

### Established features

- **Imaginary Players (Ghosts):** Add one linked ghost for a real player. It has its own hand, bet, bank, and alias while the real player supplies chat actions and dice rolls.
- **Ghost Bank Routing:** Bank tells, transfers, and `withdraw all` / `withdraw everything` support both linked accounts without ever routing a physical tell or payout to the ghost.
- **Triple Down:** Optional three-times-total-stake action that deals exactly two compulsory cards.

Thanks to **Dissendra Blackthorn@Zodiark** for the Imaginary Player idea.

## Table of Contents

- [1 Getting Started](#1-getting-started)
  - [1.1 Installation](#11-installation)
  - [1.2 Opening the Plugin](#12-opening-the-plugin)
  - [1.3 User Levels](#13-user-levels)
  - [1.4 Title Bar Tools](#14-title-bar-tools)
- [2 Main Game Page](#2-main-game-page)
  - [2.1 Group Detector](#21-group-detector)
  - [2.2 Auto Toggles](#22-auto-toggles)
  - [2.3 Dealer Section](#23-dealer-section)
  - [2.4 Player Table](#24-player-table)
  - [2.5 Game Phases](#25-game-phases)
  - [2.6 Nearby Players](#26-nearby-players)
  - [2.7 Emergency and Utility Controls](#27-emergency-and-utility-controls)
- [3 Player Actions](#3-player-actions)
  - [3.1 Hit](#31-hit)
  - [3.2 Stand](#32-stand)
  - [3.3 Double Down](#33-double-down)
  - [3.4 Split](#34-split)
  - [3.5 Charlie](#35-charlie)
  - [3.6 Triple Down](#36-triple-down)
  - [3.7 Imaginary Players (Ghosts)](#37-imaginary-players-ghosts)
- [4 Betting and Bank](#4-betting-and-bank)
  - [4.1 Bet Limits](#41-bet-limits)
  - [4.2 Bank Input and Trade Detection](#42-bank-input-and-trade-detection)
  - [4.3 Ghost Bank Routing](#43-ghost-bank-routing)
- [5 Payouts](#5-payouts)
  - [5.1 Pay Out Button](#51-pay-out-button)
  - [5.2 Payout Management](#52-payout-management)
  - [5.3 Payout Helper](#53-payout-helper)
  - [5.4 Bank to Tips](#54-bank-to-tips)
- [6 Round History](#6-round-history)
  - [6.1 Timeline and Snapshots](#61-timeline-and-snapshots)
  - [6.2 Rewinding](#62-rewinding)
- [7 Backup Viewer](#7-backup-viewer)
- [8 Statistics](#8-statistics)
  - [8.1 Bank Session](#81-bank-session)
  - [8.2 Round Log](#82-round-log)
- [9 Notepad](#9-notepad)
- [10 Settings (Beginner)](#10-settings-beginner)
  - [10.1 User Level](#101-user-level)
  - [10.2 Main View and Navigation](#102-main-view-and-navigation)
  - [10.3 Command Speed and Recall Unlock](#103-command-speed-and-recall-unlock)
  - [10.4 Bet Limits](#104-bet-limits)
  - [10.5 Button Style](#105-button-style)
- [11 Settings (Advanced)](#11-settings-advanced)
  - [11.1 Gameplay Rules](#111-gameplay-rules)
  - [11.2 Automation](#112-automation)
  - [11.3 Betting and VIP Limits](#113-betting-and-vip-limits)
  - [11.4 Nearby Players](#114-nearby-players)
  - [11.5 Visual Settings](#115-visual-settings)
  - [11.6 System Settings](#116-system-settings)
- [12 Messages](#12-messages)
  - [12.1 Message Batches](#121-message-batches)
  - [12.2 Selection Modes](#122-selection-modes)
  - [12.3 Standard vs Custom Batches](#123-standard-vs-custom-batches)
  - [12.4 Default Batch List](#124-default-batch-list)
- [13 Commands](#13-commands)
  - [13.1 Command Groups and Steps](#131-command-groups-and-steps)
  - [13.2 Message References](#132-message-references)
  - [13.3 Context Tokens](#133-context-tokens)
  - [13.4 Processing Pipeline](#134-processing-pipeline)
  - [13.5 Built-in Command Groups](#135-built-in-command-groups)
  - [13.6 Command Line Groups](#136-command-line-groups)
- [14 Own Buttons](#14-own-buttons)
- [15 Draw Logic](#15-draw-logic)
  - [15.1 Entries and Start Entry](#151-entries-and-start-entry)
  - [15.2 Script Files and Auto-Reload](#152-script-files-and-auto-reload)
  - [15.3 Debug Mode](#153-debug-mode)
- [16 Presets](#16-presets)
- [17 Regex](#17-regex)
  - [17.1 Regex Entries](#171-regex-entries)
  - [17.2 SetVariable Mode](#172-setvariable-mode)
  - [17.3 Trigger Actions](#173-trigger-actions)
  - [17.4 Default Patterns](#174-default-patterns)
- [18 Variables](#18-variables)
  - [18.1 Variable Syntax](#181-variable-syntax)
  - [18.2 Built-in Variables](#182-built-in-variables)
  - [18.3 Manual Variables](#183-manual-variables)
- [19 Debug](#19-debug)
  - [19.1 Debug Mode and Test Data](#191-debug-mode-and-test-data)
  - [19.2 Log Viewer](#192-log-viewer)
- [20 Macro Import](#20-macro-import)
  - [20.1 Import Process](#201-import-process)
  - [20.2 Wait Time Parsing](#202-wait-time-parsing)
- [21 Timers](#21-timers)
- [Appendix](#appendix)
  - [A - Processing Pipeline Summary](#a---processing-pipeline-summary)
  - [B - Cross-Reference Index](#b---cross-reference-index)
  - [C - Technical Notes](#c---technical-notes)

---

## 1 Getting Started

### 1.1 Installation

Install through the Dalamud plugin installer. BJB requires **ECommons** as a dependency (installed automatically). Optional: install the **Dropbox** plugin for streamlined payouts.

### 1.2 Opening the Plugin

Use the chat command:

```
/bjb
```

This opens the main window. The sidebar on the left provides navigation to all pages.

### 1.3 User Levels

BJB uses a user level system that controls which sidebar pages and settings are visible.

| Level | Sidebar Pages | Settings Shown |
|---|---|---|
| **Beginner** | Main, Settings, Stats, Round History | User Level, Command Speed, Bet Limits, Button Style, Natural BJ Multiplier |
| **Advanced** | + Messages, Commands, Own Buttons, Presets | + All Gameplay Rules, UI Colors, All Multipliers, Defaults Reset |
| **Dev** | + Regex, Variables, Debug, Draw Logic, Macro Import | + Clipboard Export/Import, Unlock Wait Timer, Draw Logic tooling |
| **Custom** | User-selected page set | Same settings as the selected visible pages allow |

Change the level in **Settings > General > User-Level**. In Custom mode, an edit button appears in the navigation area; enable it to choose exactly which pages are shown.

### 1.4 Title Bar Tools

The main window title bar contains quick-access buttons:

| Button | Purpose |
|---|---|
| Question mark | Choose Full tour or This section only. The menu also lets you switch between English and German. |
| Messenger | Opens the **BJB Messenger**, a focused party-chat and dice-roll window with copy and auto-scroll controls. Messages sent there are posted to party chat. |
| Discord | Opens the project Discord invite for support, bug reports, ideas, and FAQ. |
| Buy Me a Coffee | Opens the support page. |

On first use, the tutorial starts on Main. Full tour starts there and walks through each page and its tabs. It temporarily shows hidden pages while keeping your saved visibility settings. This section only starts on the open tab and ends after its last step.

Drag the tutorial by its heading to move it. The window stays where you put it as you move between steps. Use Previous and Next to navigate, or Skip to end the tour at any time.

---

## 2 Main Game Page

The main page can run in **Classic** or **Version 2**, selected in **Settings > General > Main View**. Version 2 keeps the same game logic but reorganizes controls into clearer header groups, adds the Auto Continue bar, and displays nearby-player numbers in-world.

The header includes a **Bank /tell** button that posts bank/bet info to party chat for all active players.

Use **Settings > PF** to configure the **PF** button. Choose **My World** or **Cross-world**, turn the four-digit password on or off, and select a raid for alliance recruitment. The defaults are My World, password `7777`, a normal party, and The Labyrinth of the Ancients as the preferred alliance raid. A full configuration export includes the password. Shared presets omit it.

Only raids unlocked by your current character appear in the list. If the preferred raid is unavailable, the first unlocked raid is shown. With no unlocked raids, the Alliance switch stays off and PF recruits a normal party. Hover over **PF** to check the current settings. During recruitment, hold **Ctrl** and click the red **END** button to stop recruiting.

### 2.1 Group Detector

The **Group Detector** button syncs your FFXIV group into the plugin. Normal parties use Dalamud's party list; PartyFinder cross-world parties and alliances use FFXIV's `InfoProxyCrossRealm` data so members from every home world are included. The party leader becomes the dealer; all other members become players. The detector polls every second while active.

Alliance support is always active. When an alliance is detected, the local plugin user becomes the dealer and up to 23 other alliance members are synchronized as players. Party/alliance chat prefixes and `/dice` group channels are normalized only at runtime; saved command text is not modified.

When deactivated, the session is cleared and non-active players with zero bank are removed.

In Main View V2, the detector area also supports:

- **Look direction capture**: stores the dealer's current facing direction for Draw Logic card visualization.
- **Start Bank**: starts the stats/bank session from the main page.
- **Clean Data**: clears residual player and Draw Logic debug state while Group Detector is off.

### 2.2 Auto Toggles

Automation buttons appear at the top of the main page. Their visibility can be controlled in **Settings > Automation**.

| Toggle | Effect |
|---|---|
| **Stop ready detection at party change** | Disables ready-detection at party change for the next round. Manual start makes the new party/alliance state as state again and ready-detection works like normal further then. |
| **Auto Player Hand** | Automatically deals the initial hand to each player during the InitialDeal phase. |
| **Auto Dealer Draw** | Automatically draws cards for the dealer until the configured stand rule is reached. Default: soft 17. |
| **Auto Continue** | Starts the next round automatically after the configured delay once the table is ready. Main View V2 shows a progress bar and can show remaining seconds. |
| **Auto Run** | Executes player action triggers (Hit/Stand/DD/Split) automatically when detected. Only appears when regex triggers for player actions exist (see [17 Regex](#17-regex)). When OFF, detected actions highlight the corresponding button instead. |

### 2.3 Dealer Section

A 4-column table showing the dealer's name, cards, points, and controls. Above the dealer row, **Custom Buttons** from the Own Buttons page appear as a button bar (see [14 Own Buttons](#14-own-buttons)). The button bar can be horizontal or vertical, can be popped out, and supports custom styling.

- **Waiting/Payout phase**: Shows the "Start New Round" button.
- **DealerTurn phase**: Shows "Hit" and "Stand" buttons (or "Auto..." if Auto Dealer Draw is on).

### 2.4 Player Table

An 11-column table for all players:

| Column | Description |
|---|---|
| **V** | VIP tier button. Cycles VIP tier for the player when VIP bet limits are configured. Tier affects the player's effective max bet. |
| **A** | Alias button. Opens a popup to set a short display name. The alias replaces the character name in `<t>` token replacements and in the Name column. Clear the alias by saving an empty value or matching the original name. In Version 2 Compact, this column is hidden and double-clicking the player name opens the alias dialog. |
| **J** | Join/Leave toggle. `>` to add inactive player, `X` to deactivate. |
| **R** | Ready-skip toggle. Counts the player as ready for the next round when inter-round detectors can run. |
| **P** | Hold/Bench button. Toggles hold (skip next round), bench (pause mid-round), or return. Hold Ctrl to reveal the adjacent **i** button, which adds that real player's one allowed Imaginary Player and joins it immediately. |
| **Name** | Alias if set. Otherwise the shortest unambiguous name is used: first name, full name when first names collide, or `Full Name@World` when full names also collide. Yellow when it is their turn. Imaginary Player rows use a paler background. |
| **Bank** | Gil balance. Editable when the Bank Input checkbox is enabled. Includes a **"T" button** that runs the individual `BankTell` command. Ctrl-actions can move a leaving player's bank into tips. In Version 2 Compact, Bank-to-Tip and Max Bet buttons are only shown while Shift is held. |
| **Bet** | Current bet amount. Red `!` indicator appears when outside the configured min/max range. The effective max can come from global max bet or VIP tier. |
| **Cards** | Visual card display with suit colors (red for Hearts/Diamonds, white for Spades/Clubs). |
| **Points** | Calculated score. Shows "BJ" (green for natural, yellow for dirty), red strikethrough for busts, or min/max for soft hands. |
| **Controls** | Action buttons during PlayersTurn, "Pay Out" during Payout, "Deal Hand" during InitialDeal, hand editing where available, or Recall after recent state changes. |

### 2.5 Game Phases

The game progresses through five phases. Each phase transition triggers the corresponding command groups (see [13.5 Built-in Command Groups](#135-built-in-command-groups)).

```
Waiting --> InitialDeal --> PlayersTurn --> DealerTurn --> Payout --> Waiting
```

| Phase | Description |
|---|---|
| **Waiting** | No active round. "Start New Round" is available. |
| **InitialDeal** | Dealer draws one card (triggers `DealStart`), then each player gets dealt (triggers `Initial`). |
| **PlayersTurn** | Each player acts in sequence. State prompt groups (`StateHSDS`, `StateHSD`, `StateHS`) announce available actions. |
| **DealerTurn** | Dealer draws until standing or busting (triggers `DealHit`, `DealStand`, `DealerBJ`, `DealerBust`). |
| **Payout** | Results evaluated, banks updated, result commands triggered. Returns to Waiting. |

### 2.6 Nearby Players

When enabled, the **Nearby Players** section appears below the main table. It scans nearby player characters and lists name, world, and distance.

| Control | Effect |
|---|---|
| Distance slider | Sets the nearby range cap from 2 to 100 yalms. Hovering the slider draws a range circle in-world; the circle can also be forced on while Group Detector is active. |
| Sticky | Pauses resorting while you inspect or interact with the list. |
| Star | Marks a player as favorite. Favorites stay visually distinct. |
| Name click | Sends a `/tell` prompt to that player. |
| **J** | Adds the player to the join queue. The queue targets and invites players with `/pcmd add <t>` as space becomes available. |
| **?** | Runs the configured nearby custom command against that player, then restores the previous target when possible. Main View V2 only. |

Main View V2 also draws stable numbers near nearby players' feet so the list can be matched to characters in the world. Sound alerts can play when new players enter range (see [11.4 Nearby Players](#114-nearby-players)).

### 2.7 Emergency and Utility Controls

| Control | Effect |
|---|---|
| **STOP** | Stops the currently running command chain. |
| **PANIC** | Two-step confirmation that suspends and drains the action queue, cancels the running command and restores the session snapshot captured immediately before the round started. Player bank, bet, hands and round state are restored; logs and statistics remain unchanged. |
| **Bank input** | Allows direct editing of player banks. |
| Sticky-note icon | Opens or closes the Notepad window. |
| Restore Previous Session | Appears on launch when a saved session exists; restores players, dealer, game phase, and round-history snapshots. |

---

## 3 Player Actions

All action buttons are disabled while a command chain is executing. Each action pushes a snapshot to the timeline before executing (see [6 Round History](#6-round-history)).

### 3.1 Hit

Draws one additional card for the current hand. Triggers the `Hit` command group (see [13.5 Built-in Command Groups](#135-built-in-command-groups)). If the hand busts, triggers `PlayerBust`. If the hand reaches exactly 21, triggers either `Natural BlackJack Notify` or `Dirty BlackJack Notify` depending on hand type and settings.

### 3.2 Stand

Locks the current hand and advances to the next hand or next player. Triggers the `Stand` command group.

### 3.3 Double Down

Doubles the bet, draws exactly one card, then forces a stand. Triggers the `DD` command group. If the player's bank is insufficient, a payment popup appears requesting a trade.

Availability is controlled by the **Allow Double Down after Split** setting (see [11.1 Gameplay Rules](#111-gameplay-rules)). Only available when the hand has exactly 2 cards.

### 3.4 Split

Splits a two-card hand into two separate hands, each starting with one of the original cards. Requires an additional bet equal to the original. Triggers the `Split` command group, then `SplitDraw` for the new hand's second card.

Split availability is controlled by:
- **Enable Split** (see [11.1 Gameplay Rules](#111-gameplay-rules)): can disable splitting entirely.
- **Identical Split Only** (see [11.1 Gameplay Rules](#111-gameplay-rules)): when on, only identical card values (e.g., J+J) can split; when off, same-score cards (e.g., J+K) can split.
- **Max Hands per Player**: limits total hand count (see [11.1 Gameplay Rules](#111-gameplay-rules)).

### 3.5 Charlie

When **Enable Charlie** is on, a player hand that reaches the configured card count without busting becomes a Charlie hand. Charlie can be configured as an instant win and uses the blackjack-style payout multiplier in the current implementation. The `Charlie Notify` command group announces it.

### 3.6 Triple Down

**Triple Down** is optional and disabled by default. It raises the total stake to three times the original bet, deals exactly two additional cards, and then locks the hand. The `TD` command group announces and rolls both cards.

It is available only on a two-card hand. Advanced rules can allow it after a split and can restrict it to hands at or below a configured score. Its own win multiplier and push-refund rule are configured independently from Double Down.

### 3.7 Imaginary Players (Ghosts)

Hold Ctrl beside a real player's Hold/Bench control and press **i** to create their linked Imaginary Player. The ghost is named `<FirstName> Ghost`, joins the table immediately, and has a separate hand, bet, bank, and alias. There can be only one ghost for each real player.

The referenced real player remains the physical FFXIV player: their messages and `/dice` rolls drive the ghost's turn, and all `/tell` and payout targeting stays with that real player. A ghost with no bank is removed when it is taken out of the round; removing its referenced real player also removes the ghost.

---

## 4 Betting and Bank

### 4.1 Bet Limits

Each player's bet is validated against the configured minimum and effective maximum. A red `!` indicator appears next to out-of-range bets, and clicking it navigates to the corresponding setting.

The effective maximum is resolved in this order:

1. Matching active VIP entry for the player's VIP tier.
2. Active VIP tier 0 fallback entry.
3. Global max bet.

The `<betrange>` token formats the minimum, maximum, and active VIP limits for chat messages.

### 4.2 Bank Input and Trade Detection

Enable the **Bank Input** checkbox (top-right of the player table) to allow manual editing of player banks.

Banks are also updated automatically through trade detection. When a player trades Gil to you, regex patterns detect the trade partner, amounts, and completion (see [17.4 Default Patterns](#174-default-patterns)). The trade amount is applied to the matching player's bank automatically.

### 4.3 Ghost Bank Routing

When a regex-triggered **BankTell** is received for a real player with an Imaginary Player, BJB queues two tells to that real player: the real account first, then the ghost account. Each tell, including the final one, reserves a 1.1-second queue pause so it cannot overlap subsequent chat commands. The manual **T** button remains an individual-account tell.

The standard **Bank Transfer** regex accepts the following commands from the referenced real player (Auto Run must be enabled):

| Command | Effect |
|---|---|
| `transfer 25k` | Moves up to 25,000 Gil from the real player's bank to the ghost bank. |
| `transfer -25k` | Moves up to 25,000 Gil from the ghost bank back to the real player's bank. |
| `transfer half` / `transfer 50%` | Moves half of the real player's bank to the ghost, rounded down to 1,000 Gil. |
| `transfer min` / `transfer max` | Tops the ghost bank up to the configured minimum or maximum bet. It never transfers Gil back. |

Every transfer is capped by the sending account's available Gil, so neither account can become negative. A successful transfer automatically queues the paired BankTell information. `withdraw all` and `withdraw everything` pay both linked banks out in sequence; a partial withdrawal only uses the real player's bank.

---

## 5 Payouts

### 5.1 Pay Out Button

During the Payout phase, each player row shows a "Pay Out" button. Clicking it initiates a payout for that player's current bank balance.

### 5.2 Payout Management

Payouts are handled by BlackJack Buttler's internal **Payout Management** system. It targets and focus-targets the payout player, opens trade, enters Gil in chunks capped at 1,000,000, and continues until the player's bank reaches 0 or the payout is cancelled.

For an Imaginary Player, the associated real player remains the trade recipient. This lets the ghost keep an independent bank while all physical payout interaction is correctly routed to its owner.

### 5.3 Payout Helper

During an active payout, the plugin opens a floating **Payout Management** window that:

- Shows remaining bank and current trade chunk.
- Provides a cancel button that stops automatic continuation.
- Uses manual trade confirmation by default, or auto-confirms when enabled in settings.

### 5.4 Bank to Tips

When clearing or removing a player, Ctrl-modified actions can transfer the remaining bank into the stats tip counter instead of simply clearing it. A short undo window is shown after Bank to Tips so accidental transfers can be reversed.

---

## 6 Round History

### 6.1 Timeline and Snapshots

Every player action (hit, stand, DD, split, deal) pushes a snapshot of the entire game state to the timeline. Snapshots capture all player hands, banks, the dealer state, the deck shoe, and the current phase. Up to 100 snapshots are retained per session.

### 6.2 Rewinding

The **Round History** page displays snapshots grouped by participant. Each entry shows the timestamp, action reason, and a summary of the hand at that point.

Click `[` to jump backward to a snapshot, or `]` to jump forward. Rewinding restores the full table state (all players, dealer, deck) to that exact point. The timeline is locked once the dealer has drawn cards during the DealerTurn phase to prevent inconsistencies.

---

## 7 Backup Viewer

The **BackupViewer** is a standalone desktop application (Windows + Linux) for viewing and editing BlackJack Buttler plugin data outside of FFXIV. It auto-detects your plugin configuration path and provides read/write access to:

- **Configuration** — View and edit all plugin settings.
- **Session Data** — Browse saved game sessions and round history.
- **Logs and Statistics** — Read plugin logs and review accumulated stats.

No installation or .NET runtime required — the release zips are fully self-contained.

Download the latest release from [GitHub](https://github.com/NeoGriever/BlackJackButtler-BackupViewer/releases).

---

## 8 Statistics

### 8.1 Bank Session

Switch **Stats activated** on to start a session and off to save its closing balance and time. **Settings** and **Extra Stats** start collapsed. The **Old Layout** checkbox at the top right restores the previous controls, including start time and starting balance corrections.

**Extra Stats** summarizes the current session from the dealer’s perspective. Its **Profit** reverses the sign of the manager report’s **Result**. For example, 50,000 gil goes to the dealer and −50,000 gil goes to the manager. The house float is returned separately. Both views have their own **Copy** button for a formatted code block.

Choose Detached tracking before starting a session. Off uses your inventory balance by default. On uses an internal bank that counts deposits from active players and subtracts payouts to them. Paying out more than you received takes the bank below zero.

If you host multiple games in the same party, turn off Auto Activate Trading Players in the automation settings and activate blackjack players manually. A trade with an active blackjack player counts even if that player intended it for another game.

With Detached tracking enabled, manual starts and manual table opening ask for confirmation when starting statistics. Start new at 0 resets the bank, tips and elapsed time. Continue resumes the last stopped detached session and excludes the break from wages. Cancel leaves tracking stopped. Clear Statistics discards the option to continue the displayed session and keeps its archived report.

When **Auto-Stats at table Open** is enabled, the TableOpen timer action starts statistics without a prompt. Normal tracking uses the current inventory balance. Detached tracking starts a fresh bank at zero with no tips or elapsed time. An already running session continues unchanged.

| Field / Control | Description |
|---|---|
| **Start Bank / End Bank** | Starts or stops the bank session. The tracking mode stays locked while recording. |
| **Start Bank edit** | The pencil corrects the starting inventory balance. The detached starting balance is always zero. |
| **Start Time edit** | Accepts `M/D/YYYY HH:MMam|pm` style input for correcting the session start time. |
| **Tips** | The ring adds by default. Hold Shift to subtract or enter a signed adjustment such as −5000 with **+ Custom**. |
| **Cut / Payout %** | Percentage of profit to pay out. Losses never create a positive payout. |
| **Wage type** | Pay once with Fixed or per 1, 15, 30, 60 or 120 minutes. |
| **Up / Down / Even** | Round partial intervals up, down or to the nearest interval. Even rounds a half interval up. |
| **Subtract player banks from profit** | Subtracts active player bank balances before calculating profit. |
| **House Bank** | Turn this off to exclude the float while retaining the amount. When on, the report adds it back in "Return to mngr". |
| **Hashed Stats** | Adds an integrity hash to copied calculation output. |

The **Copy** button copies the visible calculation as a formatted code block.

### 8.2 Round Log

The **Round Log** tab is a persistent log of completed rounds. It records timestamps, pending joins, player results, and post-round events. Set **UTC Offset** once so copied timestamps match your local venue time.

Controls:

- **Copy All** copies the full persistent round log as a formatted code block.
- **Clear** requires Ctrl and clears the persistent log.

---

## 9 Notepad

A simple text area accessible from the main page via the sticky-note icon. Content is persisted across sessions. Useful for tracking house rules, player notes, or anything else.

---

## 10 Settings (Beginner)

These settings are visible at all user levels.

### 10.1 User Level

Switch between Beginner, Advanced, Dev, and Custom. Custom mode lets you choose visible pages from the navigation edit controls.

### 10.2 Main View and Navigation

| Setting | Description |
|---|---|
| **Main View** | Switches between Main View Classic and Version 2. Version 2 adds reorganized header controls, auto-continue bar support, and in-world nearby numbering. |
| **Version 2 Density** | Version 2 only. Switches between Normal and Compact. Compact reduces spacing, uses smaller text, hides the Alias column, removes numeric +/- buttons in player Bank/Bet inputs, and shows Bank-to-Tip / Max Bet only while Shift is held. |
| **Menu Style** | Chooses between Burger Menu and Sidebar navigation. |

### 10.3 Command Speed and Recall Unlock

A multiplier applied to all command step delays at execution time. Slider range: 0.1x to 4.0x (rounded to 0.05 increments).

- `1.00x` = normal speed
- `0.50x` = twice as fast
- `2.00x` = twice as slow
- Minimum effective delay is always 0.3 seconds.

In Settings V2, Command Speed is under **Time & Delay** and ranges from 0.1x to 2.0x. **Recall Unlock** controls how long the Recall button remains locked after a state change before it can restore a previous snapshot.

### 10.4 Bet Limits

Configure the minimum and maximum allowed bet. Out-of-range bets show a red indicator on the player table. Advanced Settings V2 can replace the simple max with multiple VIP entries (see [11.3 Betting and VIP Limits](#113-betting-and-vip-limits)).

### 10.5 Button Style

Two color pickers for customizing the appearance of interactive UI elements:

- **Bg**: Background color for buttons (default: dark grey).
- **Text**: Text color applied to all interactive controls — buttons, inputs, sliders, combo boxes, and dropdowns (default: white).

---

## 11 Settings (Advanced)

These settings require **Advanced** user level or higher.

### 11.1 Gameplay Rules

| Setting | Default | Description |
|---|---|---|
| First Deal, then Play | On | Deals hands to all players first, then starts turns. Off: deal and play per player. |
| Dealer Stands on | Soft 17 | Controls whether dealer auto-draw stands on soft/hard value and which score threshold is used. |
| Hide Card Suits | Off | Hides suit display in card strings/UI. |
| Enable Split | On | Enables or disables split actions. |
| Identical Split Only | On | Only identical cards can split (e.g., J+J). Off: same-score cards can split (e.g., J+K). |
| Enable Double Down | On | Enables or disables double down actions. |
| Allow Double Down after Split | Off | Permits DD on hands created by a split. |
| Refund DD on push | Off | On: full doubled bet is returned on push. Off: only original bet is returned. |
| Enable Triple Down | Off | Enables the three-times-total-stake action that draws exactly two compulsory cards. |
| Allow Triple Down after Split | Off | Permits Triple Down on hands created by a split. |
| Limit Triple Down to points | Off | Restricts Triple Down to the configured maximum score (10 by default). |
| Refund TD on push | On | On: returns the full Triple Down stake on push. Off: returns one third. |
| Blackjack Tie Rule | Always Push | Other modes let player natural BJ win, dealer natural BJ win, or natural BJ beat dirty BJ. |
| Enable Dirty Blackjack | On | Allows 21 with 3+ cards to be treated as dirty blackjack instead of normal 21 behavior. |
| Enable Charlie | Off | Enables configured-card-count Charlie hands. |
| Charlie Instant Win | On | Charlie wins immediately against the dealer result when enabled. |
| Small Result Message | Off | Sends one compressed result message instead of individual messages per player hand. |
| Short-Result configuration | Four templates | Edit the Winners, Pushed, Lost and Busted sections of the combined message. |

In **Settings → Rules → Short-Result configuration**, use `${winners}`, `${pushed}`, `${lost}` and `${busted}` for the names in each section. For example, `Winners: ${winners}` produces `Winners: Alice, Bob`. Empty categories are skipped by default. Check a row to show its alternative text when empty. You can edit that text even with the checkbox off. The plugin joins the visible sections with ` | ` and supplies the combined message as `${results}` or `<results>` in commands.

Split hands are limited by **Max Hands** (range: 2-10). Charlie card count is configurable from 3-9.

| Multiplier | Default | Description |
|---|---|---|
| Normal Win | 1.00x | Payout multiplier for standard wins. |
| Natural BJ (2 cards) | 1.50x | Payout for a natural blackjack (Ace + 10-value in 2 cards). |
| Dirty BJ (3+ cards) | 1.00x | Payout for reaching 21 with 3+ cards. |
| Charlie | Uses BJ multiplier | Payout used when Charlie wins. |
| Split | 1.00x | Payout multiplier for split hands. |
| Double Down | 1.00x | Payout multiplier for Double Down hands. |
| Triple Down | 1.00x | Payout multiplier for Triple Down hands. |

Payout formula: `bank += bet + (bet * multiplier)`.

### 11.2 Automation

| Setting | Description |
|---|---|
| Enable Automation | Master toggle. Disabling it also clears active automation states. |
| Enable Auto Dealer Draw | Shows/hides the Auto Dealer Draw button. |
| Enable Auto Player Hand | Shows/hides the Auto Player Hand button. |
| Enable Auto Continue | Shows/hides the Auto Continue button. |
| Auto-Continue Delay | Delay before automatically starting the next round. Range: 10-180 seconds. |
| Show remaining seconds | Shows countdown text on the Auto Continue bar in Main View V2. |
| Enable Auto Run | Shows/hides Auto Run for regex-driven player actions. |

### 11.3 Betting and VIP Limits

In **Settings > Bet**, **Default** stays checked at the bottom of the list. Select one other preset to override it. Uncheck or delete that preset to return to Default. Changes to the effective limits apply immediately.

**Add new Preset** copies the effective limits to the top of the list. Use **D** to duplicate a preset or hold **Ctrl** and click **X** to delete it. Copies start inactive with automatic activation off. Expand a preset to edit its limits, change its position or enable automatic activation at a housing address. The first matching preset takes priority.

Timers and the betting preset list are independent of general presets. If existing user presets contain different bet amounts or active tiers, their **Settings > Bet** checkboxes remain available. Applying those limits selects a matching betting preset or creates one.

| Entry Kind | Description |
|---|---|
| **Min-Bet** | Active minimum bet entries. The main player table validates below this value. |
| **Normal** | Highest active normal limit when no VIP tier matches. |
| **VIP** | Maximum stake for a specific VIP level. |

The player table's **V** button cycles player VIP tiers. A tier can be resolved by player name/world and changes the player's effective maximum bet.

### 11.4 Nearby Players

Nearby Players is off by default and will be removed soon. To use it, turn on **Settings > System > Other Settings > Nearby Player Feature Toggle**.

| Setting | Description |
|---|---|
| Enable nearby Players Feature | Shows or hides the Nearby Players section on the main page. |
| Nearby Player Columns | Number of columns in Main View V1. Main View V2 uses one list with stable in-world numbers. |
| No auto dequeue | Keeps queued players in the join queue even after they stay out of range for 90 seconds. |
| Always show range circle | Draws the distance circle while Group Detector is active. |
| Nearby Player Custom Command Button | Selects an Own Button/command group for the `?` button in Main View V2. |
| Enable Sound on player enter range | Plays an audio file when a new player enters range. |
| Volume / Cooldown / Mode | Controls sound volume, minimum time between alerts, and Iterative/Random/First-only file selection. |
| Files | List of sound files used by nearby alerts. |

### 11.5 Visual Settings

| Area | Description |
|---|---|
| Popout Bar | Locks button-bar position, chooses horizontal/vertical layout, fixed width, and background color. |
| Ingame Drawer | Controls scale, vertical hand spacing and X/Y/Z offsets in yalms, and rotation in degrees. |
| Suits | Pick each suit color and preview it on black and white. |

In **Settings > Theme**, expand a theme and open **Buttons**. **General Buttons** has separate styles for Default, Active and Highlight. **Custom Buttons** sets the defaults for command shortcuts. Each style includes background and text colors, font, size and padding on each side. Missing values come from **Base**. Individual shortcut overrides take precedence.

### 11.6 System Settings

**Reset Default Config File** (Ctrl+Shift to unlock): Resets the defaults snapshot file. This affects what "Reset to Default" uses as its baseline for messages, regex, and commands.

Additional system controls:

- **Disable Update Popup** suppresses the version/update popup.
- **Automatic Alliance Support** enables dynamic 24-player alliance detection and runtime alliance chat/dice routing. The related selector chooses the Command or Custom Button executed by the Nearby `J` button while in alliance mode.
- **Wait-Range expanded** increases command step delay range beyond the default limit.
- **Hashed Stats** controls whether stats copies include an integrity hash.
- **Export/Import Config File as JSON** writes or reads the full plugin config through a file dialog.

---

## 12 Messages

*Requires Advanced user level.*

### 12.1 Message Batches

A message batch is a named collection of text strings. When referenced from a command step, one message is selected from the batch according to its selection mode. This provides variety in dealer responses.

### 12.2 Selection Modes

| Mode | Behavior |
|---|---|
| **Random** | Picks a random message from the batch each time. |
| **First** | Always returns the first message. |
| **Iterative** | Cycles through messages in order, wrapping around. |

### 12.3 Standard vs Custom Batches

Standard batches ship with the plugin and can be hidden via the **Hide Standard Batches** setting. They can be reset to defaults independently. Custom batches are user-created and fully editable.

### 12.4 Default Batch List

The following batches are included by default:

| Batch Name | Used By | Purpose |
|---|---|---|
| Dividor | Multiple groups | Separator line (`=========================`). |
| Match Results | `ResultSmall` | Compressed result summary using `<results>`. |
| Player Deal Hand | `Initial` | Messages when dealing a player's starting hand. |
| Player State Messages HSDS | `StateHSDS` | Prompt when player can Hit, Stand, DD, or Split. |
| Player State Messages HSD | `StateHSD` | Prompt when player can Hit, Stand, or DD. |
| Player State Messages HS | `StateHS` | Prompt when player can Hit or Stand. |
| Player DD Forced Stand Messages | `PlayerDDForcedStand` | Announced when DD hand is locked. |
| Player Draw Messages | `Hit` | Messages when a player hits. |
| Player Stand Messages | `Stand` | Messages when a player stands. |
| Player DD Messages | `DD` | Messages when a player doubles down. |
| Player DD Messages Stand | `DD` | Confirmation after DD card is drawn. |
| Player TD Messages | `TD` | Announcement when a player chooses Triple Down. |
| Player TD First Card Messages | `TD` | Announcement after the first compulsory TD card. |
| Player TD Messages Stand | `TD` | Confirmation after the second TD card locks the hand. |
| Player TD Forced Stand Messages | `PlayerTDForcedStand` | Confirmation when a Triple Down hand is locked by its second card. |
| Player Split Messages | `Split` | Messages when a player splits. |
| Player Split Draw Messages | `SplitDraw` | Messages when drawing for a split hand. |
| Player BlackJack Messages | `Natural BlackJack Notify` | Natural blackjack announcement (party chat). |
| Player BlackJack Messages Shout | `Natural BlackJack Notify` | Natural blackjack announcement (shout). |
| Player Dirty BlackJack Messages | `Dirty BlackJack Notify` | Dirty blackjack announcement. |
| Player Charlie Messages | `Charlie Notify` | Charlie hand announcement. |
| Player Busts Messages | `PlayerBust` | Bust announcement. |
| Dealer Draw Messages | `DealStart` | Round-start dealer draw announcement. |
| Dealer Hit Messages | `DealHit` | Dealer hit announcement. |
| Dealer Stands Messages | `DealStand` | Dealer stand announcement. |
| Dealer Blackjack Messages | `DealerBJ` | Dealer blackjack announcement. |
| Dealer Busts Messages | `DealerBust` | Dealer bust announcement. |
| Hand Reaction Messages | `Stand` | Commentary on the player's final hand. |
| Win Messages | `ResultPlayerWin` | Individual win announcement. |
| Push Messages | `ResultPlayerPush` | Individual push announcement. |
| Bust Messages | `ResultPlayerBusted` | Individual bust result. |
| Lost Messages | `ResultPlayerLost` | Individual loss announcement. |
| Payment Reminder | Payout flow | Tell sent when a player owes Gil for DD/Split. |
| Bank Tell Messages | `BankTell` | Bank/bet information sent in the configured tell. |

All default messages support context tokens like `<t>`, `<n>`, `<points>`, `<cards>`, and variable references like `${HandIndex}` and `${dealerpoints}` (see [13.3 Context Tokens](#133-context-tokens) and [18 Variables](#18-variables)).

---

## 13 Commands

*Requires Advanced user level.*

The **Commands** page contains two tabs:

- **Commands**: built-in command chains used by the blackjack engine.
- **Own Buttons**: custom command groups that appear as buttons above the dealer row.

### 13.1 Command Groups and Steps

A command group is a named sequence of steps. Each step has:

- **Enabled**: Toggle to skip the step without deleting it.
- **Text**: The command or chat message to send (e.g., `/p Hello` or `/dice party 13`).
- **Delay**: Wait time after this step (0.5s - 12.0s default, up to 30.0s with Dev Unlock — see [19 Debug](#19-debug)), multiplied by the Command Speed setting.
- **Grp**: Group assignment (0-9) for Command Line Groups (see [13.6 Command Line Groups](#136-command-line-groups)).

Steps execute sequentially. If a step contains `/dice`, the executor pauses until a dice result is detected (30-second timeout).
Group commands are routed at runtime: `/p`, `/party`, `/a`, `/alliance`, and group-targeted `/dice` commands are normalized to the currently detected party or alliance without changing the configured step. Dice results are recognized from Party, CrossParty, Alliance, and RandomNumber chat log kinds. Native chat content IDs identify the dealer independently of FFXIV's abbreviated name-display setting.
Gameplay actions and their follow-ups share one execution queue. PANIC suspends this queue, invalidates pending work and waits for the running action to stop before restoring the round-start snapshot.

### 13.2 Message References

Use `#{Batch Name}` in a command step to pull a message from a batch (see [12 Messages](#12-messages)).

```
/p #{Player Draw Messages}
```

This resolves to one message from the "Player Draw Messages" batch based on its selection mode. The pulled message is further processed through the full pipeline (context tokens, variable replacement).

### 13.3 Context Tokens

These tokens are replaced with live game data during command execution:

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

Context tokens also support variable syntax (`${...}`) for session variables (see [18 Variables](#18-variables)).

`${isSinglePlayer}` is `1` when exactly one active player is not on hold, and `0` otherwise. It is updated before each command step. To run a command only when there is not exactly one player, use `/if ${isSinglePlayer} 0 | command | skip`. The final `skip` also omits the command's delay when the condition is false.

For command chains shared with older plugin versions, use `/if ${runUnlessSinglePlayer} | command | skip` instead. This variable is empty with exactly one active player and `1` otherwise. Older versions leave the unknown variable placeholder unchanged, so their `/if` condition stays nonempty and the command still runs.

For `/tell <t>` and `/t <t>` commands, the first `<t>` must remain the actual FFXIV target token. Use `<.>` when a tell command needs to literally preserve that first target token while still allowing later `<t>` occurrences to become the player's alias/name.

The standard BankTell command is `/t <.> <n>: #{Bank Tell Messages}`. `<.>` preserves the actual physical tell target, while `<n>` identifies the account being reported; this keeps Ghost account tells routed to their referenced real player.

### 13.4 Processing Pipeline

Every command step goes through four processing stages in this exact order:

1. **Context Tokens** - `<t>`, `<points>`, `<cards>`, `<winners>`, etc. are replaced.
2. **PlayerScore** - `+{PlayerScore}` is replaced with the target's best score.
3. **Message References** - `#{Batch Name}` is resolved (the pulled message also goes through steps 1, 2, and 4).
4. **Variable Replacement** - `$${...}` (consume-on-read) and `${...}` (persistent read) are replaced.

See [Appendix A](#a---processing-pipeline-summary) for a visual summary.

### 13.5 Built-in Command Groups

| Internal Name | Display Name | Trigger |
|---|---|---|
| `Initial` | Player Start | Player's initial hand is dealt. |
| `Hit` | Player Hit | Player chooses to hit. |
| `Stand` | Player Stand | Player chooses to stand. |
| `DD` | Player Double Down | Player chooses to double down. |
| `TD` | Player Triple Down | Player chooses Triple Down; two compulsory cards follow. |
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
| `ResultSmall` | *(internal)* | Compressed result message (when Small Result is on). |
| `ResultPlayerWin` | *(internal)* | Individual player win (when Small Result is off). |
| `ResultPlayerPush` | *(internal)* | Individual player push. |
| `ResultPlayerBusted` | *(internal)* | Individual player bust result. |
| `ResultPlayerLost` | *(internal)* | Individual player loss. |
| `StateHSDTS` | *(internal)* | Prompt: Hit, Stand, DD, TD, Split available. |
| `StateHSTS` | *(internal)* | Prompt: Hit, Stand, TD, Split available. |
| `StateHSDT` | *(internal)* | Prompt: Hit, Stand, DD, TD available. |
| `StateHST` | *(internal)* | Prompt: Hit, Stand, TD available. |
| `StateHSDS` | *(internal)* | Prompt: Hit, Stand, DD, Split available. |
| `StateHSD` | *(internal)* | Prompt: Hit, Stand, DD available. |
| `StateHS` | *(internal)* | Prompt: Hit, Stand available. |
| `BankTell` | Bank Tell (Individual) | Bank/bet info tell for a player. |

### 13.6 Command Line Groups

Command Line Groups allow multiple command steps within a group to be tagged with a shared **GroupId** (1-9). When the command group triggers, only **one step per GroupId** is selected and executed. Steps with GroupId 0 (the default) are ungrouped and always execute normally.

**Setting the GroupId**: Each step row shows a **Grp** column with a drag field (0-9). Steps sharing the same GroupId are visually grouped together in the table with a colored header.

**Selection Modes** (per GroupId):

| Mode | Behavior |
|---|---|
| **Iterative** | Cycles through the enabled steps in order, advancing the index on each trigger. |
| **Random** | Randomly picks one enabled step from the group on each trigger. |

Toggle between modes by clicking the mode button in the group header.

**Use case**: Create multiple formulations for the same game event (e.g., three different "Player Hit" messages) and assign them the same GroupId. The plugin selects one per trigger, adding natural variety without duplicating command groups.

Command Line Groups are supported in both built-in command groups and Own Buttons (see [14 Own Buttons](#14-own-buttons)).

---

## 14 Own Buttons

*Requires Advanced user level.* Own Buttons are managed in **Commands > Own Buttons**. See also [13 Commands](#13-commands) for syntax.

Custom command groups that appear as buttons above the dealer row on the main page. They use the same step format and processing pipeline as built-in command groups, including support for Command Line Groups (see [13.6 Command Line Groups](#136-command-line-groups)).

- Click "Add Group" to create a new custom group with a unique name.
- Each group has the same step editor (enable, text, delay, group assignment, reorder, delete).
- When clicked on the main page, the group executes against the current turn player (or dealer if no player is active).
- Delete a group by holding Ctrl and clicking "Delete Group".

---

## 15 Draw Logic

*Requires Dev user level.*

Draw Logic is a scriptable in-world drawing system. It can render cards, text, shapes, and debug visualizations around the dealer and players. The default entry, **Player Hands**, draws each hand in a fan facing the camera. **Settings > Visual** controls card scale, X/Y/Z offsets in yalms, rotation in degrees and the four suit colors. **Vertical hand spacing** sets the distance between hands after a split. The default is 0.30 yalms at 1× scale. Adjusting the spacing leaves the first hand in place. Unedited copies of the previous default script upgrade automatically.

### 15.1 Entries and Start Entry

Each Draw Logic entry has:

- **Name**: unique display name used in the entry list and Start Entry selector.
- **Iterate**: when enabled, the script runs once per active player plus the dealer.
- **Active**: enables or disables the entry.
- **Script Path**: relative path to the script file in the plugin config `drawlogic` directory.

The **Start Entry** selector chooses which entry is executed every frame. `(None)` disables world drawing without deleting entries.

### 15.2 Script Files and Auto-Reload

Draw Logic scripts are stored as text files in the plugin config directory, normally under `drawlogic/`. Inline scripts from older config versions are migrated to files automatically.

Controls:

| Control | Effect |
|---|---|
| **Reload** | Reloads the current script file into the plugin. |
| **Create Default** | Hold **Ctrl** and click to load **Player Hands**. Edited files are preserved. |
| **Edit** | Opens an inline editor for the script text and can save back to the file. |
| **Auto-Reload** | Available in Debug Mode; watches one selected script and reloads it when the file changes. |
| **Delete** | Soft-deletes the script file by renaming it with a `.del.DATE.TIME.txt` suffix where possible. |

Visual offset, scale, rotation, and suit colors are configured in **Settings > Visual > Ingame Drawer** and **Suits**.

### 15.3 Debug Mode

Debug Mode opens a debug hand panel and enables Auto-Reload. The separate Draw Logic Debug window helps test script output without relying on a live table state.

The Draw Logic documentation button (`?`) opens the built-in syntax reference. The full external docs are also kept in [DrawCodeDocs.en.md](/home/mind/Schreibtisch/Projects/Dalamud/plugins/BlackJackButtler/DrawCodeDocs.en.md) and [DrawCodeDocs.de.md](/home/mind/Schreibtisch/Projects/Dalamud/plugins/BlackJackButtler/DrawCodeDocs.de.md).

---

## 16 Presets

*Requires Advanced user level.*

Presets are configuration snapshots that save and restore your plugin setup. Use them to switch between different table configurations (e.g., casual vs. high-stakes, different venue themes).

**Operations**:

| Action | Description |
|---|---|
| **Create** | Saves a named snapshot without timers or betting presets. |
| **Update Snapshot** | Overwrites the snapshot with the current configuration. |
| **Apply** | Restores selected categories from the snapshot to the active configuration. |
| **Delete** | Permanently removes the preset (requires Ctrl key held). |

**Granular Categories**: When applying a preset, you can choose which parts to restore:

| Category | Includes |
|---|---|
| **Settings** | Multipliers, gameplay rules, UI colors, automation, visual and system settings. Nearby options require the feature toggle. Bet limits are available only for legacy presets with different limits. |
| **Standard Commands** | Built-in command groups. |
| **Own Buttons** | Custom command groups and custom button order. |
| **Messages** | All message batches. |
| **Regexes** | All user regex entries. |

The currently active preset name is displayed in the window title. A `*` indicates the active config differs from the applied preset. Presets can be imported/exported individually or as one combined JSON file.

Preset assignment category checkboxes can be shown or hidden with **Show Assigment Rule Options**. Hovering a category checkbox subtly highlights the related navigation source in orange, such as Settings, Commands, Messages, Regex, or Draw Logic. The preset preview is shown in a dedicated right-side column and starts from the current active configuration. Use the `>` button next to **Use** to add presets to the temporary preview stack; each selected preset is numbered in application order. The button changes to `<` while selected and removes that preset from the preview stack. **Back to current** clears the stack, and **Use as shown** applies the stacked presets in the displayed order.

The preview simulates the logical party-chat output in engine order and includes the fixed Debug dice sequence as simulated system rolls.

---

## 17 Regex

*Requires Dev user level.*

### 17.1 Regex Entries

Each regex entry has:

- **Name**: Identifier for the entry.
- **Enabled**: Toggle on/off.
- **Patterns**: One or more regex patterns (matched against sanitized chat messages). FFXIV Private Use Area characters are stripped and multiple spaces collapsed before matching.
- **Case Sensitive**: Toggle for case-sensitive matching.
- **Mode**: `SetVariable` or `Trigger`.
- **Action**: The action to execute when a pattern matches (Trigger mode only).
- **Action Param**: Additional parameter for certain actions (e.g., batch name for `TakeBatch`).

Patterns are evaluated in order. The first matching pattern within an entry wins, and the first matching entry wins (no further entries are checked for that message).

The Regex page separates built-in standard entries from custom entries. Custom regex entries are shown in their own list below the standard list and can be reordered with up/down controls for easier organization.

### 17.2 SetVariable Mode

When mode is `SetVariable`, a match stores the sanitized chat message text as a session variable with the entry's name. This variable can then be used in command steps via `${name}` (see [18 Variables](#18-variables)).

### 17.3 Trigger Actions

When mode is `Trigger`, the matched pattern executes one of these actions:

| Action | Description | Cross-ref |
|---|---|---|
| `None` | No action. | |
| `BetInformationChange` | Highlights the player's bet field. | [4.1](#41-bet-limits) |
| `WantHit` | If Auto Run is on, executes hit. If off, highlights the Hit button. | [3.1](#31-hit) |
| `WantStand` | If Auto Run is on, executes stand. If off, highlights the Stand button. | [3.2](#32-stand) |
| `WantDD` | If Auto Run is on, executes DD. If off, highlights the DD button. | [3.3](#33-double-down) |
| `AutoTripleDown` | If Auto Run is on, executes Triple Down. If off, highlights the TD button. | [3.6](#36-triple-down) |
| `WantSplit` | If Auto Run is on, executes split. If off, highlights the Split button. | [3.4](#34-split) |
| `BankOut` | Highlights the Pay Out button for the player. | [5.1](#51-pay-out-button) |
| `TradePartner` | Sets the trade partner name (captured from regex group 1). | [4.2](#42-bank-input-and-trade-detection) |
| `TradeGilIn` | Adds incoming Gil amount (group 1) to the trade buffer. | [4.2](#42-bank-input-and-trade-detection) |
| `TradeGilOut` | Subtracts outgoing Gil amount (group 1) from the trade buffer. | [4.2](#42-bank-input-and-trade-detection) |
| `TradeCommit` | Applies the trade buffer to the matched player's bank. | [4.2](#42-bank-input-and-trade-detection) |
| `TradeCancel` | Resets the trade state. | [4.2](#42-bank-input-and-trade-detection) |
| `TakeBatch` | Sends a message from the batch named in ActionParam to party chat. | [12 Messages](#12-messages) |
| `DiceRollValue` | Parses the dice result (group 1), maps it to a card, applies it to the current target. | |
| `HighlightBet` | Highlights the player's bet field. | |
| `HighlightPayout` | Highlights the Pay Out button. | |
| `HighlightAlias` | Highlights the Alias button. | |
| `HighlightPause` | Highlights the Pause/Hold button. | |
| `HighlightLeave` | Highlights the Leave button. | |
| `HighlightJoin` | Highlights the Join button. | |
| `HighlightHit` | Highlights the Hit button (once-consistent: only if no action button is already highlighted). | |
| `HighlightStand` | Highlights the Stand button (once-consistent). | |
| `HighlightDD` | Highlights the DD button (once-consistent). | |
| `HighlightSplit` | Highlights the Split button (once-consistent). | |
| `NextRound` | Counts as a "vote" for a new round. When all active players have voted, auto-starts (if Auto Run is on) or highlights the Start New Round button. | |
| `BankTell` | If Auto Run is on, queues the player's bank tell; a linked ghost receives a second tell routed to the real player. If off, highlights the Tell button. | [4.3](#43-ghost-bank-routing) |
| `BankTransfer` | Moves Gil between a real player and their linked ghost using the captured command parameter, then queues paired BankTells. | [4.3](#43-ghost-bank-routing) |
| `ExecuteOwnButton` | Executes the Own Button command group named in ActionParam. | [14 Own Buttons](#14-own-buttons) |

### 17.4 Default Patterns

These regex entries are pre-configured and support both English and German game clients:

| Name | Action | Pattern Summary |
|---|---|---|
| Trade: Inbound | `TradePartner` | Captures player name from incoming trade request. |
| Trade: Outbound | `TradePartner` | Captures player name from outgoing trade request. |
| Trade: Gil In | `TradeGilIn` | Captures Gil amount received. |
| Trade: Gil Out | `TradeGilOut` | Captures Gil amount handed over. |
| Trade: Success | `TradeCommit` | Detects trade completion. |
| Trade: Cancel | `TradeCancel` | Detects trade cancellation. |
| Dice: Blackjack Logic | `DiceRollValue` | Captures the rolled number from `/dice party` results. |
| Bank Transfer | `BankTransfer` | Matches `transfer <amount|half|50%|min|max>` for linked real/ghost bank management. |

---

## 18 Variables

*Requires Dev user level.*

### 18.1 Variable Syntax

Two replacement syntaxes are available in command steps and messages:

| Syntax | Behavior |
|---|---|
| `${name}` | Replaced with the variable's value. Value persists after replacement. |
| `$${name}` | Replaced with the variable's value. **Value is cleared after replacement** (consume-on-read). |

Variables are processed as the final step of the [processing pipeline](#134-processing-pipeline). `$${...}` replacements are processed before `${...}` to allow one-time values to take priority.

### 18.2 Built-in Variables

These variables are set automatically by the game engine:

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

### 18.3 Manual Variables

On the Variables page, click "+ Add Manual Variable" to create custom variables. These can be referenced in command steps and messages via `${name}` or `$${name}`.

Each variable row shows:
- Editable name and value fields.
- Copy buttons for `${name}` and `$${name}` syntax.
- Delete button.

---

## 19 Debug

*Requires Dev user level.*

### 19.1 Debug Mode and Test Data

Enabling Debug Mode creates test player data and allows playing a full game without a real party. Dice commands are simulated internally. **Generate new Players** adds mock players until the debug group has 7 players and is disabled once the group is full.

**Fast Tests** mode reduces all command delays to 0.2 seconds.

**Dev: Unlock Wait Timer**: Increases the maximum command step delay from 12s to 30s. When deactivated, any steps with delays above 12s are automatically clamped back to 12s. This is useful for command groups that need longer pauses (e.g., emote sequences).

### 19.2 Log Viewer

The debug page shows a reverse-chronological log of all internal events:

- Command execution steps and processed text.
- Regex matches and trade events.
- Targeting changes and engine state transitions.
- Chat messages (flagged separately).

Controls:
- **Verbose** toggle: Show all log entries vs. chat-only.
- **Popout Log**: Opens the log in a separate window.
- **Copy All**: Copies all visible entries to clipboard with a header.
- **Clear Log**: Empties the log buffer (max 15,000 entries).
- **Run /xllog**: Opens the Dalamud log.

---

## 20 Macro Import

*Requires Dev user level.* Imports FFXIV macros into command groups (see [13 Commands](#13-commands)).

### 20.1 Import Process

1. The page lists all non-empty macros from both Character (C) and Global (G) macro sets.
2. For each macro, select a target command group from the dropdown (built-in or custom).
3. A preview table shows how the macro will be parsed into command steps.
4. Click "Try to import" to replace the target group's steps with the parsed macro content.

Clicking a macro's tag button (e.g., `C00`) opens the in-game macro editor for that macro.

### 20.2 Wait Time Parsing

The importer recognizes two wait time formats:

| Format | Example | Result |
|---|---|---|
| Inline `<wait.N>` | `/p Hello <wait.2.5>` | Text: `/p Hello`, Delay: 2.5s |
| Standalone `/wait N` | `/wait 3` | No text (wait only), adds 3.0s delay to previous step |

Also recognized: `/pause N` and `/warte N` (German equivalent).

---

## 21 Timers

Timers can run at intervals, at specific times, or in response to game events. By default they work at any location. Click **D** to duplicate a timer. Hold **Ctrl** and click **X** to delete it.

Use hours and minutes (HH:MM) for times and durations. An asterisk marks a saved value with sub-minute precision. It stays unchanged until you edit that field.

Choose **Club Assistant** next to **+ Create** to set up a daily opening and a shout schedule together. Enter the club name and local opening time. Enable **Duration** in the first step to preview opening and closing times. Leave the address blank to run anywhere, or use **Set from current** to bind both timers to your venue.

In **Betting**, adjust the club's betting limits or choose **Skip** to create only the timers. The defaults are 50,000 Gil minimum, 500,000 Gil maximum and a disabled VIP limit of 1,000,000 Gil. **Create** saves the preset without changing your current limits. It activates the next time you enter the saved plot and takes priority there over older presets. Without an address, activate it manually in Betting.

Pick a command or custom button that sends your shout. Without a duration or with a zero interval, the shout runs once at opening. Otherwise it repeats until closing, even across midnight. To catch the first shout, keep the main window, Messenger or the table open before opening time. The duration does not close the table.

Choose whether to open the table and start Party Finder recruitment. Both actions start two minutes before the club opens by default. Adjust **Minutes before opening** under **Actions** or set it to zero to start at opening time. Shouts keep their original schedule.

Review both timers, change their shared color if you like, then click **Create**. A timer with no selected action starts disabled. You can edit the two timers independently afterwards.

For a guided example, open Timers, click the question mark and choose This section only. The tour switches between schedules and shows how to combine time ranges, table conditions and actions. Its example stays separate from your saved timers and cannot run actions.

The status bar on every page shows the next countdown and a compact 24 hour timeline. The orange line marks the current time. Hover over a row to see its timer name and the time under the pointer. Scroll over the timeline to see more rows. Filtering the editor leaves the status bar unchanged.

To restrict a timer to one venue, expand its entry and find Location. Select Set from current or type the housing address, then tick the box to the left of the address. The box on the right, Activate on entry, also switches the timer on when you arrive. Its schedule, active hours and other rules still apply.

Several timers can share an address. Leaving pauses each bound timer and cancels its pending automatic actions.

Use Add action to build a list. A timer can run several command groups, send multiple messages or combine different action types. Each trigger checks the rules once and runs the list from top to bottom. Use Up and Down beside an action to move it. Hold Ctrl and click D beside a row to remove it. Try runs the whole list immediately, including real payouts and recruitment, regardless of the location, schedule or rules.

Duplicate inserts an independent copy below the timer. The copy keeps the address, schedule, rules and actions. Both Enable and Activate on entry are off so you can edit the copy before it runs.

TableOpen opens a closed table just like the Closed button on Main. It preserves an open session and skips the opening if a previous session is waiting to be restored or dismissed. PFOpen starts recruitment using the PF button settings and leaves an active listing alone. Both actions work while the plugin window is closed.

To open for a shift, create a SpecificTime timer and select closed and Active for the table rule. Choose TableOpen as the first action and add PFOpen as the second. The timer opens the table and then starts recruitment. If a timer includes either opening action, its entire action list runs even when the plugin window is closed.

---

## Appendix

### A - Processing Pipeline Summary

```
Command Step Text
      |
      v
[1] Context Tokens        <t>, <points>, <cards>, <winners>, etc.
      |
      v
[2] PlayerScore            +{PlayerScore} --> best score
      |
      v
[3] Message References     #{Batch Name} --> pull message
      |                         |
      |                    [1] Context Tokens (on pulled message)
      |                    [2] PlayerScore
      |                    [4] Variable Replacement
      |                         |
      |   <--- inline result ---+
      |
      v
[4] Variable Replacement   $${...} (consume) then ${...} (persist)
      |
      v
   Final Text --> sent to chat
```

### B - Cross-Reference Index

| Section | References |
|---|---|
| [2.2 Auto Run](#22-auto-toggles) | [17 Regex](#17-regex) (requires regex triggers) |
| [2.3 Custom Buttons](#23-dealer-section) | [14 Own Buttons](#14-own-buttons) (button bar above dealer row) |
| [2.4 Bank Tell](#24-player-table) | [13.5 BankTell](#135-built-in-command-groups) (executes BankTell command group) |
| [2.5 Game Phases](#25-game-phases) | [13.5 Built-in Command Groups](#135-built-in-command-groups) (triggers command groups) |
| [2.6 Nearby Players](#26-nearby-players) | [11.4 Nearby Players](#114-nearby-players), [14 Own Buttons](#14-own-buttons) (custom nearby command) |
| [3.1-3.4 Actions](#3-player-actions) | [13.5 Built-in Command Groups](#135-built-in-command-groups) (triggers the corresponding command group) |
| [3.3 Double Down](#33-double-down) | [11.1 Gameplay Rules](#111-gameplay-rules) (controlled by Allow DD after Split) |
| [3.4 Split](#34-split) | [11.1 Gameplay Rules](#111-gameplay-rules) (controlled by Identical Split Only, Max Hands) |
| [3.5 Charlie](#35-charlie) | [11.1 Gameplay Rules](#111-gameplay-rules), [13.5 Built-in Command Groups](#135-built-in-command-groups) |
| [3.6 Triple Down](#36-triple-down) | [11.1 Gameplay Rules](#111-gameplay-rules), [13.5 Built-in Command Groups](#135-built-in-command-groups) |
| [3.7 Imaginary Players](#37-imaginary-players-ghosts) | [4.3 Ghost Bank Routing](#43-ghost-bank-routing), [5.2 Payout Management](#52-payout-management) |
| [4.2 Bank Input](#42-bank-input-and-trade-detection) | [17.3 Trigger Actions](#173-trigger-actions) (auto-updates via Trade regex actions) |
| [4.3 Ghost Bank Routing](#43-ghost-bank-routing) | [17.3 Trigger Actions](#173-trigger-actions) (BankTell and BankTransfer) |
| [5.2 Payout Management](#52-payout-management) | [5.3 Payout Helper](#53-payout-helper) (trade flow and progress controls) |
| [12.4 Default Batches](#124-default-batch-list) | [13.2 Message References](#132-message-references) (consumed via `#{...}`) |
| [13.1 Command Line Groups](#131-command-groups-and-steps) | [13.6 Command Line Groups](#136-command-line-groups) (GroupId column) |
| [13.2 Message References](#132-message-references) | [12 Messages](#12-messages) (pulls from batch) |
| [13.3 Context Tokens](#133-context-tokens) | [18 Variables](#18-variables) (also supports `${...}`) |
| [13.4 Processing Pipeline](#134-processing-pipeline) | [12 Messages](#12-messages) + [18 Variables](#18-variables) (full processing order) |
| [13.6 Command Line Groups](#136-command-line-groups) | [13 Commands](#13-commands), [14 Own Buttons](#14-own-buttons) (shared GroupId system) |
| [14 Own Buttons](#14-own-buttons) | [13 Commands](#13-commands) (same syntax and pipeline) |
| [15 Draw Logic](#15-draw-logic) | [11.5 Visual Settings](#115-visual-settings) (world drawing scale/colors) |
| [16 Presets](#16-presets) | Settings, Standard Commands, Own Buttons, Messages, Regexes (selective restore) |
| [17.2 SetVariable](#172-setvariable-mode) | [18 Variables](#18-variables) (creates variables) |
| [17.3 TakeBatch](#173-trigger-actions) | [12 Messages](#12-messages) (executes batch) |
| [17.3 Trade actions](#173-trigger-actions) | [4 Betting and Bank](#4-betting-and-bank) (updates banks) |
| [17.3 Auto actions](#173-trigger-actions) | [3 Player Actions](#3-player-actions) (executes game actions) |
| [18 Variables](#18-variables) | [13.4 Processing Pipeline](#134-processing-pipeline) (consumed during pipeline) |
| [19 Debug](#19-debug) | [13.1 Commands](#131-command-groups-and-steps) (Unlock Wait Timer extends delay range) |
| [20 Macro Import](#20-macro-import) | [13 Commands](#13-commands) (imports into groups) |

### C - Technical Notes

- **Deck**: 12-deck shoe (624 cards). Cards are pulled by value and removed from the shoe. When a requested value is exhausted, the shoe reshuffles.
- **Persistence**: Game state is saved after every action (players, dealer, phase, deck). On next launch, a "Restore Previous Session" button appears if a saved session exists. The session file is cleared when the Group Detector is deactivated.
- **Activity Log**: Player joins, leaves, bank changes, bet changes, and round results are logged internally for debugging purposes.
- **Round Log**: Completed round summaries are persisted separately from the rewind timeline and can be copied from the Stats page.
- **Nearby Queue**: Queued nearby players are invited when party size drops. Out-of-range queued entries are automatically removed after 90 seconds unless No auto dequeue is enabled.
- **Blacklist**: The plugin checks a remote blacklist file and disables itself when the local user is blocked.
- **Chat Buffer**: The BJB Messenger filters party chat and dice rolls into a dedicated copyable window.
- **Dependencies**: Requires ECommons. Optional: Dropbox plugin for streamlined payouts.
- **Defaults Migration**: On plugin updates, a smart merge process compares the previous defaults snapshot with the new code defaults. New entries are added automatically. Existing entries are only updated if the user has not modified them from the previous defaults — user customizations are preserved.

## Commands

- `/bjb` - Opens the BlackJack Buttler main window.

## License

This project is licensed under the AGPL-3.0-or-later License.
