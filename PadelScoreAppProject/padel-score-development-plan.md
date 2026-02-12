# Padel Score App — Development Plan

**Version 3.4 | February 2026**
**Platform:** iOS & Android | **Framework:** .NET MAUI | **Dev OS:** Windows
**Reference:** Architecture Specification v3.4

---

## 1. Project Overview

A cross-platform padel scoring app for **live courtside use**, built with .NET MAUI on Windows. The app tracks real-time match scoring with named players (2 per team), four deuce resolution systems, serve rotation with manual override, and offline-first match history.

### Core Features (MVP)

- Real-time point, game, set, and match scoring with full padel rules
- 4 named players (2 per team) with display throughout the app
- 4 deuce modes: **Advantage**, **Golden Point**, **Killer Point**, **Star Point**
- Serve tracking with auto-rotation and manual correction
- Match history with SQLite persistence
- Undo functionality with full point history

### Deuce Modes at a Glance

| Mode | Behavior |
|------|----------|
| **Advantage** | Classic: win by 2 from deuce. Repeats indefinitely. |
| **Golden Point** | First point after deuce wins the game immediately. |
| **Killer Point** | 1 deuce with advantage, then golden point on deuce #2. |
| **Star Point** | 2 deuces with advantage, then golden point on deuce #3. |

---

## 2. Tech Stack

| Layer | Technology | Notes |
|-------|-----------|-------|
| Framework | .NET MAUI (.NET 10) | Single C# codebase for iOS + Android |
| Language | C# 13 | Pattern matching ideal for state machine |
| IDE | Visual Studio 2022 (Windows) | Full MAUI workload, Android emulator built-in |
| Architecture | MVVM + CommunityToolkit.Mvvm 8.4.0 | Source-generated ObservableProperty, RelayCommand |
| Storage | Preferences + SQLite (sqlite-net-pcl 1.9.172) | Offline-first. Preferences for settings, SQLite for history |
| SQLite Native | SQLitePCLRaw.bundle_green 2.1.11 | Native SQLite bindings |
| Navigation | MAUI Shell | Tabs + URI-based routing with ActiveMatchService for state transfer |
| Testing | xUnit 2.9.3 + FluentAssertions 8.8.0 | 46 tests: scoring engine, deuce resolver, tiebreak, serve rotation |
| Build (Android) | Visual Studio / `dotnet` CLI | Direct from Windows |
| Build (iOS) | Pair-to-Mac / Hot Restart / Cloud CI | See iOS build strategy below |

### iOS Build Strategy (Windows Development)

Apple requires macOS for iOS compilation. Options:

1. **Pair-to-Mac** — A Mac on the same network; VS connects via SSH. Best for daily dev.
2. **Hot Restart** — iPhone via USB to Windows PC. Debug builds only, no Mac needed.
3. **Cloud Build** — GitHub Actions with `macos-15` runners. Best for release builds.
4. **Mac in the Cloud** — Rent from MacStadium / AWS EC2 Mac.

**Recommended workflow:** Develop and test on Android first (runs entirely on Windows). Use Hot Restart for iPhone debug testing. Use GitHub Actions for iOS release builds.

### Multi-Target Build Strategy

The MAUI project uses **multi-targeting** to support both platform builds and unit testing:

- `net10.0` — Library target for xUnit test project reference (Engine + Models only)
- `net10.0-android` — Android app build
- `net10.0-ios` / `net10.0-maccatalyst` — Apple platform builds
- `net10.0-windows10.0.19041.0` — Windows build

MAUI-specific code (Views, ViewModels, Services, Platforms) is excluded from `net10.0` via `#if` preprocessor directives and `.csproj` conditions. This allows the test project to reference Engine and Models directly without MAUI dependencies.

---

## 3. Project Structure

