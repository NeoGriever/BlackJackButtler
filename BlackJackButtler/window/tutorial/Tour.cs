using Page = BlackJackButtler.Windows.BlackJackButtlerWindow.Page;

namespace BlackJackButtler.Windows;

// Declare steps in screen order. Keep each row and its related controls together.
// Call _tutorial.Mark(Tour.Name) immediately after drawing the corresponding item.
// Omitted items are skipped automatically.
// Keep the labels of actual controls in English so they match the plugin in either language.
internal static class Tour
{
    internal static readonly TutorialSection Main = new("Main", Page.Main);
    internal static readonly TutorialStep Table = Main.Add(
        "Welcome to your table. Closed means group detection is off. Click it when you want to open the table and load your party. You can follow this tour without opening it.",
        "Willkommen am Tisch. Closed bedeutet, dass die Gruppenerkennung aus ist. Ein Klick öffnet den Tisch und lädt deine Gruppe. Für die Tour kannst du den Tisch geschlossen lassen.");
    internal static readonly TutorialStep Clear = Main.Add(
        "Clear lets you remove leftover player and test data while the table is closed. Review the confirmation before clearing anything.",
        "Mit Clear kannst du bei geschlossenem Tisch verbliebene Spieler und Testdaten entfernen. Prüfe vor dem Löschen die Rückfrage.");
    internal static readonly TutorialStep AutoHands = Main.Add(
        "APH deals the starting cards for each player automatically once a round has started. Leave it off to deal by hand.",
        "Mit APH erhält jeder Spieler nach Rundenbeginn automatisch seine ersten Karten. Lass APH aus, wenn du selbst austeilen möchtest.");
    internal static readonly TutorialStep AutoDealer = Main.Add(
        "ADD lets the dealer draw and stand automatically. Set the point limit and the rule for soft hands in Settings under Rules.",
        "Mit ADD zieht und hält der Dealer automatisch. Die Punktegrenze und die Regel für weiche Hände findest du in Settings unter Rules.");
    internal static readonly TutorialStep AutoContinue = Main.Add(
        "AC starts the next round after a quiet period if enough players can play and cover their bets. Set the delay and minimum player count in Settings under Auto.",
        "AC startet nach einer Ruhezeit die nächste Runde, wenn genug Spieler teilnehmen und ihre Einsätze decken können. Wartezeit und Mindestanzahl findest du in Settings unter Auto.");
    internal static readonly TutorialStep AutoRun = Main.Add(
        "AR reacts to player messages. For example, a matching chat message can trigger Hit or Stand for the current player.",
        "AR reagiert auf Spielernachrichten. Eine passende Chatnachricht kann zum Beispiel Hit oder Stand für den aktiven Spieler auslösen.");
    internal static readonly TutorialStep BankTell = Main.Add(
        "BNK sends each active player their balance in a private message between rounds. Players on hold are skipped.",
        "BNK schickt aktiven Spielern zwischen den Runden ihr Guthaben per Privatnachricht. Pausierende Spieler werden übersprungen.");
    internal static readonly TutorialStep Stop = Main.Add(
        "STOP cancels the command chain that is running. It cannot undo messages already sent. The button is disabled when no chain is running.",
        "STOP bricht die laufende Befehlskette ab. Bereits gesendete Nachrichten bleiben bestehen. Ohne laufende Kette ist die Taste deaktiviert.");
    internal static readonly TutorialStep Popout = Main.Add(
        "Tbl moves both the dealer and player rows to a separate window. Click it again to bring them back here.",
        "Tbl verschiebt Dealer und Spieler in ein eigenes Fenster. Ein weiterer Klick holt beide Tabellen zurück.");
    internal static readonly TutorialStep Rotation = Main.Add(
        "This number is your saved facing direction in degrees. Click it to adjust the direction and confirm with OK.",
        "Die Zahl zeigt deine gespeicherte Blickrichtung in Grad. Klicke darauf, passe die Richtung an und bestätige mit OK.");
    internal static readonly TutorialStep NearbyWindow = Main.Add(
        "Nby moves the nearby player list to its own window. Click it again to put the list back below the table.",
        "Nby öffnet die Liste der Spieler in der Nähe in einem eigenen Fenster. Ein weiterer Klick bringt die Liste zurück unter den Tisch.");
    internal static readonly TutorialStep NearbyConfig = Main.Add(
        "CFG opens the detection settings. Adjust the search area to include the players around your table.",
        "CFG öffnet die Einstellungen für die Erkennung. Passe den Suchbereich so an, dass er die Spieler an deinem Tisch erfasst.");
    internal static readonly TutorialStep Sticky = Main.Add(
        "STI keeps nearby players in the same order as they move. Turn it off to let the list sort again.",
        "STI hält die Reihenfolge der Spieler in der Nähe fest, auch wenn sie sich bewegen. Schalte STI aus, um wieder zu sortieren.");
    internal static readonly TutorialStep Recruit = Main.Add(
        "PF starts recruiting in Party Finder. Check Settings under PF first. While recruiting, hold Ctrl to reveal END.",
        "PF startet die Suche im Party Finder. Prüfe vorher die Angaben in Settings unter PF. Halte während der Suche Strg gedrückt, um END einzublenden.");
    internal static readonly TutorialStep Buttons = Main.Add(
        "The button bar runs your command groups. Use the arrow to move the button bar into a separate window or bring it back.",
        "Die Tastenleiste führt deine Befehlsgruppen aus. Mit dem Pfeil kannst du die Leiste auslagern oder zurückholen.");
    internal static readonly TutorialStep Dealer = Main.Add(
        "The dealer row shows the cards and their point total. The controls on the right change as the round progresses.",
        "In der Dealerzeile siehst du die Karten und ihre Gesamtpunktzahl. Die Tasten rechts ändern sich mit dem Rundenverlauf.");
    internal static readonly TutorialStep Deal = Main.Add(
        "Start New Round begins the deal. Hover over the disabled button to see what is missing. On the dealer turn, Hit draws a card and Stand ends the turn.",
        "Start New Round beginnt das Austeilen. Ist die Taste gesperrt, fahre mit der Maus darüber, um den Grund zu sehen. Beim Dealer zieht Hit eine Karte und Stand beendet den Zug.");
    internal static readonly TutorialStep Join = Main.Add(
        "Each party member gets a row. Use J to add a player to the game or take them out. V changes their VIP level if you have set up tiers.",
        "Jedes Gruppenmitglied bekommt eine Zeile. Mit J nimmt ein Spieler teil oder scheidet aus. Über V wechselst du seine VIP Stufe, falls du Stufen eingerichtet hast.");
    internal static readonly TutorialStep Ready = Main.Add(
        "R counts the player as ready for the next round. Use P to pause a player or bring them back.",
        "R zählt den Spieler für die nächste Runde als bereit. Über P kannst du einen Spieler pausieren lassen oder zurückholen.");
    internal static readonly TutorialStep Bank = Main.Add(
        "Bank is the balance available to each player. The checkbox in the column header unlocks manual changes to balances.",
        "Bank zeigt das verfügbare Guthaben jedes Spielers. Das Kästchen im Spaltenkopf gibt die manuelle Bearbeitung der Guthaben frei.");
    internal static readonly TutorialStep Bet = Main.Add(
        "Bet is the stake for a hand. Check that the player can cover it and that it fits the limits in Settings under Bet.",
        "Bet ist der Einsatz für eine Hand. Prüfe, ob das Guthaben ausreicht und der Betrag zu den Grenzen in Settings unter Bet passt.");
    internal static readonly TutorialStep Cards = Main.Add(
        "Cards shows the hands in play. Read Points alongside it to see the value of each hand, including separate hands after a split.",
        "Cards zeigt die gespielten Hände. In Points steht der Wert jeder Hand, auch für getrennte Hände nach einem Split.");
    internal static readonly TutorialStep Rolling = Main.Add(
        "S lets you choose which players roll their own cards. Leave it unchecked for players whose rolls the dealer handles.",
        "Unter S wählst du aus, wer seine Karten selbst würfelt. Lass das Feld frei, wenn der Dealer für den Spieler würfelt.");
    internal static readonly TutorialStep Actions = Main.Add(
        "Look for the highlighted player row to see whose turn it is. Controls shows the actions available for that hand, such as Hit, Stand or Split.",
        "Die hervorgehobene Zeile zeigt, wer am Zug ist. Unter Controls stehen die für diese Hand verfügbaren Aktionen wie Hit, Stand oder Split.");
    internal static readonly TutorialStep Nearby = Main.Add(
        "Click Nearby Players to show or hide the list. Click a name in the list to prepare a private message.",
        "Klicke auf Nearby Players, um die Liste ein- oder auszublenden. Ein Klick auf einen Namen bereitet eine Privatnachricht vor.");
    internal static readonly TutorialStep Status = Main.Add(
        "This bar shows the session result, player and hand counts, table time and current phase. You can switch sections during a tour and return to the same step.",
        "Hier siehst du Ergebnis, Spielerzahl, gespielte Hände, Tischzeit und aktuelle Phase. Du kannst während einer Tour den Bereich wechseln und später beim selben Schritt weitermachen.");

    private static readonly TutorialSection General = new("Settings   Main", Page.Settings);
    internal static readonly TutorialStep Level = General.Add(
        "Beginner keeps the menu short. Advanced adds presets, timers, messages and commands. Profi also shows developer tools. Custom lets you choose the visible pages.",
        "Beginner hält das Menü kurz. Advanced ergänzt Vorlagen, Timer, Nachrichten und Befehle. Profi zeigt auch Entwicklerwerkzeuge. Mit Custom wählst du die sichtbaren Seiten selbst.");
    internal static readonly TutorialStep Menu = General.Add(
        "Choose Side for a sidebar, Burger for a compact menu or Tabs for a row of tabs across the top.",
        "Side zeigt eine Seitenleiste, Burger ein kompaktes Menü und Tabs eine Reihe von Reitern am oberen Rand.");
    internal static readonly TutorialStep Gil = General.Add(
        "Choose how gil amounts appear. The examples show plain digits, grouped digits and fixed spacing. The values stay the same.",
        "Wähle die Anzeige für Gil. Die Beispiele zeigen einfache Ziffern, gruppierte Ziffern und feste Abstände. Die Beträge bleiben gleich.");

    private static readonly TutorialSection Betting = new("Settings   Bet", Page.Settings);
    internal static readonly TutorialStep Limits = Betting.Add(
        "The minimum sets the lowest stake. Use active normal entries for the upper limit and VIP entries for individual tiers.",
        "Das Minimum ist der kleinste Einsatz. Aktive normale Einträge legen die Obergrenze fest, VIP Einträge die Grenzen einzelner Stufen.");
    internal static readonly TutorialStep AddLimit = Betting.Add(
        "Add Entry creates another limit. Select the kind, give it a name and enter the amount in gil.",
        "Add Entry legt eine weitere Grenze an. Wähle die Art, vergib einen Namen und trage den Betrag in Gil ein.");
    internal static readonly TutorialStep BetPreset = Betting.Add(
        "Add new Preset copies the current limits. Check a preset to override Default. D duplicates it. Hold Ctrl and click X to delete it.",
        "Add new Preset kopiert die aktuellen Grenzen. Ein Häkchen aktiviert das Preset anstelle von Default. D dupliziert es. Halte Strg gedrückt und klicke zum Löschen auf X.");

