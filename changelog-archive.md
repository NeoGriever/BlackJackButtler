# BlackJack Buttler – Changes from 2.0.0.6 to 2.0.2.0

- Fixed NextRound and Ready Start failing to start single-player rounds automatically.
- Enabled Ready Skip for solo players and removed the multiplayer-only autostart setting.
- Stopped player sound effects from appearing in unrelated group chat messages.
- Fixed sound effects in conditional commands and nested command references.
- Replaced global result rules with separate templates for Winners, Pushed, Lost and Busted.
- Hid empty result categories by default and removed duplicate separators.
- Added optional fallback text for each empty result category.
- Added `${lost}` and `<lost>` while keeping `${loosers}` and `<loosers>` compatible.
- Added a live, non-wrapping preview of several short-result scenarios.
- Placed the 400-pixel preview beside fixed-width template fields and added a reset button.
- Included short-result templates in presets, previews and configuration imports.
- Added a PF button to the main header with a preview of the recruitment settings.
- Added My World and Cross-world recruitment under Settings > PF, next to Bet.
- Added optional four-digit passwords and Off/On switches for Password and Alliance.
- Enabled all roles and all four game languages for automatic recruitment.
- Added alliance recruitment for up to 24 players.
- Added per-character raid unlock detection. The Labyrinth of the Ancients is the default when available.
- Limited the raid selector to alliance mode and disabled alliance recruitment when no raid is unlocked.
- Fixed Party Finder keeping the wrong recruitment type after switching between parties and alliances.
- Added checks for recruitment settings, languages and role restrictions before submission.
- Added Ctrl-click END to close your own listing without affecting another player’s recruitment.
- Excluded Party Finder settings and passwords from shared presets.
- Added a Timers page for recurring schedules, specific times and game events.
- Added triggers for player arrivals, departures, actions, player counts, trades and withdrawals.
- Added event delays, interval alignment, execution windows and multiple active time ranges.
- Added timer conditions for table state, player count and statistics status.
- Added `<s_t>` for the affected player and `<s_a>` for the accumulated event amount.
- Allowed each timer to run multiple actions in a configurable order.
- Added actions for commands, custom buttons, system events, chat messages and payouts to all active players.
- Added TableOpen and PFOpen actions that work even with the plugin window closed.
- Kept existing table sessions and active recruitment intact during scheduled openings.
- Prevented scheduled openings from overwriting a session awaiting recovery.
- Checked timer conditions once per action list so opening a table no longer interrupts the next action.
- Made queued actions wait for pending commands, follow-ups, recruitment and payouts.
- Added optional housing restrictions and automatic timer activation on entry.
- Paused location-bound timers outside their venue and canceled pending actions on departure.
- Prevented area loading from triggering a second arrival at the same address.
- Switched timer fields to HH:MM. An asterisk marks saved seconds, which are preserved until edited.
- Aligned timer labels and fields, indented time ranges and actions, and removed duplicate numbers.
- Added timer filtering, reordering, individual colors and collapsible headers with venue addresses.
- Added Try to run all actions immediately, including real payouts, bypassing location, schedule and rules.
- Added D to duplicate timers and betting presets, and Ctrl-click X to delete them.
- Kept duplicates inactive with automatic activation off until configured.
- Added a centered Club Assistant beside + Create without dimming or blocking the screen.
- Added five setup steps for club details, betting, shouts, opening actions and review.
- Added club names, local opening times, optional addresses and a closing-time preview for timed events.
- Added a skippable betting step using the same limit editor as Settings > Bet.
- Set club defaults to 50,000–500,000 gil with the 1,000,000 gil VIP tier disabled.
- Made club presets activate on the next visit to the assigned venue, or manually without an address.
- Added one-time or repeating shouts using a command or custom button, including overnight schedules.
- Added separate options to open the table and start Party Finder before the first shout.
- Set the default lead time to two minutes, adjustable without changing the shout schedule.
- Created separate opening and shout timers with a shared random color that can be changed during review.
- Disabled timers with no selected actions. The end of a shout schedule leaves the table open.
- Rebuilt Settings > Bet around independently editable, color-coded presets with collapsible headers.
- Added a permanent Default preset at the bottom of the list using the existing betting limits.
- Allowed one active preset to override Default and restored Default when that preset is unchecked or deleted.
- Replaced Save as Preset with Add new Preset to copy the current limits to the top of the list.
- Added arrow buttons for preset priority and inline editing for names, colors, limits and VIP tiers.
- Fixed preset names losing focus while typing and applied edits to active limits immediately.
- Added Set from current and separate address and activation switches for betting presets and timers.
- Enabled betting preset activation on entering a matching address even with the plugin window closed.
- Flagged conflicting automatic assignments and gave the first matching betting preset priority.
- Separated timers and betting presets from settings and message presets, removing timer assignments entirely.
- Kept Bet checkboxes only when existing user presets contain different limits or active tiers.
- Made legacy bet assignments select a matching betting preset or create one when needed.
- Moved the 400-pixel preset preview to the left and the preset list to the right.
- Compacted preset assignment checkboxes while retaining rounded corners and group spacing.
- Started a new player statistics session on table opening without the old confirmation prompt.
- Added optional bank statistics autostart, off by default and synchronized between System and Stats.
- Added a compact Stats layout with a start/stop switch and collapsed Settings and Extra Stats sections.
- Kept the previous controls and manual corrections available through Old Layout.
- Added detached tracking for deposits and payouts involving active players, independent of inventory gil.
- Allowed negative detached balances and locked the tracking mode during a session.
- Improved trade matching for similar player names, world suffixes and delayed trade confirmations.
- Added choices to start detached tracking at zero, resume the last session or cancel.
- Saved the last stopped detached session across plugin reloads.
- Preserved balances, tips and activity on resume while excluding breaks from wages.
- Made scheduled openings start bank tracking without a prompt when autostart is enabled.
- Preserved running statistics during table openings and archived reports when clearing a stopped session.
- Added compact wage controls for fixed pay or intervals of 1, 15, 30, 60 or 120 minutes.
- Added rounding examples for Up, Down and Even and disabled rounding for fixed wages.
- Grouped the profit cut, player bank deductions and house bank controls in Stats settings.
- Allowed the house bank to be excluded without losing its saved amount.
- Added positive and negative tip adjustments through + Custom. The Money Ring adds by default and subtracts with Shift.
- Added a dealer summary with runtime, hands, unique players, deposits, payouts, tips, cut, wages and profit.
- Reversed the result in Extra Stats. Positive profit goes to the dealer and negative profit to the manager.
- Added formatted code-block copying for Extra Stats and retained the original manager report.
- Moved session trade statistics into a collapsible section.
- Added persistent lifetime statistics for each player, including highest win and total profit or loss.
- Tracked hands, hits, stands, splits, double downs, wins, pushes, losses, busts, Charlies, natural blackjacks and dirty blackjacks.
- Added structured player statistics to new round logs.
- Added historical round-log analysis with import progress and duplicate prevention.
- Docked a permanent status bar at the bottom of every main-window page.
- Moved the game phase into the status bar alongside unique players, hands, table time and profit or loss.
- Matched the signed profit or loss to the manager report and used fixed-width digits with dimmed leading zeros.
- Colored profits and zero balances green and losses orange.
- Counted time from table opening and displayed --:--:-- while the table is closed or statistics are inactive.
- Added a color-coded 24-hour timeline showing active periods, scheduled runs and the current time.
- Added a countdown to the next timer, scrollable rows and hover details independent of the editor filter.
- Added housing detection through Lifestream with native game data as a fallback.
- Displayed the world, district, ward and plot or apartment, reserving 25 pixels for the resize grip.
- Made addresses clickable to copy. Hover confirmation appears only for 15 seconds after copying.
- Tracked table and statistics activity separately and counted unique players by character and world.
- Extended crash recovery to restore table time, player and hand counts, trade totals and detached balances.
- Fixed recovery of open tables with no active players or round in progress.
- Kept the previous session backup until its replacement was written successfully.
- Grouped navigation into Main, Settings, Presets, Timers, Messages, Commands, Regex, Stats, Draw Logic, Debug and Thanks to.
- Added spacing between tab groups and separators in the sidebar and burger menu.
- Reorganized Settings into Main, Bet, PF, Rules, Auto, Nearby, Time, Theme, System, Visual and DEBUG where available.
- Split System into Money Ring and Other Settings, both collapsed by default.
- Disabled Nearby Players by default and added a removal notice beside the feature toggle in System > Other Settings.
- Hid Nearby controls and preset assignments and stopped alerts and automatic actions while the feature is off.
- Added English and German guided tours through the title-bar question mark.
- Added a first-use walkthrough on Main and a choice between a full tour and the current section.
- Added movable tutorial prompts with Previous, Next and Skip controls.
- Temporarily revealed hidden pages and collapsed sections during tours while preserving saved visibility settings.
- Added isolated examples for timers, presets, messages, custom buttons, regex, statistics and debugging.
- Bundled Modernized and Modernized Pro themes without overwriting existing theme files.
- Moved general and custom button styling from Visual to Theme.
- Added separate styles for default, active, highlighted and custom buttons, including colors, fonts, size and padding on each side.
- Applied button styles to the main window and detached button bar while preserving individual command overrides.
- Made existing themes inherit missing button settings from Base and preserved legacy highlight colors.
- Added nested, indented sections to Theme, Rules and Visual, all collapsed by default.
- Made locked Base settings browsable and refreshed the JSON editor after visual edits.
- Replaced Player Cross with Player Hands and restored in-world card rendering using the Visual settings.
- Centered single cards and arranged larger hands in camera-facing fans with distance-aware outlines.
- Added adjustable vertical spacing for split hands, defaulting to 0.30 yalms at normal scale.
- Converted saved offsets and hand spacing to yalms while preserving card positions.
- Added `<cameraPosition>` and `<HandSpacing>` to Draw Logic and updated the English and German references.
- Replaced numeric suit color fields with color pickers and enlarged suit previews on black and white.
- Upgraded unmodified default scripts in saved configurations and presets while preserving custom scripts.
- Made Ctrl-click Create Default load Player Hands without overwriting edited script files.
- Fixed script auto-reload after restarting the plugin and added a warning when falling back to the last working script.