```
PadelScoreAppProject/
├── PadelScore/                         # Main MAUI project
│   ├── App.xaml / App.xaml.cs          # Application entry point + converter registration
│   ├── AppShell.xaml                   # Shell navigation (tabs + routes)
│   ├── MauiProgram.cs                  # DI container setup
│   ├── Views/
│   │   ├── MatchSetupPage.xaml/.cs     # New match: player names, deuce mode, serve
│   │   ├── ScoreboardPage.xaml/.cs     # Live scoring screen
│   │   ├── MatchHistoryPage.xaml/.cs   # Past matches list
│   │   └── SettingsPage.xaml/.cs       # App settings
│   ├── ViewModels/
│   │   ├── MatchSetupViewModel.cs      # Setup logic + validation
│   │   ├── ScoreboardViewModel.cs      # Binds engine to UI, serve display
│   │   ├── HistoryViewModel.cs         # Match list + delete + view match
│   │   └── SettingsViewModel.cs        # Preferences + save command
│   ├── Models/                         # Data types (NO framework dependencies)
│   │   ├── MatchState.cs               # Root match state (includes OriginalServe tracking)
│   │   ├── GameState.cs                # Current game (points, deuce count)
│   │   ├── SetState.cs                 # Set score
│   │   ├── PlayerInfo.cs               # Player name + ID
│   │   ├── TeamInfo.cs                 # 2 players + team display name
│   │   ├── MatchSettings.cs            # Deuce mode, sets to win
│   │   ├── ServeState.cs               # Who serves, rotation tracking
│   │   ├── PointEvent.cs               # Scoring team + timestamp
│   │   ├── MatchRecord.cs              # SQLite table model for match persistence
│   │   └── Enums.cs                    # Team, DeuceMode, MatchStatus
│   ├── Engine/                         # Pure scoring logic (NO MAUI dependencies)
│   │   ├── ScoringEngine.cs            # State machine core
│   │   ├── MatchRules.cs               # Game/set/match win conditions
│   │   ├── TiebreakRules.cs            # Tiebreak-specific logic
│   │   ├── DeuceResolver.cs            # Advantage / Golden / Killer / Star Point
│   │   └── ServeRotationService.cs     # Serve tracking + manual override
│   ├── Services/
│   │   ├── MatchRepository.cs          # SQLite CRUD for matches (JSON serialized state)
│   │   ├── PreferencesService.cs       # App settings persistence (MAUI Preferences API)
│   │   └── ActiveMatchService.cs       # Singleton state transfer between pages
│   ├── Converters/
│   │   └── MatchSummaryConverter.cs    # MatchState → "6-4, 3-6" + InvertBoolConverter
│   ├── Controls/                       # Custom UI components (Phase 4)
│   ├── Resources/
│   └── Platforms/
│       └── Android/
│           └── AndroidManifest.xml    # VIBRATE, INTERNET, ACCESS_NETWORK_STATE permissions
├── PadelScore.Tests/                   # xUnit test project (46 tests, all passing)
│   ├── Engine/
│   │   ├── ScoringEngineTests.cs       # 20 tests: core point scoring + full match sim
│   │   ├── DeuceResolverTests.cs       # 9 tests: all 4 deuce modes
│   │   ├── TiebreakTests.cs            # 5 tests: tiebreak scoring + serve switch timing
│   │   └── ServeRotationTests.cs       # 7 tests: serve tracking + override
│   └── Integration/                    # Full match simulations (Phase 4)
├── PadelScore.slnx                     # .NET 10 solution file
└── padel-score-development-plan.md     # This file
```

---

## 4. Data Model

### 4.1 Enums

```csharp
public enum Team { A, B }
public enum DeuceMode { Advantage, GoldenPoint, KillerPoint, StarPoint }
public enum MatchStatus { Setup, InProgress, Completed }
```

### 4.2 PlayerInfo

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `Guid` | Unique player identifier |
| `Name` | `string` | Display name (e.g., "Carlos") |

### 4.3 TeamInfo

| Property | Type | Description |
|----------|------|-------------|
| `Player1` | `PlayerInfo` | First player |
| `Player2` | `PlayerInfo` | Second player |
| `DisplayName` | `string` (computed) | "Carlos / Maria" |

### 4.4 MatchState (Root)

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `Guid` | Unique match identifier |
| `TeamA` | `TeamInfo` | Team A with 2 named players |
| `TeamB` | `TeamInfo` | Team B with 2 named players |
| `Sets` | `List<SetState>` | Set states (max 3) |
| `CurrentSetIndex` | `int` | Active set index (0, 1, or 2) |
| `CurrentGame` | `GameState` | Active game |
| `ServeState` | `ServeState` | Current server, rotation tracking |
| `Status` | `MatchStatus` | Setup / InProgress / Completed |
| `Winner` | `Team?` | Winning team or null |
| `Settings` | `MatchSettings` | Deuce mode, sets to win |
| `PointHistory` | `List<PointEvent>` | Full history for undo |
| `OriginalServingTeam` | `Team` | First serving team (for undo replay) |
| `OriginalServingPlayer` | `PlayerInfo` | First server (for undo replay) |
| `CreatedAt` | `DateTime` | Creation timestamp |
| `CompletedAt` | `DateTime?` | Completion timestamp |

### 4.5 GameState

| Property | Type | Description |
|----------|------|-------------|
| `PointsA` | `int` | Raw points for Team A (0=0, 1=15, 2=30, 3=40, 4=game) |
| `PointsB` | `int` | Raw points for Team B |
| `IsDeuce` | `bool` | Currently at deuce |
| `Advantage` | `Team?` | Who has advantage |
| `DeuceCount` | `int` | Times deuce reached (drives Killer/Star Point) |
| `IsTiebreak` | `bool` | Is a tiebreak game |
| `TiebreakPointsA` | `int` | Tiebreak points Team A |
| `TiebreakPointsB` | `int` | Tiebreak points Team B |

### 4.6 ServeState

| Property | Type | Description |
|----------|------|-------------|
| `ServingTeam` | `Team` | Which team is serving |
| `ServingPlayer` | `PlayerInfo` | Which player is serving |
| `TeamANextServer` | `PlayerInfo` | Next Team A server (rotation) |
| `TeamBNextServer` | `PlayerInfo` | Next Team B server (rotation) |
| `IsManualOverride` | `bool` | True if user manually changed server |

### 4.7 MatchSettings

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `DeuceMode` | `DeuceMode` | `Advantage` | One of 4 deuce modes |
| `SetsToWin` | `int` | `2` | Sets to win (standard padel) |

### 4.8 PointEvent