    private static readonly TutorialSection Finder = new("Settings   PF", Page.Settings);
    internal static readonly TutorialStep Recruitment = Finder.Add(
        "Choose My World to recruit locally or Cross-world to reach other worlds. PF on Main uses these settings.",
        "Mit My World suchst du auf deiner Welt, mit Cross-world auch auf anderen Welten. PF auf Main verwendet diese Einstellungen.");
    internal static readonly TutorialStep Password = Finder.Add(
        "Enable Password to restrict entry and enter four digits. Share the code with the players you want to invite.",
        "Aktiviere Password und trage vier Ziffern ein, um den Beitritt zu beschränken. Gib den Code an die gewünschten Spieler weiter.");
    internal static readonly TutorialStep Alliance = Finder.Add(
        "Enable Alliance and choose an unlocked raid for an alliance listing. Leave it off for a regular party.",
        "Aktiviere Alliance und wähle einen freigeschalteten Raid für die Allianzsuche. Für eine normale Gruppe bleibt die Option aus.");

    private static readonly TutorialSection Rules = new("Settings   Rules", Page.Settings);
    internal static readonly TutorialStep DealOrder = Rules.Add(
        "Individual deals and plays one player at a time. Party gives everyone a starting hand before the first player acts.",
        "Individual teilt einem Spieler Karten aus und lässt ihn sofort spielen. Bei Party erhalten erst alle ihre Starthand.");

    internal static readonly TutorialStep SelfRoll = Rules.Add(
        "Player Self Rolling adds the S column to the player table. Choose there who rolls their own cards.",
        "Player Self Rolling ergänzt die Spalte S am Tisch. Dort wählst du aus, wer seine Karten selbst würfelt.");
    internal static readonly TutorialStep SuitsHidden = Rules.Add(
        "Hide Card Suits keeps the card values visible while hiding the suits. This changes how the cards look.",
        "Hide Card Suits blendet die Farben der Karten aus. Die Werte der Karten bleiben sichtbar.");

    internal static readonly TutorialStep Stand = Rules.Add(
        "Set the score at which the dealer stands. Soft allows the dealer to stand at that score when an ace counts as eleven.",
        "Lege fest, ab welcher Punktzahl der Dealer hält. Mit Soft darf er bei dieser Punktzahl auch halten, wenn ein Ass als elf zählt.");

    internal static readonly TutorialStep WinRate = Rules.Add(
        "The regular win multiplier sets the base payout. Check the separate values below for special hands before opening the table.",
        "Der Faktor für einen normalen Gewinn legt die Grundauszahlung fest. Prüfe vor dem Öffnen auch die Werte für besondere Hände.");
    internal static readonly TutorialStep Priority = Rules.Add(
        "BlackJack Priority decides ties. Push returns the stake. Player and Dealer favor the named side. Regular gives a natural blackjack priority over a dirty one.",
        "BlackJack Priority regelt Gleichstände. Push gibt den Einsatz zurück. Player und Dealer bevorzugen die jeweilige Seite. Regular gibt einem natürlichen Blackjack Vorrang vor einem Dirty Blackjack.");
    internal static readonly TutorialStep Natural = Rules.Add(
        "Set the payout for a natural blackjack here. The Dirty section has a separate switch and multiplier.",
        "Hier stellst du die Auszahlung für einen natürlichen Blackjack ein. Für Dirty gibt es einen eigenen Schalter und Faktor.");
    internal static readonly TutorialStep Charlie = Rules.Add(
        "Charlie rewards reaching the chosen card count without going bust. Instant win decides whether the hand wins immediately.",
        "Charlie belohnt die gewählte Kartenanzahl, sofern der Spieler nicht über 21 kommt. Instant win entscheidet, ob die Hand sofort gewinnt.");
    internal static readonly TutorialStep Split = Rules.Add(
        "Split lets a player divide a pair into two hands. Check whether identical ranks are required and set the maximum number of hands.",
        "Split erlaubt das Teilen eines Paars in zwei Hände. Lege fest, ob die Ränge gleich sein müssen und wie viele Hände erlaubt sind.");
    internal static readonly TutorialStep Double = Rules.Add(
        "Double Down doubles the stake. Choose whether it is allowed after a split and whether a push refunds the full doubled amount.",
        "Double Down verdoppelt den Einsatz. Lege fest, ob das nach einem Split erlaubt ist und ob bei Gleichstand der volle Betrag zurückgeht.");
    internal static readonly TutorialStep Triple = Rules.Add(
        "Triple Down triples the stake. The optional point limit restricts this action to hands at or below your chosen score.",
        "Triple Down verdreifacht den Einsatz. Mit der optionalen Punktegrenze ist das nur bis einschließlich der gewählten Punktzahl möglich.");
    internal static readonly TutorialStep ShortResults = Rules.Add(
        "Short Result Messages switches to the compact result format. Use the editor below to choose how outcomes appear in chat.",
        "Short Result Messages schaltet auf kurze Ergebnisse um. Im Editor darunter legst du fest, wie die Ergebnisse im Chat aussehen.");

    private static readonly TutorialSection Automation = new("Settings   Auto", Page.Settings);
    internal static readonly TutorialStep Reactions = Automation.Add(
        "Message Reaction lets matching chat messages trigger game actions. The switches below control automatic dealing and dealer draws.",
        "Message Reaction löst bei passenden Chatnachrichten Spielaktionen aus. Darunter steuerst du das automatische Austeilen und Ziehen des Dealers.");
    internal static readonly TutorialStep AddReactions = Automation.Add(
        "Create standard Automation Regex Entries adds missing chat rules. Check the patterns under Regex before relying on automatic reactions.",
        "Create standard Automation Regex Entries ergänzt fehlende Chatregeln. Prüfe die Muster unter Regex, bevor du dich auf die Automatik verlässt.");
    internal static readonly TutorialStep ReadyChange = Automation.Add(
        "With this on, a change in party size pauses ready detection. Start one round manually to enable ready votes again.",
        "Ändert sich die Gruppengröße, pausiert diese Option die Erkennung von Bereitschaftsmeldungen. Starte eine Runde von Hand, um sie wieder freizugeben.");
    internal static readonly TutorialStep DealerDraw = Automation.Add(
        "Dealer Draw plays the dealer turn using the stand limit and soft hand rule under Rules. ADD on Main controls the same option.",
        "Dealer Draw spielt den Dealerzug nach der Punktegrenze und der Soft Regel unter Rules. ADD auf Main steuert dieselbe Option.");
    internal static readonly TutorialStep PlayerDraw = Automation.Add(
        "Player Draw deals starting hands automatically. It does not choose Hit or Stand for players.",
        "Player Draw teilt die Starthände automatisch aus. Die Spieler entscheiden weiterhin über Hit und Stand.");
    internal static readonly TutorialStep Trading = Automation.Add(
        "Auto Activate Trading Players lets a player join the game through a trade. Leave it off if you prefer to activate each seat manually.",
        "Auto Activate Trading Players lässt Spieler über einen Handel einsteigen. Lass es aus, wenn du jeden Platz selbst aktivieren möchtest.");

    internal static readonly TutorialStep Delay = Automation.Add(
        "Continue after sets the wait before a new round starts automatically. Set the minimum number of players just below it.",
        "Continue after bestimmt die Wartezeit bis zum automatischen Rundenstart. Direkt darunter legst du die Mindestzahl der Spieler fest.");

    internal static readonly TutorialStep MinimumPlayers = Automation.Add(
        "Choose the minimum number of active players for AC. Players on hold do not count. A player with too little credit can still block the start.",
        "Wähle die Mindestzahl aktiver Spieler für AC. Pausierende Spieler zählen nicht mit. Fehlendes Guthaben kann den Start trotzdem verhindern.");
    internal static readonly TutorialStep BetCommands = Automation.Add(
        "Choose a command to run after a bet changes. The next selector handles insufficient credit. None leaves the corresponding action empty.",
        "Wähle einen Befehl für geänderte Einsätze. Die nächste Auswahl gilt bei fehlendem Guthaben. None lässt die jeweilige Aktion leer.");
    internal static readonly TutorialStep Speed = Automation.Add(
        "Command Speed multiplies wait times. A value of two doubles the delay. Steps marked as fixed keep their original delay.",
        "Command Speed multipliziert die Wartezeiten. Der Wert zwei verdoppelt sie. Schritte mit fester Wartezeit behalten ihre Dauer.");
    internal static readonly TutorialStep Recall = Automation.Add(
        "Recall Unlock sets how long you wait before you can repeat the last state command for its original target.",
        "Recall Unlock bestimmt, wann du den letzten Statusbefehl für sein ursprüngliches Ziel erneut ausführen kannst.");
    internal static readonly TutorialStep Sounds = Automation.Add(
        "Enable player sound effects to include a selected sound in player status messages. Preview individual sounds with Play and allow only the ones you want.",
        "Aktiviere Töne für Statusnachrichten der Spieler. Mit Play hörst du einzelne Töne vor und gibst nur die gewünschten frei.");

    private static readonly TutorialSection NearbySettings = new("Settings   Nearby", Page.Settings);
    internal static readonly TutorialStep ShowNearby = NearbySettings.Add(
        "Enable the nearby player list and its controls on Main. Use CFG there to adjust the search area.",
        "Blende die Spielerliste für die Umgebung und ihre Tasten auf Main ein. Mit CFG passt du dort den Suchbereich an.");
    internal static readonly TutorialStep InitialList = NearbySettings.Add(
        "Open and Closed set the initial list state. Last restores the way you left the list.",
        "Open und Closed bestimmen, ob die Liste anfangs offen oder geschlossen ist. Last übernimmt den letzten Zustand.");

    internal static readonly TutorialStep Columns = NearbySettings.Add(
        "Set how many columns the nearby list uses. Fewer columns leave more space for long player names.",
        "Lege die Spaltenzahl der Umgebungsliste fest. Weniger Spalten lassen mehr Platz für lange Spielernamen.");
    internal static readonly TutorialStep Alert = NearbySettings.Add(
        "Enable the sound trigger to hear when a player enters the area configured through CFG on Main.",
        "Aktiviere den Ton, um zu hören, wenn jemand den über CFG auf Main festgelegten Bereich betritt.");
    internal static readonly TutorialStep Volume = NearbySettings.Add(
        "Set the overall alert volume here. Each file below also has its own volume control.",
        "Hier regelst du die Gesamtlautstärke des Hinweises. Jede Datei darunter hat einen eigenen Lautstärkeregler.");
    internal static readonly TutorialStep Cooldown = NearbySettings.Add(
        "Cooldown limits how frequently the alert can play. Double click the slider to type an exact time in seconds.",
        "Cooldown begrenzt, wie oft der Ton erklingt. Mit einem Doppelklick auf den Regler kannst du die Sekunden genau eingeben.");
    internal static readonly TutorialStep SoundMode = NearbySettings.Add(
        "Iterative cycles through enabled files. Random chooses one at random. First only always plays the first enabled file.",
        "Iterative spielt die aktiven Dateien reihum ab. Random wählt zufällig. First only spielt immer die erste aktive Datei.");
    internal static readonly TutorialStep SoundFile = NearbySettings.Add(
        "Select file adds a WAV, MP3 or OGG file. Tick the files you want to use and choose Test to check playback.",
        "Select file fügt eine WAV, MP3 oder OGG Datei hinzu. Aktiviere die gewünschten Dateien und prüfe sie mit Test.");