---

# BlackJack Buttler – Version 2.0.0.5

- Feature: Option to automatically disable ready-detection at party/alliance change. After manual start, ready-detection will continue like normal.

---

# BlackJack Buttler – Version 2.0.0.4

- Feature: `/if` can use `${isSinglePlayer}` and `${runUnlessSinglePlayer}` to handle single-player rounds.
- Preset: QuickPlay is added when missing.

---

# BlackJack Buttler – Version 2.0.0.3

- Fix: Round-end activity and round logs now include completed results and payout traces.

---

# BlackJack Buttler – Version 2.0.0.2

- Fix: Multi-trade payouts above 1,000,000 Gil now complete correctly with Dropbox or integrated ModularTrade.
- Fix: Cooperative trade confirmation (Gentle Accept) avoids conflicting confirmations and waits for verified trade completion.

---

# BlackJack Buttler – Version 2.0.0.1

- Refactoring: Entire code rework and refactoring. Structured code files with categorized classes and functions for better maintenance.
- Change: Removed legacy V1 and V2 Config/UI-Layout.
- Feature: Added a little dot next to bet- and bank-values. Drag&Drop allows to change the bet through a configurable pie-menu.
- Feature: Added pie-menu settings under Settings > System
- Fix: A logic error behind the 'Dealer stands at [ - | 17 | + ] [Soft]' setting caused the dealer to draw a card, even the 'Soft'-Button was active. This is now fixed.
- Fix: The layout of the SFX-Selections in Automation under Player chat sound effects got corrected.
- Fix: The rendering for 9 digits forced separator view ('***,***,***') got corrected.
- Fix: Stats -> The input field for the date/time input allows now europe date formats like 15.07.2026

---

# BlackJack Buttler – Version 1.9.1.2

## Trade automation

- Payouts now check through Dalamud whether Dropbox is installed and currently active. Active Dropbox is preferred automatically.
- Added the integrated BJB trade implementation as the automatic alternative when Dropbox is unavailable or inactive. Dropbox is no longer required for payouts.
- Corrected trade completion handling: the next partial trade begins only after the prior trade's success message was received in the system chat; cancellation and unknown outcomes stop the payout.
- Removed the obsolete local trade-automation fallback.