| Property | Type | Description |
|----------|------|-------------|
| `ScoringTeam` | `Team` | Which team scored |
| `Timestamp` | `DateTime` | When the point was scored (UTC) |

### 4.9 MatchRecord (SQLite persistence)

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `string` (PK) | Match GUID as string |
| `TeamAPlayer1` | `string` | Team A player 1 name |
| `TeamAPlayer2` | `string` | Team A player 2 name |
| `TeamBPlayer1` | `string` | Team B player 1 name |
| `TeamBPlayer2` | `string` | Team B player 2 name |
| `SetScores` | `string` | Formatted set scores ("6-4, 3-6") |
| `DeuceMode` | `string` | Deuce mode name |
| `Winner` | `string` | Winning team or empty |
| `Status` | `string` | Match status |
| `MatchStateJson` | `string` | Full MatchState serialized as JSON |
| `CreatedAt` | `DateTime` | Creation timestamp |
| `CompletedAt` | `DateTime?` | Completion timestamp |

---

## 5. Scoring Engine Specification

The engine is a **pure state machine** — no side effects, no UI dependencies. Given a current state and a scoring event, it returns the next state deterministically.

### 5.1 State Machine Flow

```
ScorePoint(state, scoringTeam) → newState

 1. Push PointEvent to history stack
 2. Is it a tiebreak?
    └ YES → Apply tiebreak scoring (first to 7, win by 2)
    └ NO  → Proceed to step 3
 3. Apply point to current game:
    ├─ Score < 40 for both → increment points (0→15→30→40)
    ├─ Score reaches 40-40 → enter deuce, increment DeuceCount
    ├─ At deuce, check DeuceMode:
    │   ├─ GoldenPoint → scoring team WINS game
    │   ├─ KillerPoint + DeuceCount >= 2 → scoring team WINS game
    │   ├─ StarPoint + DeuceCount >= 3 → scoring team WINS game
    │   └─ Advantage / Killer (DC<2) / Star (DC<3) → set advantage
    ├─ Has advantage + scoring team has it → scoring team WINS game
    └─ Has advantage + other team scores → return to deuce, DeuceCount++
 4. Did scoring team win the game?
    └ NO  → Update game state, return
    └ YES → Increment set games, rotate serve, reset game
 5. Did scoring team win the set?
    ├─ NO, but 6-6 → Start tiebreak game
    ├─ NO → Start new game
    └─ YES → Record set winner
 6. Did scoring team win the match?
    └ NO  → Start new set
    └ YES → Status = Completed, record winner
```

### 5.2 Key Function Signatures

```csharp
// ScoringEngine.cs — Core entry point, pure function, no side effects
static MatchState ScorePoint(MatchState state, Team scoringTeam);
static MatchState UndoLastPoint(MatchState state);  // Replays history minus last event
static MatchState CreateMatch(PlayerInfo a1, PlayerInfo a2, PlayerInfo b1, PlayerInfo b2,
    MatchSettings settings, Team firstServingTeam, PlayerInfo firstServer);
static string FormatGameScore(GameState game);       // "15-30", "Deuce", "Ad A"
static string FormatMatchSummary(MatchState state);   // "6-4, 3-6, 7-5"
static string GetServerDisplay(ServeState serve);     // "Serving: Carlos (Team A)"

// DeuceResolver.cs — Handles all 4 modes
static DeuceResult ResolveDeucePoint(GameState game, Team scoringTeam, DeuceMode mode);

// TiebreakRules.cs — Tiebreak-specific logic
static (bool GameWon, Team? Winner, GameState UpdatedGame) ScoreTiebreakPoint(GameState game, Team scoringTeam);
static bool ShouldSwitchServeInTiebreak(int totalTiebreakPoints);

// ServeRotationService.cs — Serve tracking
static ServeState InitializeServe(Team firstServingTeam, PlayerInfo firstServer, TeamInfo teamA, TeamInfo teamB);
static ServeState RotateServe(ServeState current, TeamInfo teamA, TeamInfo teamB, bool isNewSet, bool isTiebreak);
static ServeState RotateTiebreakServe(ServeState current, int totalTiebreakPoints, TeamInfo teamA, TeamInfo teamB);
static ServeState OverrideServer(ServeState current, Team team, PlayerInfo player);

// MatchRules.cs — Win conditions and state queries
static (bool Won, Team? Winner) IsGameWon(GameState game, DeuceMode deuceMode);
static (bool Won, Team? Winner) IsSetWon(SetState set);
static (bool Won, Team? Winner) IsMatchWon(MatchState state);
static bool IsTiebreakNeeded(SetState set);
static bool IsMatchPoint(MatchState state);
static bool IsSetPoint(MatchState state);
static bool IsKillerPoint(GameState game, DeuceMode mode);   // true when DeuceCount >= 2
static bool IsStarPoint(GameState game, DeuceMode mode);     // true when DeuceCount >= 3
```

### 5.3 Serve Rotation Rules

1. Serve alternates between teams every game.
2. Within a team, players alternate service games (Player 1 → Player 2 → Player 1...).
3. Tiebreak: starting server plays 1 point, then each team serves 2 points in rotation.
4. New set: the team that received last in the previous set serves first.
5. Manual override: user can tap the serve indicator to correct the server at any time. Auto-rotation resumes after the current game.