    private static readonly TutorialSection Time = new("Settings   Time", Page.Settings);
    internal static readonly TutorialStep Zone = Time.Add(
        "Filter by city, time zone or UTC offset, then select a matching entry in the list.",
        "Filtere nach Stadt, Zeitzone oder UTC Abweichung und wähle einen passenden Eintrag in der Liste.");
    internal static readonly TutorialStep Summer = Time.Add(
        "Turn this on to add one hour to the base offset for daylight saving time.",
        "Schalte diese Option ein, um für die Sommerzeit eine Stunde zur gewählten Basiszeit zu addieren.");

    private static readonly TutorialSection Theme = new("Settings   Theme", Page.Settings);
    internal static readonly TutorialStep NewTheme = Theme.Add(
        "Enter a name and choose Create from Base to start a theme. Each layer can apply to selected parts of the plugin.",
        "Gib einen Namen ein und wähle Create from Base für ein neues Design. Jede Ebene kann für ausgewählte Bereiche des Plugins gelten.");
    internal static readonly TutorialStep Reload = Theme.Add(
        "Reload files reads the themes from disk again after you edit a theme file outside the plugin.",
        "Reload files liest die Designs erneut ein, wenn du eine Datei außerhalb des Plugins bearbeitet hast.");

    private static readonly TutorialSection SystemSettings = new("Settings   System", Page.Settings);
    internal static readonly TutorialStep Ring = SystemSettings.Add(
        "Expand Money Ring to set up shortcuts for changing gil amounts.",
        "Öffne Money Ring, um Schnellzugriffe für die Eingabe von Gil einzurichten.");
    internal static readonly TutorialStep RingEnable = SystemSettings.Add(
        "Turn Money Ring on to show a shortcut menu next to supported amount fields. Each enabled entry offers a preset gil amount.",
        "Aktiviere Money Ring für ein Schnellmenü neben unterstützten Betragsfeldern. Jeder aktive Eintrag bietet einen vorgegebenen Betrag in Gil.");
    internal static readonly TutorialStep RingAmount = SystemSettings.Add(
        "Label is the text you see in the ring. Amount is the actual gil value. Keep them in sync and use Order to move entries.",
        "Label ist der Text im Ring. Amount ist der tatsächliche Betrag in Gil. Halte beide passend und verschiebe Einträge mit Order.");
    internal static readonly TutorialStep RingAdd = SystemSettings.Add(
        "Add entry creates another shortcut. Reset default replaces the entire list with the original entries.",
        "Add entry ergänzt einen Schnellzugriff. Reset default ersetzt die gesamte Liste durch die ursprünglichen Einträge.");

    internal static readonly TutorialStep Other = SystemSettings.Add(
        "Other Settings contains the update notice, statistics options and buttons to export or import your configuration.",
        "Unter Other Settings findest du den Updatehinweis, Optionen für Statistiken und den Export und Import deiner Konfiguration.");

    internal static readonly TutorialStep AutoStats = SystemSettings.Add(
        "Start statistics at table open uses the selected tracking mode. With Detached tracking, opening manually gives you a choice. A timer starts a new bank at zero without asking.",
        "Start statistics at table open nutzt den gewählten Modus. Bei Detached tracking hast du beim manuellen Öffnen die Wahl. Ein Timer startet die Bank ohne Rückfrage bei null.");
    internal static readonly TutorialStep ChangeLog = SystemSettings.Add(
        "Disable Update Popup hides automatic update notices. Open Changelog lets you read the changes at any time.",
        "Disable Update Popup unterdrückt automatische Updatehinweise. Mit Open Changelog kannst du die Änderungen jederzeit nachlesen.");
    internal static readonly TutorialStep HideThanks = SystemSettings.Add(
        "Hide Thanks page removes the credits from the navigation. Switch it off to show them again.",
        "Hide Thanks page blendet die Danksagungen im Menü aus. Schalte die Option aus, um sie wieder zu sehen.");
    internal static readonly TutorialStep ZeroBet = SystemSettings.Add(
        "Allow 0 bet lets you play without a stake for this session. It resets when the plugin reloads.",
        "Allow 0 bet erlaubt in dieser Sitzung das Spielen ohne Einsatz. Beim erneuten Laden des Plugins wird die Option zurückgesetzt.");
    internal static readonly TutorialStep WaitRange = SystemSettings.Add(
        "Wait Range Expanded raises the maximum wait for a command step from 12 to 30 seconds.",
        "Wait Range Expanded erhöht die maximale Wartezeit eines Befehlsschritts von 12 auf 30 Sekunden.");
    internal static readonly TutorialStep Integrity = SystemSettings.Add(
        "Hashed Stats adds an integrity value to the report. Check with your venue before changing this setting.",
        "Hashed Stats ergänzt im Bericht einen Prüfwert. Stimme Änderungen mit deiner Veranstaltungsleitung ab.");
    internal static readonly TutorialStep Export = SystemSettings.Add(
        "Export saves a JSON copy of your settings. Make a backup before importing and keep files containing personal settings private.",
        "Export sichert deine Einstellungen als JSON Datei. Erstelle vor einem Import eine Sicherung und behandle persönliche Einstellungen vertraulich.");
    internal static readonly TutorialStep Import = SystemSettings.Add(
        "Import reads a configuration file. When prompted, Merge combines entries and Full Replace replaces the current setup.",
        "Import liest eine Konfigurationsdatei ein. Bei der Auswahl führt Merge Einträge zusammen und Full Replace ersetzt die aktuelle Konfiguration.");

    private static readonly TutorialSection Visual = new("Settings   Visual", Page.Settings);
    internal static readonly TutorialStep Lock = Visual.Add(
        "Lock Position keeps the separate button bar in place. Choose its orientation and button width below.",
        "Lock Position fixiert die ausgelagerte Tastenleiste. Darunter wählst du die Ausrichtung und die Breite der Tasten.");

    internal static readonly TutorialStep Width = Visual.Add(
        "Choose a horizontal or vertical bar. Fixed width gives each shortcut the same width regardless of its label.",
        "Wähle eine waagerechte oder senkrechte Leiste. Fixed width gibt allen Tasten unabhängig von der Beschriftung dieselbe Breite.");
    internal static readonly TutorialStep DrawingScale = Visual.Add(
        "Scale changes the size of the drawings in the game world. Start with a small change and check the result at your table.",
        "Scale ändert die Größe der Zeichnungen in der Spielwelt. Beginne mit einer kleinen Änderung und prüfe das Ergebnis am Tisch.");
    internal static readonly TutorialStep HandSpacing = Visual.Add(
        "Vertical hand spacing sets the distance between hands in Player Hands. Scale also affects this distance. The first hand stays in place.",
        "Vertical hand spacing legt bei Player Hands den Abstand zwischen den Händen fest. Scale skaliert diesen Abstand mit. Die erste Hand bleibt an ihrer Position.");
    internal static readonly TutorialStep Offsets = Visual.Add(
        "Player Hands moves the cards by the X, Y and Z offsets in yalms. Offset Rotation turns the fan in degrees.",
        "Bei Player Hands verschieben X, Y und Z die Karten in Yalms. Offset Rotation dreht den Fächer in Grad.");
    internal static readonly TutorialStep SuitColors = Visual.Add(
        "Set the drawing colors for spades, clubs, hearts and diamonds separately. Pick colors you can distinguish against the table.",
        "Wähle für Pik, Kreuz, Herz und Karo getrennte Farben. Achte darauf, dass du sie auf dem Tisch gut unterscheiden kannst.");

#if DEBUG
    private static readonly TutorialSection TestSettings = new("Settings   DEBUG", Page.Settings);
    internal static readonly TutorialStep Executor = TestSettings.Add(
        "Choose a payout method for testing. Automatic selects the available trade integration.",
        "Wähle für Tests eine Auszahlungsmethode. Automatic verwendet die verfügbare Handelsanbindung.");
    internal static readonly TutorialStep TradeLog = TestSettings.Add(
        "Detailed trade logging records payout steps for debugging. It resets when the plugin loads.",
        "Das ausführliche Handelsprotokoll zeichnet Auszahlungsschritte zur Fehlersuche auf. Beim Laden wird die Option zurückgesetzt.");
    internal static readonly TutorialStep Installed = TestSettings.Add(
        "Installed tells you whether Dropbox is present. If it is missing, Automatic uses integrated trade.",
        "Installed zeigt, ob Dropbox installiert ist. Fehlt es, verwendet Automatic den integrierten Handel.");
    internal static readonly TutorialStep Active = TestSettings.Add(
        "Active indicates whether the installed integration is ready. Check both lines before forcing a method for testing.",
        "Active zeigt, ob die installierte Anbindung bereit ist. Prüfe beide Zeilen, bevor du für Tests eine Methode erzwingst.");
#endif

    private static readonly TutorialSection Presets = new("Presets", Page.Presets);
    internal static readonly TutorialStep CreatePreset = Presets.Add(
        "Create saves a snapshot of your current setup. Name the new preset so you can find it again before your next session.",
        "Create speichert den aktuellen Stand deiner Einstellungen. Gib der Vorlage einen Namen, damit du sie vor der nächsten Sitzung wiederfindest.");
    internal static readonly TutorialStep ImportPreset = Presets.Add(
        "Import adds presets from a JSON file. Review the imported settings before applying a preset.",
        "Import fügt Vorlagen aus einer JSON Datei hinzu. Prüfe die Einstellungen, bevor du eine Vorlage anwendest.");
    internal static readonly TutorialStep Assign = Presets.Add(
        "Show Assignment Rule Options reveals which parts of your setup each preset can change when applied.",
        "Show Assignment Rule Options zeigt, welche Teile deiner Konfiguration eine Vorlage beim Anwenden ändern darf.");

    internal static readonly TutorialStep StackFirst = Presets.Add(
        "Try the left arrow beside Tutorial A. It adds the example to the chat preview without changing your settings. The right arrow removes it again.",
        "Probiere den Pfeil nach links neben Tutorial A aus. Er fügt das Beispiel zur Chatvorschau hinzu. Deine Einstellungen bleiben dabei erhalten. Der Pfeil nach rechts entfernt das Beispiel wieder.");
    internal static readonly TutorialStep StackSecond = Presets.Add(
        "Add the second example. The numbers show the order you clicked, independent of the row order. For shared categories the last preset wins.",
        "Füge das zweite Beispiel hinzu. Die Zahlen zeigen die Klickreihenfolge, unabhängig von der Reihenfolge der Zeilen. Bei gemeinsamen Kategorien zählt die letzte Vorlage.");

    internal static readonly TutorialStep StackOrder = Presets.Add(
        "This list shows the order in which the presets apply. Remove one example and add it again to move it to the end.",
        "Diese Liste zeigt die Reihenfolge, in der die Vorlagen wirken. Entferne ein Beispiel und füge es erneut hinzu, um es ans Ende zu stellen.");
    internal static readonly TutorialStep Preview = Presets.Add(
        "The preview simulates chat for a sample hand. The first line uses the greeting from the last example in the list. Nothing is sent to chat.",
        "Die Vorschau simuliert den Chat einer Beispielhand. In der ersten Zeile siehst du die Begrüßung des letzten Beispiels in der Liste. Es wird nichts gesendet.");
    internal static readonly TutorialStep PreviewReset = Presets.Add(
        "Back to current clears the preview selection and shows your current setup. It does not undo a preset you have already applied.",
        "Back to current leert die Auswahl und zeigt deine aktuellen Einstellungen. Bereits angewendete Vorlagen macht die Taste nicht rückgängig.");
    internal static readonly TutorialStep PreviewUse = Presets.Add(
        "Use as shown normally applies all selected presets in numbered order, including selected settings outside the chat preview. The examples cannot change your configuration.",
        "Use as shown übernimmt normalerweise alle gewählten Vorlagen in der nummerierten Reihenfolge, auch Einstellungen außerhalb der Chatvorschau. Die Beispiele können deine Konfiguration nicht ändern.");

    internal static readonly TutorialSection Timers = new("Timers", Page.Timers);
    internal static readonly TutorialStep CreateTimer = Timers.Add(
        "Create adds a real timer. This tour uses a separate example. It disappears when you leave and cannot send messages or trigger payouts.",
        "Create legt einen echten Timer an. Die Tour zeigt ein eigenes Beispiel. Es verschwindet beim Verlassen und kann weder Nachrichten senden noch Auszahlungen starten.");
    internal static readonly TutorialStep FilterTimers = Timers.Add(
        "Type part of a name to filter the list. The status bar still shows all enabled timers for this location.",
        "Gib einen Teil des Namens ein, um die Liste zu filtern. Unten bleiben alle eingeschalteten Timer für diesen Standort sichtbar.");
    internal static readonly TutorialStep TimerHeader = Timers.Add(
        "Choose a color to identify this timer in the status bar. The checkbox switches it on or off. Hold Ctrl and click X to delete a timer.",
        "An der Farbe erkennst du den Timer in der Statusleiste. Das Kästchen schaltet ihn ein oder aus. Halte Strg gedrückt und klicke auf X, um einen Timer zu löschen.");
    internal static readonly TutorialStep TimerDuplicate = Timers.Add(
        "D places an independent copy below the original. It keeps the schedule, address, rules and actions. The timer and Activate on entry both start off.",
        "D legt eine unabhängige Kopie unter dem Original an. Zeitplan, Adresse, Regeln und Aktionen bleiben erhalten. Der Timer und Activate on entry sind zunächst ausgeschaltet.");
    internal static readonly TutorialStep TimerName = Timers.Add(
        "Open a timer to edit it. Give it a name that tells you what will happen when the countdown ends.",
        "Öffne einen Timer zum Bearbeiten. Wähle einen Namen, an dem du beim Countdown gleich erkennst, welche Aktion ansteht.");
    internal static readonly TutorialStep TimerLocation = Timers.Add(
        "Use Set from current and tick the left box to limit this timer to one address. Leaving pauses the timer and cancels pending automatic actions.",
        "Mit Set from current übernimmst du die Adresse. Das linke Kästchen begrenzt den Timer auf diesen Ort. Beim Verlassen pausiert er und verwirft wartende automatische Aktionen.");
    internal static readonly TutorialStep TimerEntrySwitch = Timers.Add(
        "The right box enables the timer when you enter the saved location, even if you turned it off earlier. The schedule and rules still apply.",
        "Das rechte Kästchen schaltet den Timer beim Betreten der Adresse ein, auch wenn du ihn vorher ausgeschaltet hast. Zeitplan und Regeln gelten weiterhin.");
    internal static readonly TutorialStep TimerScheduleMode = Timers.Add(
        "Schedule decides when to run. The example will switch between a repeating interval, fixed times and an event as you move through the next steps.",
        "Schedule bestimmt den Auslöser. In den nächsten Schritten wechselt das Beispiel automatisch zwischen Intervall, festen Uhrzeiten und einem Ereignis.");
    internal static readonly TutorialStep TimerInterval = Timers.Add(
        "Interval repeats the action every 30 minutes in this example. The two fields show hours and minutes. Use the arrows or type a value.",
        "Interval wiederholt die Aktion hier alle 30 Minuten. Die beiden Felder zeigen Stunden und Minuten. Nutze die Pfeile oder gib die Werte direkt ein.");
    internal static readonly TutorialStep TimerFit = Timers.Add(
        "Fit to rounds each planned time to the nearest point on a time grid. With a 15 minute grid, a reminder planned for 20:13 moves to 20:15.",
        "Fit to rundet jede geplante Uhrzeit auf das nächste Zeitraster. Bei einem Raster von 15 Minuten rückt eine Erinnerung von 20:13 auf 20:15.");
    internal static readonly TutorialStep TimerWindow = Timers.Add(
        "Window limits rounding. With three minutes, 20:13 moves to 20:15 but 20:10 stays at 20:10. A queued action can also start up to three minutes late.",
        "Window begrenzt die Rundung. Bei drei Minuten wird aus 20:13 die Uhrzeit 20:15. 20:10 bleibt unverändert. Eine wartende Aktion darf zudem bis zu drei Minuten später starten.");
    internal static readonly TutorialStep TimerFixed = Timers.Add(
        "SpecificTime runs daily at the listed local times. Here the reminders are set for 20:30 and 22:00. Use the plus button to add another time.",
        "SpecificTime löst täglich zu den eingetragenen Ortszeiten aus. Hier sind Erinnerungen um 20:30 und 22:00 geplant. Mit der Plustaste fügst du eine Uhrzeit hinzu.");
    internal static readonly TutorialStep TimerEvent = Timers.Add(
        "Situation waits for an event. Trade reacts to a player trade. Other options include a player joining, leaving, taking an action or withdrawing Gil.",
        "Situation wartet auf ein Ereignis. Trade reagiert auf einen Spielerhandel. Du kannst auch auf Beitritt, Austritt, Spieleraktionen oder das Abheben von Gil reagieren.");
    internal static readonly TutorialStep TimerGroupCount = Timers.Add(
        "PlayerCount triggers when the party changes to exactly this many players. The dealer and test players do not count.",
        "PlayerCount löst aus, wenn die Gruppe nach einer Änderung genau diese Spielerzahl erreicht. Dealer und Testspieler zählen dabei nicht mit.");
    internal static readonly TutorialStep TimerDelay = Timers.Add(
        "Back on Trade, Delay waits one minute. Another trade from the same player during that wait adds the amounts together and restarts the delay.",
        "Zurück bei Trade wartet Delay hier eine Minute. Handelt derselbe Spieler in dieser Zeit erneut, werden die Beträge addiert und die Wartezeit beginnt von vorn.");
    internal static readonly TutorialStep TimerHours = Timers.Add(
        "Active times limits when a timer may run. Add a range for each shift. An empty list allows the full day. If every range is switched off, the timer stays idle.",
        "Active times begrenzt die Laufzeit. Lege für jede Schicht einen Zeitraum an. Eine leere Liste erlaubt den ganzen Tag. Sind alle Zeiträume ausgeschaltet, bleibt der Timer inaktiv.");
    internal static readonly TutorialStep TimerRange = Timers.Add(
        "Start sets the beginning of a shift. Duration is its length. Starting at 20:00 for five hours keeps the timer available until 01:00 the next day.",
        "Start legt den Beginn fest. Duration ist die Dauer. Beginnt die Schicht um 20:00 und dauert fünf Stunden, ist der Timer bis 01:00 am nächsten Tag verfügbar.");
    internal static readonly TutorialStep TimerTableRule = Timers.Add(
        "Choose a condition on the left. Active requires it, Inactive requires the opposite and the first button ignores it. Here the table must be open.",
        "Wähle links die Bedingung. Active verlangt, dass sie zutrifft. Inactive verlangt das Gegenteil. Die erste Taste ignoriert sie. Hier muss der Tisch offen sein.");
    internal static readonly TutorialStep TimerPlayersRule = Timers.Add(
        "More than zero requires at least one active player at the table. The dealer is excluded. This rule checks the table even when the trigger is a trade.",
        "More than mit dem Wert null verlangt mindestens einen aktiven Spieler am Tisch. Der Dealer zählt nicht mit. Die Regel prüft den Tisch auch bei einem Handel.");
    internal static readonly TutorialStep TimerStatsRule = Timers.Add(
        "Started with Active requires a running statistics session. All enabled rules must pass together. Here the table must also be open and have a player.",
        "Started mit Active verlangt eine laufende Statistik. Alle gesetzten Regeln müssen gleichzeitig zutreffen. Hier muss auch der Tisch offen und ein Spieler aktiv sein.");
    internal static readonly TutorialStep TimerAddAction = Timers.Add(
        "Add action appends another step to this timer. You can combine different actions or use the same type several times. Each row has its own settings.",
        "Add action fügt dem Timer einen weiteren Schritt hinzu. Du kannst verschiedene Aktionen kombinieren oder denselben Typ mehrfach verwenden. Jede Zeile hat eigene Einstellungen.");
    internal static readonly TutorialStep TimerActionMode = Timers.Add(
        "Action chooses what happens. Chat sends text. Command and CustomButton run saved groups. SystemEvent can trigger a system action. PayoutAll starts payouts for active players.",
        "Action legt die Aktion fest. Chat sendet Text. Command und CustomButton starten gespeicherte Gruppen. SystemEvent löst eine Systemaktion aus. PayoutAll startet Auszahlungen für aktive Spieler.");
    internal static readonly TutorialStep TimerTableOpen = Timers.Add(
        "TableOpen opens a closed table at 20:00. If automatic statistics are enabled, a new session starts without a prompt using your inventory balance or a detached bank at zero. Running statistics stay intact.",
        "TableOpen öffnet den geschlossenen Tisch um 20:00. Ist der Statistikstart aktiviert, beginnt die Erfassung ohne Rückfrage mit dem Inventarbestand oder einer internen Bank bei null. Laufende Statistiken bleiben erhalten.");
    internal static readonly TutorialStep TimerPFOpen = Timers.Add(
        "The same timer runs PFOpen next. It starts recruitment with your PF settings and leaves active listings alone. A timer with either opening action runs its whole list even with the plugin window closed.",
        "Derselbe Timer startet danach mit PFOpen die Suche. Eine laufende Suche bleibt unverändert. Enthält ein Timer eine der beiden Öffnungsaktionen, läuft seine ganze Liste auch bei geschlossenem Pluginfenster.");
    internal static readonly TutorialStep TimerActionOrder = Timers.Add(
        "Actions run from top to bottom. Up and Down move a single action. Hold Ctrl and click X to remove it. The timer keeps its other actions.",
        "Die Aktionen laufen von oben nach unten. Up und Down verschieben eine einzelne Aktion. Halte Strg gedrückt und klicke auf X, um sie zu entfernen. Die übrigen Aktionen bleiben erhalten.");
    internal static readonly TutorialStep TimerGroup = Timers.Add(
        "For Command, choose a saved command group in Select. CustomButton lists groups from Own Buttons instead. A trade supplies the player as the target.",
        "Bei Command wählst du unter Select eine gespeicherte Befehlsgruppe. Bei CustomButton erscheinen die Gruppen aus Own Buttons. Ein Handel liefert den Spieler als Ziel.");
    internal static readonly TutorialStep TimerText = Timers.Add(
        "For Chat, enter the message here. In this example the first placeholder becomes the trading player's name and the second becomes the total Gil amount.",
        "Bei Chat gibst du hier die Nachricht ein. Im Beispiel wird der erste Platzhalter durch den Namen des Handelspartners ersetzt und der zweite durch die gesamte Summe in Gil.");
    internal static readonly TutorialStep TimerTry = Timers.Add(
        "Try runs the entire list immediately, ignoring location, hours and rules. Check every action first, especially payouts. Try is disabled for this example.",
        "Try startet die gesamte Liste sofort und übergeht Standort, Zeiten und Regeln. Prüfe vorher alle Aktionen, besonders Auszahlungen. Im Beispiel ist Try gesperrt.");
    internal static readonly TutorialStep TimerOrder = Timers.Add(
        "Up and Down move a timer in the list and its row in the status bar. The schedule stays the same.",
        "Up und Down verschieben den Timer in der Liste und seine Zeile in der Statusleiste. Der Zeitplan bleibt gleich.");
    internal static readonly TutorialStep Timeline = Timers.Add(
        "The status bar shows the next countdown and a 24 hour timeline for this location. The orange line marks the current time. Hover for names and times. Scroll here for more rows.",
        "Die Statusleiste zeigt den nächsten Countdown und 24 Stunden für diesen Standort. Die orange Linie markiert die aktuelle Zeit. Fahre für Namen und Uhrzeiten über die Leiste. Scrolle für weitere Zeilen.");