---

## 6. Screen Specifications

### 6.1 Navigation Map

| Screen | Route | Access | Purpose |
|--------|-------|--------|---------|
| New Match | `//main/setup` | Tab 1 (Home) | Enter player names, deuce mode, first server |
| Match History | `//main/history` | Tab 2 | View past matches |
| Settings | `//main/settings` | Tab 3 | App preferences |
| Active Scoreboard | `match` (relative route) | Pushed from Setup | Live scoring |

**Navigation pattern:** Setup creates match → stores in `ActiveMatchService` singleton → navigates to `match` route → ScoreboardPage loads state from `ActiveMatchService` on `OnAppearing`. History can also navigate to scoreboard by loading a saved match into `ActiveMatchService`.

### 6.2 New Match (Setup) Screen

| Element | Behavior | Notes |
|---------|----------|-------|
| Team A — Player 1 Name | Text input, placeholder "Player 1" | Required. Auto-focus on load. |
| Team A — Player 2 Name | Text input, placeholder "Player 2" | Required. |
| Team B — Player 1 Name | Text input, placeholder "Player 3" | Required. |
| Team B — Player 2 Name | Text input, placeholder "Player 4" | Required. |
| Deuce Mode Selector | 4-option radio buttons, 2 per row | Row 1: Advantage / Golden Point. Row 2: Killer Point / Star Point. Loads saved preference on appear. |
| Who Serves First (Team) | Radio button (Team A / Team B) | Required. |
| First Server (Player) | 2-option radio within selected team | Player 1 / Player 2. |
| Start Match Button | Creates match, navigates to Scoreboard | Validates all 4 names filled. |

### 6.3 Active Scoreboard (Core Screen)

> **UX Principle:** This screen is used DURING live matches. The scorer stands courtside with one hand. All scoring uses large, full-width tap targets. Score readable from arm's length. Server always visible.