    private static readonly TutorialSection Messages = new("Messages   Standard", Page.Messages);
    internal static readonly TutorialStep MessageHelp = Messages.Add(
        "This small question mark opens the variable reference. Use it to insert values like the player name into a message.",
        "Dieses kleine Fragezeichen öffnet die Variablenübersicht. Damit kannst du Werte wie den Spielernamen in Nachrichten einfügen.");
    internal static readonly TutorialStep MessageFilter = Messages.Add(
        "Search the default message batches by name or text. Expand a batch to see the lines the plugin can send.",
        "Durchsuche die mitgelieferten Nachrichtengruppen nach Name oder Text. Öffne eine Gruppe, um die möglichen Nachrichten zu sehen.");

    internal static readonly TutorialStep Dividor = Messages.Add(
        "Dividor supplies the separator used in many command chains. Editing this one batch changes the separator wherever those chains use it.",
        "Dividor liefert die Trennzeile für viele Befehlsketten. Änderst du diese Gruppe, ändert sich die Trennzeile überall dort, wo die Ketten sie verwenden.");
    internal static readonly TutorialStep MessageLine = Messages.Add(
        "Each row is one possible message. The field edits that variant. The button at the right removes only this row.",
        "Jede Zeile ist eine mögliche Nachricht. Im Feld bearbeitest du die Variante. Die Taste rechts entfernt nur diese Zeile.");
    internal static readonly TutorialStep MessageAdd = Messages.Add(
        "Line adds another alternative. A batch normally returns one line each time a command requests it.",
        "Line ergänzt eine weitere Variante. Bei jedem Aufruf durch einen Befehl liefert die Gruppe normalerweise eine Zeile.");
    internal static readonly TutorialStep MessageMode = Messages.Add(
        "Random chooses a variant at random. First always uses the first row. Iterative cycles through the rows in order.",
        "Random wählt zufällig. First nimmt immer die erste Zeile. Iterative geht die Zeilen der Reihe nach durch.");
    internal static readonly TutorialStep MessageEdit = Messages.Add(
        "Text Edit Mode lets you edit several lines together. Save commits the draft. Use Custom to create your own batches.",
        "Text Edit Mode öffnet mehrere Zeilen zur gemeinsamen Bearbeitung. Save übernimmt den Entwurf. Unter Custom erstellst du eigene Nachrichtengruppen.");

    private static readonly TutorialSection CustomMessages = new("Messages   Custom", Page.Messages);
    internal static readonly TutorialStep CustomMessageFilter = CustomMessages.Add(
        "Use this filter to find your own message batches by name or text. Clear it to see the full list.",
        "Mit diesem Filter findest du eigene Nachrichtengruppen nach Name oder Text. Leere die Suche für die vollständige Liste.");
    internal static readonly TutorialStep NewBatch = CustomMessages.Add(
        "New Batch creates a group for your own messages. Give it a distinct name so you can reference it in commands.",
        "New Batch erstellt eine Gruppe für eigene Nachrichten. Vergib einen eindeutigen Namen, damit du sie in Befehlen verwenden kannst.");

    internal static readonly TutorialStep BatchName = CustomMessages.Add(
        "This temporary batch shows where to give your own messages a unique name. Use that same name in a command to request a line.",
        "Dieses vorübergehende Beispiel zeigt, wo du deiner Gruppe einen eindeutigen Namen gibst. Mit diesem Namen rufst du in einem Befehl eine Zeile ab.");
    internal static readonly TutorialStep BatchLines = CustomMessages.Add(
        "Here two greetings serve the same purpose. Add another row for a different wording. Use the variable reference to personalize the greeting.",
        "Hier erfüllen zwei Begrüßungen denselben Zweck. Ergänze eine Zeile für eine andere Formulierung. Mit der Variablenübersicht kannst du die Begrüßung personalisieren.");
    internal static readonly TutorialStep BatchMode = CustomMessages.Add(
        "Iterative alternates between the greetings. Pick First while testing a specific wording. The sample disappears when you leave this tab.",
        "Iterative wechselt zwischen den Begrüßungen. Mit First kannst du eine Formulierung gezielt testen. Das Beispiel verschwindet beim Verlassen des Reiters.");

    private static readonly TutorialSection Commands = new("Commands", Page.Commands);
    internal static readonly TutorialStep Chains = Commands.Add(
        "A command chain runs several steps in order. Expand a group to review its messages, actions and waits.",
        "Eine Befehlskette führt mehrere Schritte der Reihe nach aus. Öffne eine Gruppe, um Nachrichten, Aktionen und Wartezeiten zu prüfen.");
    internal static readonly TutorialStep CommandFilter = Commands.Add(
        "Search by command name or text to find the chain you want to edit.",
        "Suche nach Befehlsname oder Text, um die gewünschte Kette zu bearbeiten.");
    internal static readonly TutorialStep PlayerStart = Commands.Add(
        "Player Start is called Initial internally. This chain runs when a player receives their starting hand. Read the rows from top to bottom.",
        "Player Start heißt intern Initial. Diese Kette läuft beim Austeilen der Starthand eines Spielers. Lies die Zeilen von oben nach unten.");
    internal static readonly TutorialStep CommandActive = Commands.Add(
        "Act enables a step. Clear it to leave a step in the chain while skipping it during execution.",
        "Act aktiviert einen Schritt. Entferne den Haken, um ihn in der Kette zu behalten und bei der Ausführung zu überspringen.");
    internal static readonly TutorialStep CommandGroup = Commands.Add(
        "Steps with the same nonzero group number are alternatives. The group selects one per trigger. Zero keeps a step independent.",
        "Schritte mit derselben Gruppennummer über null sind Alternativen. Die Gruppe wählt pro Auslösung einen davon. Null lässt einen Schritt unabhängig.");
    internal static readonly TutorialStep CommandText = Commands.Add(
        "C switches between entering a message and calling another chain. A message can refer to a batch such as Dividor.",
        "C wechselt zwischen einer Nachricht und dem Aufruf einer anderen Kette. Eine Nachricht kann auf eine Gruppe wie Dividor verweisen.");
    internal static readonly TutorialStep CommandWait = Commands.Add(
        "Wait sets the delay in seconds. Fixed delay in the next column ignores the speed multiplier under Auto.",
        "Wait legt die Wartezeit in Sekunden fest. Eine feste Wartezeit in der nächsten Spalte ignoriert den Faktor unter Auto.");
    internal static readonly TutorialStep CommandAD = Commands.Add(
        "AD compares the final party or alliance message with the last one and skips identical output. It is unavailable for command references.",
        "AD vergleicht die fertige Gruppenmeldung mit der letzten und überspringt identische Ausgaben. Für Befehlsverweise ist AD gesperrt.");
    internal static readonly TutorialStep CommandNew = Commands.Add(
        "Add Command Step appends a row. The arrows move it into position. Own Buttons lets you create shortcuts you can trigger yourself.",
        "Add Command Step hängt eine Zeile an. Mit den Pfeilen verschiebst du sie. Unter Own Buttons erstellst du Tasten für selbst ausgelöste Aktionen.");

    private static readonly TutorialSection OwnButtons = new("Commands   Own Buttons", Page.Commands);
    internal static readonly TutorialStep OwnEnabled = OwnButtons.Add(
        "This example is temporary. Active enables a group. The visibility button on a real group controls whether its shortcut appears on Main.",
        "Dieses Beispiel ist vorübergehend. Active aktiviert eine Gruppe. Die Sichtbarkeitstaste einer echten Gruppe bestimmt, ob ihre Taste auf Main erscheint.");
    internal static readonly TutorialStep OwnLabel = OwnButtons.Add(
        "Label is the text printed on the button. Leave it empty to use the group name. Style Overrides changes the appearance of this button alone.",
        "Label ist die Beschriftung der Taste. Ohne Beschriftung erscheint der Gruppenname. Style Overrides ändert nur das Aussehen dieser Taste.");
    internal static readonly TutorialStep OwnCommand = OwnButtons.Add(
        "Add steps just like in Player Start. A click on your finished shortcut runs this chain. The example never sends a message.",
        "Ergänze Schritte wie bei Player Start. Ein Klick auf deine fertige Taste führt die Kette aus. Das Beispiel sendet keine Nachricht.");

    internal static readonly TutorialStep AddGroup = OwnButtons.Add(
        "Enter a unique name and choose Add Group. Add commands to the group and make its button visible on Main.",
        "Gib einen eindeutigen Namen ein und wähle Add Group. Füge Befehle hinzu und blende die Taste auf Main ein.");
    internal static readonly TutorialStep Break = OwnButtons.Add(
        "Add Break starts a new row of buttons. Move the break between groups to organize the bar.",
        "Add Break beginnt eine neue Tastenreihe. Verschiebe den Umbruch zwischen die Gruppen, um die Leiste zu ordnen.");

    private static readonly TutorialSection Regex = new("Regex   Standard", Page.Regexes);
    internal static readonly TutorialStep Patterns = Regex.Add(
        "These patterns recognize messages and game events. Search by name or pattern and expand an entry to inspect its action.",
        "Diese Muster erkennen Nachrichten und Spielereignisse. Suche nach Name oder Muster und öffne einen Eintrag, um seine Aktion zu prüfen.");
    internal static readonly TutorialStep EditPatterns = Regex.Add(
        "Standard entries are protected. Changing them can interrupt detection. Use Custom to add a separate pattern.",
        "Standardeinträge sind geschützt. Änderungen können die Erkennung unterbrechen. Unter Custom kannst du ein eigenes Muster ergänzen.");
    internal static readonly TutorialStep Inbound = Regex.Add(
        "Trade: Inbound recognizes an incoming trade request. You can inspect the rule while standard editing stays locked.",
        "Trade: Inbound erkennt eingehende Handelsanfragen. Du kannst die Regel auch bei gesperrter Bearbeitung ansehen.");
    internal static readonly TutorialStep RegexEnable = Regex.Add(
        "The first checkbox enables detection. The second determines whether uppercase and lowercase letters must match exactly.",
        "Das erste Kästchen aktiviert die Erkennung. Das zweite bestimmt, ob Großschreibung und Kleinschreibung genau stimmen müssen.");
    internal static readonly TutorialStep RegexChannel = Regex.Add(
        "The source checkboxes choose which channels are checked. The incoming trade notification comes from System.",
        "Die Kästchen für die Quelle bestimmen die geprüften Kanäle. Die eingehende Handelsanfrage stammt aus System.");
    internal static readonly TutorialStep RegexMode = Regex.Add(
        "Trigger runs an action on a match. The variable mode instead stores information for later use.",
        "Trigger führt bei einem Treffer eine Aktion aus. Der Variablenmodus speichert Informationen für die spätere Verwendung.");
    internal static readonly TutorialStep RegexPattern = Regex.Add(
        "Each line matches a possible wording. The part in parentheses captures the player name. Separate patterns cover different client languages.",
        "Jede Zeile erkennt eine mögliche Formulierung. Der Teil in Klammern erfasst den Spielernamen. Eigene Muster decken verschiedene Spielsprachen ab.");
    internal static readonly TutorialStep RegexAction = Regex.Add(
        "TradePartner remembers who requested the trade. Other rules handle the amount and completion. Use Custom to create your own rules.",
        "TradePartner merkt sich den Handelspartner. Andere Regeln erkennen den Betrag und den Abschluss. Unter Custom erstellst du eigene Regeln.");

    private static readonly TutorialSection CustomRegex = new("Regex   Custom", Page.Regexes);
    internal static readonly TutorialStep FindPattern = CustomRegex.Add(
        "Search your own rules by name or pattern. Clear the search to show all custom entries again.",
        "Durchsuche deine Regeln nach Name oder Muster. Leere die Suche, um alle eigenen Einträge zu sehen.");
    internal static readonly TutorialStep NewPattern = CustomRegex.Add(
        "Add Custom Regex Entry creates a rule. Give it a name, define the pattern and choose the action for a match.",
        "Add Custom Regex Entry erstellt eine Regel. Vergib einen Namen, lege das Muster fest und wähle die Aktion für einen Treffer.");

    internal static readonly TutorialStep CustomSource = CustomRegex.Add(
        "This example listens to party chat only. Select the fewest sources you need to avoid unintended matches.",
        "Dieses Beispiel prüft nur den Gruppenchat. Wähle möglichst wenige Quellen, damit keine unerwünschten Treffer entstehen.");
    internal static readonly TutorialStep CustomPattern = CustomRegex.Add(
        "Here a short word is matched as a whole message. Add a separate pattern for another wording and test it before turning the rule on.",
        "Hier wird ein kurzes Wort als vollständige Nachricht erkannt. Ergänze für andere Formulierungen ein eigenes Muster und teste es vor dem Einschalten.");
    internal static readonly TutorialStep CustomAction = CustomRegex.Add(
        "Choose what a match should do. The example is disabled and never processes real chat. On your own entry, check the action before enabling it.",
        "Wähle die Aktion für einen Treffer. Das Beispiel ist deaktiviert und verarbeitet keinen echten Chat. Prüfe bei deiner eigenen Regel vor dem Aktivieren die Aktion.");

    private static readonly TutorialSection Stats = new("Stats", Page.Stats);
    internal static readonly TutorialStep StatsActivated = Stats.Add(
        "On starts recording the balance and time. Off saves the closing values. Use Old Layout to edit the start time or starting inventory balance.",
        "On startet die Erfassung von Guthaben und Zeit. Off speichert die Endwerte. Unter Old Layout kannst du Startzeit und Anfangsbestand im Inventar bearbeiten.");
    internal static readonly TutorialStep CompactStatsSettings = Stats.Add(
        "Choose your tracking mode before starting. You can adjust wages, cut and tips during the session.",
        "Wähle die Erfassungsart vor dem Start. Lohn, Anteil und Trinkgeld kannst du während der Sitzung anpassen.");
    internal static readonly TutorialStep WageType = Stats.Add(
        "Enter the wage per interval or choose Fixed for one payment per session. Fixed disables rounding.",
        "Gib den Lohn pro Intervall ein oder wähle Fixed für eine einmalige Zahlung pro Sitzung. Bei Fixed entfällt die Rundung.");
    internal static readonly TutorialStep TipRing = Stats.Add(
        "Drag to an amount to add a tip. Hold Shift to subtract. With + Custom you can enter a negative correction.",
        "Ziehe auf einen Betrag, um Trinkgeld zu addieren. Halte zum Abziehen die Umschalttaste gedrückt. Mit + Custom kannst du eine negative Korrektur eingeben.");
    internal static readonly TutorialStep DealerStats = Stats.Add(
        "Extra Stats shows the current session from the dealer’s perspective. Positive profit goes to the dealer, negative profit to the manager. Copy shares just this summary.",
        "Extra Stats zeigt die aktuelle Sitzung aus Sicht des Dealers. Bei positivem Profit erhält der Dealer Geld, bei negativem der Manager. Copy kopiert nur diese Übersicht.");
    internal static readonly TutorialStep Reports = Stats.Add(
        "Choose Current statistics for the live calculation or open an archived report by date. Check the selection before starting a new session.",
        "Wähle Current statistics für die aktuelle Berechnung oder öffne einen gespeicherten Bericht nach Datum. Prüfe die Auswahl vor einer neuen Sitzung.");
    internal static readonly TutorialStep ClearStats = Stats.Add(
        "Clear Statistics resets this session. A cleared detached bank cannot be continued. Its report stays in the archive.",
        "Clear Statistics setzt diese Sitzung zurück. Eine geleerte interne Bank kannst du nicht fortsetzen. Der Bericht bleibt im Archiv.");

    internal static readonly TutorialStep StartBank = Stats.Add(
        "Start Bank begins recording the balance and time. Choose your tracking mode before starting. You can follow this tour without starting a session.",
        "Start Bank beginnt die Erfassung von Guthaben und Zeit. Wähle vorher den gewünschten Modus. Für die Tour kannst du die Statistik ausgeschaltet lassen.");
    internal static readonly TutorialStep EndBank = Stats.Add(
        "End Bank stops recording and saves the closing balance and time. With Detached tracking, you can continue this session the next time you start.",
        "End Bank beendet die Erfassung und speichert den Endbestand und die Uhrzeit. Bei Detached tracking kannst du diese Sitzung beim nächsten Start fortsetzen.");
    internal static readonly TutorialStep DetachedTracking = Stats.Add(
        "Off tracks your inventory gil. On counts trades with active players. Start at zero or continue with the last balance, tips and elapsed time. The switch locks while recording.",
        "Off erfasst dein Gil im Inventar. On zählt Trades mit aktiven Spielern. Starte bei null oder übernimm Bank, Trinkgeld und Zeit der letzten Sitzung. Während der Erfassung ist der Schalter gesperrt.");
    internal static readonly TutorialStep StatsOnOpen = Stats.Add(
        "Opening the table also starts statistics. With Detached tracking, you can choose to continue when opening manually. A timer always starts a new detached bank at zero.",
        "Damit startet die Statistik beim Öffnen des Tisches. Bei Detached tracking kannst du beim manuellen Öffnen die letzte Sitzung fortsetzen. Ein Timer startet eine neue interne Bank bei null.");

    internal static readonly TutorialStep OpeningBalance = Stats.Add(
        "Use the pencil to correct the starting inventory balance. The starting balance of a detached bank is always zero.",
        "Mit dem Stift korrigierst du den Anfangsbestand im Inventar. Der Anfangsbestand der internen Bank ist immer null.");
    internal static readonly TutorialStep DetachedBalance = Stats.Add(
        "Deposits raise the dealer bank and payouts lower it. If players deposit 100000 gil and you pay out 130000, the balance is negative by 30000 gil.",
        "Einzahlungen erhöhen die interne Bank und Auszahlungen senken sie. Zahlen Spieler 100000 Gil ein und du zahlst 130000 aus, liegt die Bank mit 30000 Gil im Minus.");
    internal static readonly TutorialStep OpeningTime = Stats.Add(
        "Set confirms a corrected start time. Last hour fills in the start of the current hour. Verify the date because time affects interval wages.",
        "Set bestätigt die korrigierte Startzeit. Last hour setzt den Beginn der aktuellen Stunde ein. Prüfe das Datum, denn die Zeit beeinflusst den Intervalllohn.");

    internal static readonly TutorialStep Tips = Stats.Add(
        "Record tips here so you can distinguish them from the result of the hands played.",
        "Erfasse hier Trinkgeld, damit du es vom Ergebnis der gespielten Hände unterscheiden kannst.");
    internal static readonly TutorialStep TipButtons = Stats.Add(
        "The amount buttons add tips. Hold Shift while clicking to subtract a correction. Double click the total above to enter an exact balance.",
        "Die Betragstasten addieren Trinkgeld. Halte beim Klicken die Umschalttaste zum Abziehen gedrückt. Ein Doppelklick auf die Summe darüber erlaubt die direkte Eingabe.");
    internal static readonly TutorialStep TipCustom = Stats.Add(
        "Custom lets you enter a single tip of any size. Add applies the amount to the running total. Check the total after each change.",
        "Mit Custom gibst du ein einzelnes Trinkgeld frei ein. Add verrechnet den Betrag mit der laufenden Summe. Prüfe die Summe nach jeder Änderung.");