| Element | Position | Behavior |
|---------|----------|----------|
| Team A Panel | Left (5* proportion) | Tap to score for Team A. Shows both player names. Blue (#E8F4FD). |
| Team B Panel | Right (5* proportion) | Mirror of Team A. Red (#FDEDEC). |
| Current Game Score | Center (8* proportion), 29pt | "15-30", "Deuce", "Ad A". Sized to prevent line wrapping. |
| Set Scores Row | Above game score, 24pt, bold, green | Games per set via MatchSummaryConverter. |
| Tiebreak Score | Between set & game score, 14pt, parentheses | "(3-2)" shown only during tiebreaks. Hidden otherwise. |
| **Serve Indicator** | Full-width banner, always visible | Gold (#F1C40F) background, "Serving: Carlos (Team A)". Tappable for correction. |
| Serve Correction | Action sheet on tap | Lists all 4 players. Override current server. |
| Deuce Mode Badge | Top bar center | "ADV", "GP", "KP", or "SP". |
| Killer Point Alert | Red frame overlay | "KILLER POINT" when DeuceCount >= 2 in KP mode. |
| Star Point Alert | Purple frame overlay | "STAR POINT" when DeuceCount >= 3 in SP mode. |
| Match/Set Point Badge | Below game score | "MATCH POINT" / "SET POINT". |
| Undo Button | Top-left | Reverts last point. |
| End Match | Top-right | Force-end with navigation to history. |
| Victory Overlay | Full-screen overlay | Shows winner names + match summary + "Back to Home" button. |

### 6.4 Serve Indicator — Detailed Spec

| Feature | Specification |
|---------|--------------|
| Visual | Full-width banner, gold (#F1C40F) background, "Serving: [Player Name]" in bold. |
| Auto-rotation | Updates automatically after each game with next server's name. |
| Tiebreak | Updates every 2 points (after first point). |
| Manual Override | Tap banner → action sheet with all 4 players → select → server changes. |
| Visibility | NEVER hidden or scrolled off-screen. Fixed element. |

### 6.5 Match History Screen

| Element | Behavior |
|---------|----------|
| Match List | Sorted by most recent. Shows 4 player names, set scores, deuce mode, date. |
| Match Card | "Carlos / Maria  vs  Juan / Pedro" with score in a Frame card. Tap to view match on scoreboard. |
| Delete Button | Red circular "X" button on each card (right side). Replaces swipe-to-delete for better discoverability. |
| View Match | Tap match card → loads MatchState from JSON → navigates to scoreboard via ActiveMatchService. |
| Empty State | "No matches yet!" + Start Match CTA button. |

### 6.6 Settings Screen

| Setting | Type | Default |
|---------|------|---------|
| Default Deuce Mode | 4-option radio buttons (2 per row), loads saved state on appear | Advantage |
| Theme | Light / Dark / System radio, loads saved state on appear, applies `UserAppTheme` immediately | System |
| Haptic Feedback | Toggle switch (data-bound) | On |
| Confirm Undo on Critical Points | Toggle switch (data-bound) | On |
| **Save Settings** | Button | Explicit save with confirmation alert. Settings also auto-persist on each change. |

---

## 7. Test Plan

### 7.1 Scoring Engine Tests (20 tests — all passing)

| # | Test Case | Input | Expected |
|---|-----------|-------|----------|
| 1 | Basic point progression | Score 4 pts for Team A from 0-0 | Team A wins game, set 1-0 |
| 2 | Deuce activation | Score to 40-40 | IsDeuce=true, DeuceCount=1 |
| 3 | Advantage: win | Deuce, A scores, A scores | Team A wins game |
| 4 | Advantage: back to deuce | Deuce, A scores (Ad), B scores | Deuce, DeuceCount=2 |
| 5 | Golden Point: immediate win | GP mode, 40-40, A scores | Team A wins immediately |
| 6 | Killer Point: advantage on deuce 1 | KP mode, deuce #1, A scores | Advantage Team A |
| 7 | Killer Point: decisive on deuce 2 | KP mode, DeuceCount=2, A scores | Team A wins immediately |
| 8 | Killer Point: DeuceCount tracking | Deuce→Ad→Deuce (2 times) | DeuceCount=2, IsKillerPoint=true |
| 9 | Star Point: advantage on deuce 1 | SP mode, deuce #1, A scores | Advantage Team A |
| 10 | Star Point: advantage on deuce 2 | SP mode, deuce #2, B scores | Advantage Team B |
| 11 | Star Point: decisive on deuce 3 | SP mode, DeuceCount=3, A scores | Team A wins immediately |
| 12 | Star Point: DeuceCount tracking | Deuce→Ad→Deuce×3 | DeuceCount=3, IsStarPoint=true |
| 13 | Set win at 6-4 | A wins 6 games, B has 4 | Set winner = A |
| 14 | Tiebreak triggers at 6-6 | Both at 6 games | IsTiebreak=true |
| 15 | Tiebreak win 7-5 | A reaches 7, B has 5 | Set winner = A |
| 16 | Tiebreak extended 6-6 | TB at 6-6, A scores, B scores | Continues (win by 2) |
| 17 | Match win (2 sets) | A wins 2 sets | Status=Completed, Winner=A |
| 18 | Undo basic point | Score, then undo | State reverts |
| 19 | Undo across game boundary | Win game, then undo | Game reverts, set decrements |
| 20 | Full 3-set match simulation | Complete match with deuces | All states correct |

### 7.2 Deuce Resolver Tests (9 tests — all passing)

| # | Test Case | Expected |
|---|-----------|----------|
| 1 | Advantage: no advantage → sets advantage | Advantage = scoring team |
| 2 | Advantage: has advantage, same team scores → wins | GameWon |
| 3 | Advantage: has advantage, other team scores → back to deuce | DeuceCount++ |
| 4 | Golden Point: at deuce → wins immediately | GameWon |
| 5 | Killer Point: DeuceCount 1 → plays advantage | Continue |
| 6 | Killer Point: DeuceCount 2 → wins immediately | GameWon |
| 7 | Star Point: DeuceCount 1 → plays advantage | Continue |
| 8 | Star Point: DeuceCount 2 → plays advantage | Continue |
| 9 | Star Point: DeuceCount 3 → wins immediately | GameWon |

### 7.3 Tiebreak Tests (5 tests — all passing)

| # | Test Case | Expected |
|---|-----------|----------|
| 1 | Score tiebreak point increases points | TiebreakPointsA increments |
| 2 | First to 7 with 2-point lead wins | GameWon = true |
| 3 | 7-6 does not win | GameWon = false |
| 4 | 8-6 wins | GameWon = true |
| 5 | Serve switch timing (0,1,2,3,4,5 points) | Correct pattern: F,T,F,T,F,T |

### 7.4 Serve Rotation Tests (7 tests — all passing)

| # | Test Case | Expected |
|---|-----------|----------|
| 1 | Initial serve matches setup | ServingPlayer = selected from setup |
| 2 | Serve switches after game | Team B serves after Team A's game |
| 3 | Alternates within team | Carlos G1, Juan G2, Maria G3, Pedro G4, Carlos G5 |
| 4 | New set rotation | Receiving team from last game serves |
| 5 | Manual override works | ServingPlayer changes, IsManualOverride=true |
| 6 | Auto-rotation resumes after override | IsManualOverride=false next game |
| 7 | Player names display correctly | Shows player NAME, not "Team A" |

### 7.5 UI / Integration Tests (Phase 4)

| # | Test Case | Validates |
|---|-----------|-----------|
| 1 | Tap Team A panel scores point | Triggers ScorePoint(state, Team.A) |
| 2 | All 4 player name inputs on setup | Required, validation works |
| 3 | Deuce mode selector has 4 options | All 4 modes selectable |
| 4 | Serve indicator shows player name | "Serving: Carlos" not "Team A" |
| 5 | Serve indicator is tappable | Opens action sheet with 4 players |
| 6 | Killer Point badge at deuce 2 | Badge shown in KP mode |
| 7 | Star Point badge at deuce 3 | Badge shown in SP mode |
| 8 | Victory overlay shows player names | "Carlos / Maria WIN" |

---

## 8. Implementation Phases

### Phase 1: Foundation (Days 1–3) — COMPLETED

- [x] Install .NET MAUI workload (`dotnet workload install maui`)
- [x] Create MAUI solution (`PadelScore.slnx`) + xUnit test project
- [x] Set up folder structure (Section 3 of this plan)
- [x] Configure multi-target: `net10.0` (for tests) + platform targets (for app)
- [x] Define all Models: `PlayerInfo`, `TeamInfo`, `MatchState`, `GameState`, `SetState`, `ServeState`, `MatchSettings`, `PointEvent`, `MatchRecord`, enums
- [x] Configure DI in `MauiProgram.cs`: register engine, repositories, ViewModels, pages
- [x] Set up SQLite database and `MatchRepository`
- [x] Install NuGet packages: CommunityToolkit.Mvvm, sqlite-net-pcl, SQLitePCLRaw.bundle_green, FluentAssertions
- [x] Verify project builds on Android (`net10.0-android`)

**Exit Criteria:** Solution compiles. All models defined. DI wired. App runs on Android device. ✅

---

### Phase 2: Scoring Engine + Serve Rotation (Days 4–10) — COMPLETED

> **CRITICAL: This phase must be 100% complete and tested before any UI work.**

- [x] Implement `ScoringEngine.cs` — pure state machine (Section 5.1)
- [x] Implement `DeuceResolver.cs` with all 4 modes:
  - [x] Advantage (classic, win by 2 from deuce)
  - [x] Golden Point (immediate at deuce)
  - [x] Killer Point (1 deuce with advantage, golden on deuce #2)
  - [x] Star Point (2 deuces with advantage, golden on deuce #3)
- [x] Implement `TiebreakRules.cs` (first to 7, win by 2)
- [x] Implement `ServeRotationService.cs`:
  - [x] Auto-rotation between teams each game
  - [x] Player alternation within teams
  - [x] Tiebreak serve rotation (1 pt then every 2 pts)
  - [x] Manual override + resume
- [x] Implement `MatchRules.cs` — game/set/match win conditions, match/set point, killer/star point detection
- [x] Implement `UndoLastPoint` via history replay (uses `OriginalServingTeam`/`OriginalServingPlayer`)
- [x] Write and pass ALL 20 scoring engine tests (Section 7.1)
- [x] Write and pass ALL 9 deuce resolver tests (Section 7.2)
- [x] Write and pass ALL 5 tiebreak tests (Section 7.3)
- [x] Write and pass ALL 7 serve rotation tests (Section 7.4)

**Exit Criteria:** `dotnet test` passes all 46 tests. ✅

---

### Phase 3: UI Screens (Days 11–18) — COMPLETED

- [x] **MatchSetupPage** — 4 player name inputs, deuce mode radio buttons (2 per row: Advantage/Golden on row 1, Killer/Star on row 2), team/player serve selector, Start button with validation
- [x] **ScoreboardPage** — Full-screen with:
  - [x] Left/right tappable team panels (proportional 5*,8*,5* grid — team zones ~28% each, center ~44%) showing player names
  - [x] Game score display (29pt, compact to prevent line wrapping)
  - [x] Set scores row (24pt, bold, green, via MatchSummaryConverter)
  - [x] Tiebreak score display between set and game score (14pt, parentheses, visible only during tiebreaks)
  - [x] Serve indicator banner (gold, full-width, always visible, tappable)
  - [x] Serve correction via action sheet (all 4 players)
  - [x] Deuce mode badge ("ADV" / "GP" / "KP" / "SP")
  - [x] Killer Point alert (red frame)
  - [x] Star Point alert (purple frame)
  - [x] Match/Set Point labels
  - [x] Undo button + End Match button
  - [x] Victory overlay with winner names + match summary
- [x] **MatchHistoryPage** — Match list with all 4 player names, scores, visible delete button (red X), tap-to-view match on scoreboard, empty state
- [x] **SettingsPage** — Default deuce mode (2 per row), theme, haptics, undo confirmation toggles, Save button with confirmation, radio buttons load saved state on appear
- [x] **Shell Navigation** — Tab layout (`//main/setup`, `//main/history`, `//main/settings`) + detail route (`match`)
- [x] **ActiveMatchService** — Singleton for state transfer between Setup → Scoreboard (replaces QueryProperty)
- [x] **Converters** — MatchSummaryConverter, InvertBoolConverter (registered in App.xaml)
- [x] Wire ViewModels to engine + repository via DI

**Bug Fix — Scoring Crash (v3.2):** App crashed instantly when tapping Team A/B panels on Android. Root causes:
1. Missing `VIBRATE` permission in `AndroidManifest.xml` — `HapticFeedback.Default.Perform()` threw `SecurityException`.
2. No exception handling in async relay commands — unhandled exceptions crashed the app.
3. `UpdateDisplayProperties()` was called after `await _repository.SaveMatchAsync()`, risking thread-safety issues.

**Fixes applied:**
- Added `android.permission.VIBRATE` to AndroidManifest.xml
- Wrapped `HapticFeedback.Default.Perform()` in try-catch (non-essential, failures silently ignored)
- Added try-catch around all ViewModel commands (`ScorePoint`, `Undo`, `EndMatch`) — errors now show an alert dialog instead of crashing
- Moved `UpdateDisplayProperties()` before the async DB save to ensure UI updates run synchronously on the main thread

**UI Improvements (v3.3):**
1. **MatchSetupPage:** Deuce mode radio buttons split into 2 rows (Advantage/Golden on row 1, Killer/Star on row 2) for better fit on mobile screens.
2. **ScoreboardPage:** Center score column narrowed from 140px to 100px, giving team panels ~40% more tap area. Game score reduced from 48pt to 36pt to prevent line wrapping. Set score increased from 14pt to 20pt for readability.
3. **MatchHistoryPage:** Added visible red delete button (circular X) on each match card. Added tap-to-view: tapping a match card loads the MatchState from JSON via `MatchRepository.GetMatchStateAsync()` and navigates to the scoreboard via ActiveMatchService. Removed SwipeView (replaced by explicit button).
4. **SettingsPage:** Added "Save Settings" button with confirmation alert. Radio buttons now load their saved state from preferences on `OnAppearing` (previously always showed defaults). Deuce mode options split to 2 rows matching setup page.
5. **HistoryViewModel:** Now depends on `ActiveMatchService` (injected via DI). Added `ViewMatchCommand` to deserialize and navigate to saved matches.

**UI & Settings Improvements (v3.4):**
1. **ScoreboardPage layout:** Replaced `*,Auto,*` grid with proportional `5*,8*,5*` — team zones reduced ~25%, center column wider for scores. Removed fixed `WidthRequest` from center for responsive layout.
2. **Set score styling:** Increased from 20pt to 24pt, added bold + green (#27AE60) for visibility.
3. **Tiebreak score display:** New label between set score and game score showing "(3-2)" format during tiebreaks. Bound to `IsTiebreak` and `TiebreakScore` properties on ViewModel. Hidden when not in tiebreak.
4. **Game score font:** Reduced from 36pt to 29pt (20% reduction) to prevent line wrapping on smaller devices.
5. **Settings → Setup page sync:** Named deuce mode radio buttons on MatchSetupPage (`DeuceAdvantage`, `DeuceGoldenPoint`, etc.). Added `OnAppearing` to load saved preference from ViewModel (`_vm.SelectedDeuceMode`). Removed hardcoded `IsChecked="True"`.
6. **Theme application:** `SettingsViewModel.ApplyTheme()` static method maps "Light"/"Dark"/"System" to `AppTheme` enum and applies to `Application.Current.UserAppTheme`. Called on theme change and on app startup via `App` constructor (injected `PreferencesService`).
7. **App icon & branding:** Created custom padel racket SVG icon (white racket with perforated face + yellow ball on green #1B8A4E background). Renamed ApplicationTitle from "PadelScore" to "Padel Score". Updated icon and splash screen colors from purple (#512BD4) to green (#1B8A4E).

**Exit Criteria:** All 4 screens functional. Can play a full match from setup through scoring to history. Serve indicator works with manual override. App tested on physical Android device. ✅

---

### Phase 4: Polish + Live-Game UX (Days 19–24)

- [x] Haptic feedback on point scored (wired with VIBRATE permission + try-catch protection)
- [ ] Score change animations (number transitions)
- [x] Dark mode / system theme support (applied via `UserAppTheme` on settings change + app startup)
- [ ] Serve indicator always fixed/visible (never scrolled off-screen)
- [ ] Killer Point red pulsing badge animation
- [ ] Star Point purple pulsing badge animation
- [ ] Undo confirmation dialog on match/set-winning points
- [ ] Replace deprecated `Frame` with `Border` in ScoreboardPage XAML
- [ ] Extract reusable custom Controls (ScorePanel, ServeIndicator, DeuceModeBadge, PlayerNameDisplay)
- [ ] End-to-end test: complete 3-set match with all 4 deuce modes
- [ ] End-to-end test: serve tracking with manual overrides through full match

**Exit Criteria:** App feels polished for courtside use. One-thumb operation validated. All animations smooth. All 8 UI tests pass (Section 7.5).

---

### Phase 5: Build + Deploy (Days 25–30)

- [ ] Configure app bundle IDs (`com.yourname.padelscore`)
- [x] Build and test on physical Android device via USB
- [ ] Set up GitHub Actions workflow for iOS cloud build:
  ```yaml
  name: iOS Build
  on: push
  jobs:
    build-ios:
      runs-on: macos-15
      steps:
        - uses: actions/checkout@v4
        - uses: actions/setup-dotnet@v4
          with:
            dotnet-version: '10.0.x'
        - run: dotnet workload install maui
        - run: dotnet publish -f net10.0-ios -c Release
  ```
- [ ] Test on physical iPhone (Hot Restart for debug or cloud .ipa)
- [x] App icons + splash screen (custom padel racket SVG, green branding #1B8A4E)
- [ ] Submit to Google Play Console (.aab upload)
- [ ] Submit to Apple App Store (via Transporter or CI)

**Exit Criteria:** App published on both stores.

---

## 9. Development Setup Commands

```bash
# Create solution (.NET 10 uses .slnx format)
dotnet new maui -n PadelScore -o PadelScore
dotnet new xunit -n PadelScore.Tests -o PadelScore.Tests
dotnet new sln -n PadelScore
dotnet sln PadelScore.slnx add PadelScore/PadelScore.csproj
dotnet sln PadelScore.slnx add PadelScore.Tests/PadelScore.Tests.csproj

# Install packages (main project)
cd PadelScore
dotnet add package CommunityToolkit.Mvvm
dotnet add package sqlite-net-pcl
dotnet add package SQLitePCLRaw.bundle_green

# Install packages (test project)
cd ../PadelScore.Tests
dotnet add package FluentAssertions
dotnet add reference ../PadelScore/PadelScore.csproj

# Build for Android
dotnet build -f net10.0-android PadelScore/PadelScore.csproj

# Deploy to connected Android phone (USB debugging enabled)
dotnet build -t:Run -f net10.0-android PadelScore/PadelScore.csproj

# Build library target (for tests)
dotnet build -f net10.0 PadelScore/PadelScore.csproj

# Run tests (46 tests)
dotnet test PadelScore.Tests/PadelScore.Tests.csproj
```

---

## 10. User Flow: Complete Match

| Step | Action |
|------|--------|
| 1 | Open app → New Match screen (Tab 1) |
| 2 | Enter 4 player names: Team A ("Carlos", "Maria"), Team B ("Juan", "Pedro") |
| 3 | Select deuce mode (Advantage / Golden Point / Killer Point / Star Point) |
| 4 | Select serving team, then first server within that team |
| 5 | Tap "Start Match" → Scoreboard opens (pushed via Shell navigation) |
| 6 | Scoreboard: 0-0, serve indicator "Serving: Carlos (Team A)" |
| 7 | Tap team panel after each rally to score |
| 8 | If server is wrong, tap serve banner → action sheet with 4 players → select |
| 9 | Engine updates point → game → set → match. Serve auto-rotates each game. |
| 10 | At deuce: Killer Point badge (red) at DeuceCount 2, Star Point badge (purple) at DeuceCount 3 |
| 11 | Tap Undo to revert mistakes (confirmation on critical points — Phase 4) |
| 12 | Tiebreak at 6-6: serve rotates every 2 points |
| 13 | Team wins 2 sets → victory overlay with all player names + match summary |
| 14 | Match auto-saves to history. Tap "Back to Home" to return. |

---

## 11. Future Phases (Out of Scope)

| Version | Feature | Description |
|---------|---------|-------------|
| v2.0 | Player Profiles & Stats | Persistent player records, win/loss, per-player stats |
| v2.0 | Match History Search | Filter by player name, date, score, deuce mode |
| v3.0 | Tournament Mode | Brackets, round-robin, group stages |
| v3.0 | Live Score Sharing | Real-time spectator view via shareable link |
| v3.0 | Cloud Sync | Multi-device sync |
| v4.0 | Social Features | Player connections, invitations, leaderboards |

---

## 12. Key Architectural Decisions

1. **Engine-first development.** The scoring engine is a pure state machine with zero UI dependencies. It is built and fully tested before any screens exist. This prevents UI bugs from masking logic bugs.

2. **DeuceCount drives all hybrid modes.** A single `DeuceCount` integer per game, combined with a threshold per mode (Golden=1, Killer=2, Star=3, Advantage=infinity), handles all four deuce systems with one unified code path.

3. **Serve state is first-class.** For live courtside use, incorrect serve tracking destroys trust. `ServeState` is a dedicated model with auto-rotation and manual override, and the serve indicator is a prominent, always-visible, tappable UI element.

4. **Undo via history replay.** Every point is recorded as a `PointEvent`. Undo replays the history minus the last event through the engine, ensuring perfect state consistency. `OriginalServingTeam` and `OriginalServingPlayer` are stored in `MatchState` to enable correct replay from scratch.

5. **Offline-first.** SQLite + Preferences. No network required. Matches persist across app restarts via JSON-serialized `MatchState` in `MatchRecord`. No backend dependency for MVP.

6. **ActiveMatchService for navigation.** Complex object passing through MAUI Shell `QueryProperty` proved unreliable. A singleton `ActiveMatchService` holds the current match state, set by the setup page and read by the scoreboard page on `OnAppearing`. Simple, testable, no serialization issues.

7. **Multi-target csproj for testability.** The MAUI project includes `net10.0` as a target framework alongside platform targets. MAUI-specific code is excluded via `#if` directives and `.csproj` conditions. This allows the xUnit test project to reference Engine and Models directly without needing a separate class library.

8. **Defensive ViewModel commands.** All async relay commands (`ScorePoint`, `Undo`, `EndMatch`) are wrapped in try-catch blocks that display an error alert instead of crashing. Platform-optional features like `HapticFeedback` are independently protected. UI updates (`UpdateDisplayProperties`) always run synchronously before any async DB saves to guarantee main-thread execution.

9. **Settings flow: preferences → radio buttons.** MAUI radio buttons with `GroupName` don't support clean two-way data binding. Settings and setup pages use named radio buttons (e.g., `DeuceAdvantage`, `DeuceGoldenPoint`) with manual state loading in `OnAppearing`. Theme changes apply immediately via a static `ApplyTheme()` method that maps string values to `AppTheme` enum, called both on change and on app startup.

---

*Architecture Spec v3.4 — February 2026*