    internal static readonly TutorialStep Share = Stats.Add(
        "Payout sets the percentage of positive profit used in the calculation. At 20 percent, a profit of 100000 gil gives 20000 gil before wages.",
        "Payout legt den Anteil am positiven Gewinn fest. Bei 20 Prozent und 100000 Gil Gewinn sind das vor Abzug des Lohns 20000 Gil.");
    internal static readonly TutorialStep Wage = Stats.Add(
        "Fixed Wage uses one amount for the session. Turn it off to enter a rate per time interval and choose the interval beside the amount.",
        "Fixed Wage verwendet einen festen Betrag für die Sitzung. Schalte es aus, um einen Betrag je Zeitabschnitt und daneben das Intervall zu wählen.");
    internal static readonly TutorialStep Elapsed = Stats.Add(
        "Time passed is the duration used to calculate wages. When you continue a detached session, the break is excluded.",
        "Time passed zeigt die Dauer für die Lohnberechnung. Wenn du eine Sitzung mit interner Bank fortsetzt, zählt die Pause nicht mit.");
    internal static readonly TutorialStep Rounding = Stats.Add(
        "Up counts a partial interval in full. Down drops it. Even rounds to the nearest interval, counting half an interval up.",
        "Up zählt angefangene Intervalle voll. Down lässt sie weg. Even rundet auf das nächste Intervall, ab der Hälfte aufwärts.");

    internal static readonly TutorialStep StatsOptions = Stats.Add(
        "Stats Settings controls which balances are set aside before calculating profit. Review both options before reading the result.",
        "Stats Settings bestimmt, welche Guthaben vor der Gewinnberechnung abgezogen werden. Prüfe beide Optionen vor dem Ablesen des Ergebnisses.");
    internal static readonly TutorialStep Subtract = Stats.Add(
        "Subtract player banks removes the sum of player balances from the difference. Use this when the gil you hold still includes their credit.",
        "Subtract player banks zieht die Summe der Spielerguthaben von der Differenz ab. Das ist sinnvoll, wenn dein Gilbestand noch deren Guthaben enthält.");
    internal static readonly TutorialStep HouseBank = Stats.Add(
        "House Bank sets aside the house float. The report subtracts it before calculating profit and adds it back in Return to mngr.",
        "House Bank reserviert das Startkapital des Hauses. Der Bericht zieht es vor der Gewinnberechnung ab und addiert es bei Return to mngr wieder.");

    internal static readonly TutorialStep Difference = Stats.Add(
        "Start with the ending balance and subtract the starting balance, any included player banks and the house float. The remainder is Difference.",
        "Ziehe vom Endbestand den Anfangsbestand, die berücksichtigten Spielerguthaben und das Hauskapital ab. Was bleibt, ist die Differenz.");
    internal static readonly TutorialStep Profit = Stats.Add(
        "Profit is the difference after tips are removed. Check for tips counted twice if this looks too low.",
        "Profit ist die Differenz nach Abzug der Trinkgelder. Prüfe bei einem zu niedrigen Wert, ob Trinkgelder doppelt erfasst wurden.");
    internal static readonly TutorialStep Calculation = Stats.Add(
        "Calculation shows the percentage amount and the wage deduction. A loss uses the full negative profit in the result instead of a percentage.",
        "Calculation zeigt den prozentualen Betrag und den Lohnabzug. Bei Verlust geht der volle negative Gewinn in das Ergebnis ein.");
    internal static readonly TutorialStep Result = Stats.Add(
        "Result includes the wage deduction. When a house float is configured, Return to mngr includes the float again. Check the correct line before settling.",
        "Result enthält den Lohnabzug. Bei eingetragenem Hauskapital enthält Return to mngr dieses Kapital wieder. Prüfe vor dem Abrechnen die richtige Zeile.");
    internal static readonly TutorialStep CopyReport = Stats.Add(
        "Copy puts the current report on the clipboard. Review the balances, time and calculation before sharing it.",
        "Copy legt den aktuellen Bericht in die Zwischenablage. Prüfe Guthaben, Zeit und Berechnung vor der Weitergabe.");

    internal static readonly TutorialStep[] CompactStatsOrder =
    [
        StatsActivated, CompactStatsSettings, StatsOnOpen, DetachedTracking, WageType, Rounding,
        Share, Subtract, HouseBank, TipRing, TipCustom, DealerStats, Reports, ClearStats,
        Difference, Profit, Calculation, Result, CopyReport
    ];

    // Archived reports appear directly below the selector. The live calculation is at the bottom.
    internal static readonly TutorialStep[] ArchivedStatsOrder =
    [
        Reports, .. Stats.Steps.GetRange(Difference.Order, Stats.Steps.Count - Difference.Order),
        .. Stats.Steps.GetRange(ClearStats.Order, Difference.Order - ClearStats.Order)
    ];

    private static readonly TutorialSection NormalLog = new("Stats   Normal Log", Page.Stats);
    internal static readonly TutorialStep LogPath = NormalLog.Add(
        "This line identifies the current log file. The normal log records table activity. Switch to Debug Log for more detail when investigating an issue.",
        "Hier steht die aktuelle Protokolldatei. Das normale Protokoll erfasst das Tischgeschehen. Für die Fehlersuche findest du mehr Details in Debug Log.");

    internal static readonly TutorialStep LogCopy = NormalLog.Add(
        "Copy All copies the current session log to the clipboard. Review the text before sharing it.",
        "Copy All kopiert das aktuelle Sitzungsprotokoll in die Zwischenablage. Prüfe den Text, bevor du ihn weitergibst.");
    internal static readonly TutorialStep LogExport = NormalLog.Add(
        "Export HTML creates a report that you can read in a browser.",
        "Export HTML erstellt einen Bericht, den du im Browser lesen kannst.");
    internal static readonly TutorialStep LogErase = NormalLog.Add(
        "Erase Log asks for confirmation before deleting the current normal log. The separate debug log and numbering remain intact.",
        "Erase Log fragt vor dem Löschen des aktuellen normalen Protokolls nach. Debugprotokoll und Nummerierung bleiben erhalten.");

    private static readonly TutorialSection DebugLog = new("Stats   Debug Log", Page.Stats);
    internal static readonly TutorialStep DetailsPath = DebugLog.Add(
        "The path identifies the detailed statistics log. Compare its session with the normal log before exporting details for a specific round.",
        "Der Pfad zeigt das ausführliche Statistikprotokoll. Vergleiche die Sitzung mit dem normalen Protokoll, bevor du Details zu einer Runde exportierst.");

    internal static readonly TutorialStep DetailsCopy = DebugLog.Add(
        "Copy All copies the detailed statistics log for troubleshooting. Check it for player data before sharing it.",
        "Copy All kopiert das detaillierte Statistikprotokoll zur Fehlersuche. Prüfe es vor der Weitergabe auf Spielerdaten.");
    internal static readonly TutorialStep DetailsExport = DebugLog.Add(
        "Export HTML saves the detailed log in a format you can open in a browser.",
        "Export HTML speichert das ausführliche Protokoll zum Öffnen im Browser.");

    private static readonly TutorialSection History = new("Stats   Round History", Page.Stats);
    internal static readonly TutorialStep Rewind = History.Add(
        "Expand a player to review earlier actions. Rewinding restores the entire table to that point. The timeline locks once the dealer has drawn.",
        "Öffne einen Spieler, um frühere Aktionen zu prüfen. Beim Zurückspringen wird der ganze Tisch zurückgesetzt. Sobald der Dealer gezogen hat, ist die Zeitleiste gesperrt.");
    internal static readonly TutorialStep ClearHistory = History.Add(
        "Clear History removes the saved points you could return to. Only clear them when you no longer need to rewind.",
        "Clear History entfernt die gespeicherten Zeitpunkte. Lösche sie erst, wenn du nicht mehr zurückspringen musst.");
    internal static readonly TutorialStep HistoryLock = History.Add(
        "Timeline Active allows a rewind. When the dealer has drawn another card, the timeline locks to prevent changes to earlier actions.",
        "Timeline Active erlaubt das Zurückspringen. Hat der Dealer eine weitere Karte gezogen, sperrt die Zeitleiste Änderungen an früheren Aktionen.");

    private static readonly TutorialSection UserStats = new("Stats   User Statistics", Page.Stats);
    internal static readonly TutorialStep Analyze = UserStats.Add(
        "Analyze existing round log builds player statistics from past rounds. Some older results are estimates.",
        "Analyze existing round log wertet frühere Runden pro Spieler aus. Einige ältere Ergebnisse sind Schätzungen.");
    internal static readonly TutorialStep Lifetime = UserStats.Add(
        "Expand a player to compare actions, wins, pushes and losses across hands. The total includes earlier imported rounds.",
        "Öffne einen Spieler, um Aktionen, Siege, Gleichstände und Niederlagen zu vergleichen. Die Summe enthält auch importierte Runden.");

    internal static readonly TutorialStep Trades = UserStats.Add(
        "Expand Session trade statistics to select a session and compare deposits and payouts for each player.",
        "Öffne Session trade statistics, um eine Sitzung auszuwählen und Einzahlungen und Auszahlungen pro Spieler zu vergleichen.");

    internal static readonly TutorialStep TradeSession = UserStats.Add(
        "Select the session by start time. Compare Traded in and Paid out for each player to check completed trades for that session.",
        "Wähle die Sitzung nach Startzeit. Vergleiche Traded in und Paid out pro Spieler, um die abgeschlossenen Handelsvorgänge zu prüfen.");
    internal static readonly TutorialStep TradeSave = UserStats.Add(
        "Save As exports the selected trade history as text. Close the table first because the export is locked while recording.",
        "Save As speichert die gewählte Handelshistorie als Text. Schließe vorher den Tisch, da der Export während der Aufzeichnung gesperrt ist.");

    private static readonly TutorialSection Drawing = new("Draw Logic", Page.DrawLogic);
    internal static readonly TutorialStep Docs = Drawing.Add(
        "This question mark opens the drawing reference with scripting instructions and examples.",
        "Dieses Fragezeichen öffnet die Anleitung mit Befehlen und Beispielen für Zeichenskripte.");
    internal static readonly TutorialStep DrawerLog = Drawing.Add(
        "Debug opens the drawing diagnostics window. Use it to inspect script activity while working on a drawing.",
        "Debug öffnet das Diagnosefenster für Zeichnungen. Dort kannst du beim Bearbeiten eines Skripts seine Ausführung verfolgen.");

    internal static readonly TutorialStep Entry = Drawing.Add(
        "Start Entry selects the first drawing script to run. Choose None to leave the starting entry empty.",
        "Start Entry wählt das erste Zeichenskript aus. Mit None lässt du den Starteintrag leer.");
    internal static readonly TutorialStep DrawerTests = Drawing.Add(
        "Draw Logic has its own Debug Mode for test hands and automatic file reloads. This is separate from the test players on the Debug page.",
        "Draw Logic hat einen eigenen Debug Mode für Testhände und automatisches Neuladen. Er ist unabhängig von den Testspielern auf der Seite Debug.");
    internal static readonly TutorialStep NewEntry = Drawing.Add(
        "Enter a unique name and choose New Entry to add a script. Expand its row to edit it.",
        "Vergib einen eindeutigen Namen und wähle New Entry für ein neues Skript. Öffne seine Zeile zur Bearbeitung.");

    internal static readonly TutorialStep Script = Drawing.Add(
        "Open a script entry to review its name and execution options. Names must be unique. Check the selected Start Entry after renaming.",
        "Öffne einen Skripteintrag für seinen Namen und die Ausführungsoptionen. Namen müssen eindeutig sein. Prüfe nach dem Umbenennen den Start Entry.");
    internal static readonly TutorialStep Iterate = Drawing.Add(
        "Iterate runs this entry once per player. Use it for drawings that depend on the individual hand or player position.",
        "Iterate führt den Eintrag einmal pro Spieler aus. Das eignet sich für Zeichnungen, die von Hand oder Position eines Spielers abhängen.");
    internal static readonly TutorialStep ScriptActive = Drawing.Add(
        "Active lets this entry run. Turn it off to temporarily exclude the script without deleting the file.",
        "Active erlaubt die Ausführung. Schalte es aus, um das Skript vorübergehend auszuschließen und die Datei zu behalten.");
    internal static readonly TutorialStep ScriptPath = Drawing.Add(
        "This path points to the script file. The small button beside it opens the path editor. Check the file before saving changes.",
        "Hier steht der Pfad zur Skriptdatei. Die kleine Taste daneben öffnet die Pfadeingabe. Prüfe die Datei vor dem Speichern.");
    internal static readonly TutorialStep ScriptReload = Drawing.Add(
        "Reload reads the current file from disk. Use it after editing externally. Create Default can overwrite the default file when you hold Ctrl.",
        "Reload liest die Datei erneut ein. Nutze das nach externen Änderungen. Create Default kann mit gedrückter Strg Taste die Standarddatei überschreiben.");
    internal static readonly TutorialStep Watch = Drawing.Add(
        "Auto Reload watches one script at a time in drawing debug mode. Selecting another script moves the watcher to that file.",
        "Auto Reload überwacht im Zeichenmodus für Tests jeweils ein Skript. Wählst du ein anderes, wechselt die Überwachung zu dieser Datei.");
    internal static readonly TutorialStep ScriptEdit = Drawing.Add(
        "Edit opens the script text. Save to file writes the draft. Reload from file replaces the draft with the saved version. Save before closing the editor.",
        "Edit öffnet den Skripttext. Save to file schreibt den Entwurf. Reload from file ersetzt ihn durch die gespeicherte Version. Speichere vor dem Schließen des Editors.");
    internal static readonly TutorialStep ScriptOrder = Drawing.Add(
        "Up and Down move the entry in the list. Start Entry still determines which script starts the drawing.",
        "Up und Down verschieben den Eintrag in der Liste. Start Entry bestimmt weiterhin, welches Skript die Zeichnung beginnt.");

    internal static readonly TutorialSection Debug = new("Debug   Log", Page.Debug);
    internal static readonly TutorialStep DebugMode = Debug.Add(
        "Enable Debug Mode normally opens a test table. Next starts the demo. When the table is busy, the tour runs in preview mode. Skip ends the demo at any time.",
        "Enable Debug Mode öffnet normalerweise einen Testtisch. Weiter startet die Demo. Bei einem belegten Tisch läuft die Tour als Vorschau. Überspringen beendet die Demo jederzeit.");
    internal static readonly TutorialStep Fast = Debug.Add(
        "Fast Tests shortens command delays for quicker test rounds. Leave it off to check the normal pace of your messages.",
        "Fast Tests verkürzt die Wartezeiten für schnelle Proberunden. Lass es aus, wenn du den normalen Ablauf deiner Nachrichten prüfen möchtest.");
    internal static readonly TutorialStep Bots = Debug.Add(
        "Auto Players lets test players choose actions on their turns. Leave it off to walk through one decision at a time.",
        "Auto Players lässt Testspieler selbst entscheiden, wenn sie am Zug sind. Schalte es aus, um jede Entscheidung einzeln zu prüfen.");

    internal static readonly TutorialStep PopoutLog = Debug.Add(
        "Popout Log shows the same log in a separate window. The tour opens it for you after the dice settings.",
        "Popout Log zeigt dasselbe Protokoll in einem eigenen Fenster. Die Tour öffnet es nach den Würfeleinstellungen für dich.");
    internal static readonly TutorialStep ClearLog = Debug.Add(
        "Clear Log clears this plugin log in both views. The adjacent button opens the separate Dalamud log.",
        "Clear Log leert dieses Pluginprotokoll in beiden Ansichten. Die benachbarte Taste öffnet das separate Dalamud Protokoll.");
    internal static readonly TutorialStep Verbose = Debug.Add(
        "Verbose shows diagnostic entries alongside chat. Turn it off to focus on chat messages.",
        "Verbose blendet Diagnoseeinträge neben den Chatnachrichten ein. Schalte es aus, um nur den Chat zu sehen.");
    internal static readonly TutorialStep FullDebug = Debug.Add(
        "Full Debug requires Verbose. It shows the processing steps between command input in blue and output in yellow.",
        "Full Debug setzt Verbose voraus. Es zeigt die einzelnen Schritte zwischen der blauen Befehlseingabe und der gelben Ausgabe.");
    internal static readonly TutorialStep CopyLog = Debug.Add(
        "Click a log line to copy just that entry. Copy All copies the visible lines in chronological order. Review names and chat before sharing.",
        "Klicke zum Kopieren auf eine einzelne Zeile. Copy All kopiert alle sichtbaren Zeilen in zeitlicher Reihenfolge. Prüfe vor der Weitergabe Namen und Chat.");

    internal static readonly TutorialStep Generate = Debug.Add(
        "Generate new Players fills the test group to seven seats. The first two start active. This tour uses separate examples that never join your real group.",
        "Generate new Players füllt die Testgruppe auf sieben Plätze auf. Die ersten beiden sind aktiv. Die Beispiele der Tour bleiben von deiner echten Gruppe getrennt.");
    internal static readonly TutorialStep Dice = Debug.Add(
        "Enter rolls separated by commas to repeat the same hand in tests. Reset returns to the start of the sequence. The tour leaves your sequence untouched.",
        "Trenne Würfe mit Kommas, um eine Hand im Test zu wiederholen. Reset springt zum Anfang der Folge. Die Tour behält deine Folge bei.");

    internal static readonly TutorialStep LogWindow = Debug.Add(
        "The floating log shares the filters and entries with Debug. Watch the tutorial line as you try the test seats. Next takes you to Main.",
        "Das separate Protokoll teilt Filter und Einträge mit Debug. Beobachte die Beispielzeile beim Ausprobieren der Plätze. Weiter führt zu Main.");

    internal static readonly TutorialStep TestPlayers = Debug.Add(
        "These are seven temporary test players on Main. The first two are active. The others are waiting. You can try the controls in this example without starting a round.",
        "Hier siehst du sieben vorübergehende Testspieler auf Main. Die ersten beiden sind aktiv, die anderen warten. Probiere die Tasten im Beispiel ohne Rundenstart aus.");
    internal static readonly TutorialStep TestJoin = Debug.Add(
        "Click J in the third row to add or remove a player. Check the change in the floating log. The example never sends anything to chat.",
        "Klicke in der dritten Zeile unter J, um einen Spieler aufzunehmen oder zu entfernen. Beobachte das separate Protokoll. Das Beispiel sendet nichts in den Chat.");
    internal static readonly TutorialStep TestReady = Debug.Add(
        "Try R to mark a player as ready or P to pause them. The log shows your last change.",
        "Probiere R für die Bereitschaft oder P zum Pausieren aus. Das Protokoll zeigt die letzte Änderung.");
    internal static readonly TutorialStep TestBalance = Debug.Add(
        "Bank shows the available credit. Try changing Bet beside it. The stake is capped at this balance. Next returns to Debug to close the test.",
        "Bank zeigt das Guthaben. Ändere daneben unter Bet den Einsatz zur Probe. Das Guthaben begrenzt den Einsatz. Weiter führt zurück zu Debug, um den Test zu beenden.");

    internal static readonly TutorialStep DebugOff = Debug.Add(
        "To end a normal test, clear Enable Debug Mode. This normally clears the test table. Next removes the tutorial players and switches off the mode started by this tour.",
        "Entferne für einen normalen Test den Haken bei Enable Debug Mode. Das leert normalerweise den Testtisch. Weiter entfernt die Beispiele und schaltet den von der Tour gestarteten Modus aus.");
    internal static readonly TutorialStep DebugDone = Debug.Add(
        "The demonstration has ended. The tutorial closed the log if it opened it. A debug mode or log that was already open stays as you found it.",
        "Die Demo ist beendet. Die Tour hat das von ihr geöffnete Protokoll geschlossen. Ein vorher aktiver Debugmodus oder ein schon geöffnetes Protokoll bleibt erhalten.");

    private static readonly TutorialSection Variables = new("Session Variables", Page.Debug);
    internal static readonly TutorialStep Values = Variables.Add(
        "View current session values here. The Copy buttons put a reference to a variable on the clipboard for use in messages.",
        "Hier siehst du die Werte der aktuellen Sitzung. Die Copy Tasten kopieren einen Verweis auf die Variable für deine Nachrichten.");
    internal static readonly TutorialStep PopVariables = Variables.Add(
        "Pop out keeps the variables visible in a separate window while you work on another page.",
        "Pop out zeigt die Variablen in einem eigenen Fenster, während du auf einer anderen Seite arbeitest.");
    private static readonly TutorialSection Reference = new("Variables   Reference", Page.Debug);
    internal static readonly TutorialStep PopReference = Reference.Add(
        "Popout keeps this reference beside your editor when you switch pages.",
        "Popout hält die Übersicht neben dem Editor offen, wenn du die Seite wechselst.");
    internal static readonly TutorialStep Tokens = Reference.Add(
        "These placeholders insert values such as the target name or cards. Copy the one you need into a command or message.",
        "Diese Platzhalter setzen Werte wie Zielname oder Karten ein. Kopiere den gewünschten Platzhalter in einen Befehl oder eine Nachricht.");
    private static readonly TutorialSection Thanks = new("Thanks to", Page.Thanks);
    internal static readonly TutorialStep Testers = Thanks.Add(
        "This page lists the people who helped test the plugin and find bugs.",
        "Hier findest du die Personen, die das Plugin getestet und bei der Fehlersuche geholfen haben.");
    internal static readonly TutorialStep Supporters = Thanks.Add(
        "This section thanks the people who support development. The link below opens the support page in your browser.",
        "Dieser Bereich dankt den Unterstützern der Entwicklung. Der Link darunter öffnet die Seite im Browser.");

    // Follow the navigation bar, including the nested tabs on Stats and Debug.
    private static readonly TutorialSection[] AllSections =
    [
        Main,
        General, Betting, Finder, Rules, Automation, NearbySettings, Time, Theme, SystemSettings, Visual,
#if DEBUG
        TestSettings,
#endif
        Presets, Timers,
        Messages, CustomMessages, Commands, OwnButtons, Regex, CustomRegex,
        Stats, NormalLog, DebugLog, History, UserStats,
        Drawing, Debug, Variables, Reference, Thanks
    ];

    private static readonly TutorialSection[] WithoutNearby = System.Array.FindAll(AllSections, section => section != NearbySettings);
    internal static TutorialSection[] FullTour => Plugin.Instance?.Configuration?.NearbyFeatureEnabled == true
        ? AllSections : WithoutNearby;
}
