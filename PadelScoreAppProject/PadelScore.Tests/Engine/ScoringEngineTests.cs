using FluentAssertions;
using PadelScore.Engine;
using PadelScore.Models;

namespace PadelScore.Tests.Engine;

public class ScoringEngineTests
{
    private static MatchState CreateTestMatch(DeuceMode mode = DeuceMode.Advantage, MatchFormat format = MatchFormat.ThreeSets)
    {
        return ScoringEngine.CreateMatch(
            new PlayerInfo("Carlos"), new PlayerInfo("Maria"),
            new PlayerInfo("Juan"), new PlayerInfo("Pedro"),
            new MatchSettings { DeuceMode = mode, SetsToWin = 2, MatchFormat = format },
            Team.A, new PlayerInfo("Carlos"));
    }

    private static MatchState ScorePoints(MatchState state, Team team, int count)
    {
        for (int i = 0; i < count; i++)
            state = ScoringEngine.ScorePoint(state, team);
        return state;
    }

    private static MatchState WinGame(MatchState state, Team team)
    {
        return ScorePoints(state, team, 4);
    }

    private static MatchState WinGames(MatchState state, Team team, int count)
    {
        for (int i = 0; i < count; i++)
            state = WinGame(state, team);
        return state;
    }

    // Test 1: Basic point progression
    [Fact]
    public void ScorePoint_FourPointsForTeamA_WinsGame()
    {
        var state = CreateTestMatch();
        state = ScorePoints(state, Team.A, 4);

        state.Sets[0].GamesA.Should().Be(1);
        state.Sets[0].GamesB.Should().Be(0);
    }

    // Test 2: Deuce activation
    [Fact]
    public void ScorePoint_BothAt40_EntersDeuce()
    {
        var state = CreateTestMatch();
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3);

        state.CurrentGame.IsDeuce.Should().BeTrue();
        state.CurrentGame.DeuceCount.Should().Be(1);
    }

    // Test 3: Advantage win
    [Fact]
    public void Advantage_ScoringTeamScoresTwiceFromDeuce_WinsGame()
    {
        var state = CreateTestMatch(DeuceMode.Advantage);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3);
        // Now at deuce, A scores for advantage, then A scores to win
        state = ScoringEngine.ScorePoint(state, Team.A); // Ad A
        state = ScoringEngine.ScorePoint(state, Team.A); // Game A

        state.Sets[0].GamesA.Should().Be(1);
    }

    // Test 4: Advantage back to deuce
    [Fact]
    public void Advantage_OtherTeamScoresOnAdvantage_BackToDeuce()
    {
        var state = CreateTestMatch(DeuceMode.Advantage);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3);
        state = ScoringEngine.ScorePoint(state, Team.A); // Ad A
        state = ScoringEngine.ScorePoint(state, Team.B); // Back to deuce

        state.CurrentGame.IsDeuce.Should().BeTrue();
        state.CurrentGame.Advantage.Should().BeNull();
        state.CurrentGame.DeuceCount.Should().Be(2);
    }

    // Test 5: Golden Point immediate win
    [Fact]
    public void GoldenPoint_FirstPointAtDeuce_WinsGame()
    {
        var state = CreateTestMatch(DeuceMode.GoldenPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3);
        state = ScoringEngine.ScorePoint(state, Team.A);

        state.Sets[0].GamesA.Should().Be(1);
    }

    // Test 6: Killer Point advantage on deuce 1
    [Fact]
    public void KillerPoint_FirstDeuce_PlaysAdvantage()
    {
        var state = CreateTestMatch(DeuceMode.KillerPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3);
        state = ScoringEngine.ScorePoint(state, Team.A);

        state.CurrentGame.Advantage.Should().Be(Team.A);
        state.Sets[0].GamesA.Should().Be(0); // Game not won yet
    }

    // Test 7: Killer Point decisive on deuce 2
    [Fact]
    public void KillerPoint_SecondDeuce_WinsImmediately()
    {
        var state = CreateTestMatch(DeuceMode.KillerPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3); // Deuce 1
        state = ScoringEngine.ScorePoint(state, Team.A); // Ad A
        state = ScoringEngine.ScorePoint(state, Team.B); // Deuce 2
        state = ScoringEngine.ScorePoint(state, Team.A); // KP! A wins

        state.Sets[0].GamesA.Should().Be(1);
    }

    // Test 8: Killer Point DeuceCount tracking
    [Fact]
    public void KillerPoint_DeuceCountTracking()
    {
        var state = CreateTestMatch(DeuceMode.KillerPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3);
        state = ScoringEngine.ScorePoint(state, Team.A); // Ad A
        state = ScoringEngine.ScorePoint(state, Team.B); // Deuce 2

        state.CurrentGame.DeuceCount.Should().Be(2);
        MatchRules.IsKillerPoint(state.CurrentGame, DeuceMode.KillerPoint).Should().BeTrue();
    }

    // Test 9: Star Point advantage on deuce 1
    [Fact]
    public void StarPoint_FirstDeuce_PlaysAdvantage()
    {
        var state = CreateTestMatch(DeuceMode.StarPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3);
        state = ScoringEngine.ScorePoint(state, Team.B);

        state.CurrentGame.Advantage.Should().Be(Team.B);
    }

    // Test 10: Star Point advantage on deuce 2
    [Fact]
    public void StarPoint_SecondDeuce_StillPlaysAdvantage()
    {
        var state = CreateTestMatch(DeuceMode.StarPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3); // Deuce 1
        state = ScoringEngine.ScorePoint(state, Team.A); // Ad A
        state = ScoringEngine.ScorePoint(state, Team.B); // Deuce 2
        state = ScoringEngine.ScorePoint(state, Team.B); // Ad B

        state.CurrentGame.Advantage.Should().Be(Team.B);
        state.Sets[0].GamesB.Should().Be(0); // Not won yet
    }

    // Test 11: Star Point decisive on deuce 3
    [Fact]
    public void StarPoint_ThirdDeuce_WinsImmediately()
    {
        var state = CreateTestMatch(DeuceMode.StarPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3); // Deuce 1
        state = ScoringEngine.ScorePoint(state, Team.A); // Ad A
        state = ScoringEngine.ScorePoint(state, Team.B); // Deuce 2
        state = ScoringEngine.ScorePoint(state, Team.B); // Ad B
        state = ScoringEngine.ScorePoint(state, Team.A); // Deuce 3
        state = ScoringEngine.ScorePoint(state, Team.A); // SP! A wins

        state.Sets[0].GamesA.Should().Be(1);
    }

    // Test 12: Star Point DeuceCount tracking
    [Fact]
    public void StarPoint_DeuceCountReachesThree()
    {
        var state = CreateTestMatch(DeuceMode.StarPoint);
        state = ScorePoints(state, Team.A, 3);
        state = ScorePoints(state, Team.B, 3); // Deuce 1
        state = ScoringEngine.ScorePoint(state, Team.A); // Ad A
        state = ScoringEngine.ScorePoint(state, Team.B); // Deuce 2
        state = ScoringEngine.ScorePoint(state, Team.B); // Ad B
        state = ScoringEngine.ScorePoint(state, Team.A); // Deuce 3

        state.CurrentGame.DeuceCount.Should().Be(3);
        MatchRules.IsStarPoint(state.CurrentGame, DeuceMode.StarPoint).Should().BeTrue();
    }

    // Test 13: Set win at 6-4
    [Fact]
    public void SetWin_SixToFour()
    {
        var state = CreateTestMatch();
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 4);
        state = WinGame(state, Team.A);

        state.Sets[0].Winner.Should().Be(Team.A);
        state.Sets[0].GamesA.Should().Be(6);
        state.Sets[0].GamesB.Should().Be(4);
    }

    // Test 14: Tiebreak triggers at 6-6
    [Fact]
    public void Tiebreak_TriggersAtSixSix()
    {
        var state = CreateTestMatch();
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 5);
        state = WinGame(state, Team.A); // 6-5
        state = WinGame(state, Team.B); // 6-6

        state.CurrentGame.IsTiebreak.Should().BeTrue();
    }

    // Test 15: Tiebreak win 7-5
    [Fact]
    public void Tiebreak_WinSevenToFive()
    {
        var state = CreateTestMatch();
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 5);
        state = WinGame(state, Team.A);
        state = WinGame(state, Team.B); // 6-6 → tiebreak

        state = ScorePoints(state, Team.A, 5); // 5-0
        state = ScorePoints(state, Team.B, 5); // 5-5
        state = ScorePoints(state, Team.A, 2); // 7-5

        state.Sets[0].Winner.Should().Be(Team.A);
        state.Sets[0].GamesA.Should().Be(7);
    }

    // Test 16: Tiebreak extended past 6-6
    [Fact]
    public void Tiebreak_ExtendedWinByTwo()
    {
        var state = CreateTestMatch();
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 5);
        state = WinGame(state, Team.A);
        state = WinGame(state, Team.B); // tiebreak

        state = ScorePoints(state, Team.A, 6);
        state = ScorePoints(state, Team.B, 6); // 6-6 TB

        state.CurrentGame.IsTiebreak.Should().BeTrue();
        state.Sets[0].Winner.Should().BeNull(); // Not won yet

        state = ScoringEngine.ScorePoint(state, Team.A); // 7-6
        state.Sets[0].Winner.Should().BeNull(); // Must win by 2

        state = ScoringEngine.ScorePoint(state, Team.A); // 8-6
        state.Sets[0].Winner.Should().Be(Team.A);
    }

    // Test 17: Match win (2 sets)
    [Fact]
    public void MatchWin_TwoSets()
    {
        var state = CreateTestMatch();
        // Win set 1
        state = WinGames(state, Team.A, 6);
        // Win set 2
        state = WinGames(state, Team.A, 6);

        state.Status.Should().Be(MatchStatus.Completed);
        state.Winner.Should().Be(Team.A);
    }

    // Test 18: Undo basic point
    [Fact]
    public void Undo_BasicPoint_RevertsState()
    {
        var state = CreateTestMatch();
        var before = state.Clone();
        state = ScoringEngine.ScorePoint(state, Team.A);
        state = ScoringEngine.UndoLastPoint(state);

        state.CurrentGame.PointsA.Should().Be(0);
        state.CurrentGame.PointsB.Should().Be(0);
    }

    // Test 19: Undo across game boundary
    [Fact]
    public void Undo_AcrossGameBoundary_RevertsGameAndSet()
    {
        var state = CreateTestMatch();
        state = ScorePoints(state, Team.A, 4); // Win game → set 1-0
        state.Sets[0].GamesA.Should().Be(1);

        state = ScoringEngine.UndoLastPoint(state);
        state.Sets[0].GamesA.Should().Be(0);
        state.CurrentGame.PointsA.Should().Be(3); // Back to 40-0
    }

    // Test 20: Full 3-set match simulation
    [Fact]
    public void FullMatch_ThreeSets()
    {
        var state = CreateTestMatch();

        // Set 1: A wins 6-4
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 4);
        state = WinGame(state, Team.A);
        state.Sets[0].Winner.Should().Be(Team.A);

        // Set 2: B wins 6-3
        state = WinGames(state, Team.B, 5);
        state = WinGames(state, Team.A, 3);
        state = WinGame(state, Team.B);
        state.Sets[1].Winner.Should().Be(Team.B);

        // Set 3: A wins 6-2
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 2);
        state = WinGame(state, Team.A);

        state.Status.Should().Be(MatchStatus.Completed);
        state.Winner.Should().Be(Team.A);
        state.Sets.Count.Should().Be(3);
    }

    // Test 21: Tiebreak scores are persisted in SetState
    [Fact]
    public void TiebreakScores_PersistedInSetState()
    {
        var state = CreateTestMatch();
        // Get to 6-6 in set 1
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 5);
        state = WinGame(state, Team.A); // 6-5
        state = WinGame(state, Team.B); // 6-6 → tiebreak

        // Win tiebreak 7-3 (score B's points first so A doesn't win early)
        state = ScorePoints(state, Team.B, 3);
        state = ScorePoints(state, Team.A, 7);

        // Tiebreak won → set won → set should have tiebreak scores
        state.Sets[0].Winner.Should().Be(Team.A);
        state.Sets[0].GamesA.Should().Be(7);
        state.Sets[0].GamesB.Should().Be(6);
        state.Sets[0].TiebreakPointsA.Should().Be(7);
        state.Sets[0].TiebreakPointsB.Should().Be(3);
    }

    // Test 22: Maxi tiebreak - set 3 starts as tiebreak
    [Fact]
    public void MaxiTiebreak_Set3StartsAsTiebreak()
    {
        var state = CreateTestMatch(format: MatchFormat.Maxi);

        // Set 1: A wins 6-0
        state = WinGames(state, Team.A, 6);
        // Set 2: B wins 6-0
        state = WinGames(state, Team.B, 6);

        // Set 3 should start as a tiebreak
        state.CurrentSetIndex.Should().Be(2);
        state.CurrentGame.IsTiebreak.Should().BeTrue();
    }

    // Test 23: Maxi tiebreak - does not win at 7
    [Fact]
    public void MaxiTiebreak_DoesNotWinAtSeven()
    {
        var state = CreateTestMatch(format: MatchFormat.Maxi);
        state = WinGames(state, Team.A, 6);
        state = WinGames(state, Team.B, 6);

        // Score 7-0 in maxi tiebreak
        state = ScorePoints(state, Team.A, 7);

        // Should NOT be won yet (target is 10)
        state.Sets[2].Winner.Should().BeNull();
        state.Status.Should().Be(MatchStatus.InProgress);
    }

    // Test 24: Maxi tiebreak - wins at 10
    [Fact]
    public void MaxiTiebreak_WinsAtTen()
    {
        var state = CreateTestMatch(format: MatchFormat.Maxi);
        state = WinGames(state, Team.A, 6);
        state = WinGames(state, Team.B, 6);

        // Score 10-5 in maxi tiebreak (score B's points first so A doesn't win early)
        state = ScorePoints(state, Team.B, 5);
        state = ScorePoints(state, Team.A, 10);

        // Match should be completed
        state.Status.Should().Be(MatchStatus.Completed);
        state.Winner.Should().Be(Team.A);
        // Set 3 should show as 7-6
        state.Sets[2].GamesA.Should().Be(7);
        state.Sets[2].GamesB.Should().Be(6);
        state.Sets[2].TiebreakPointsA.Should().Be(10);
        state.Sets[2].TiebreakPointsB.Should().Be(5);
    }

    // Test 25: Maxi tiebreak - must win by 2
    [Fact]
    public void MaxiTiebreak_MustWinByTwo()
    {
        var state = CreateTestMatch(format: MatchFormat.Maxi);
        state = WinGames(state, Team.A, 6);
        state = WinGames(state, Team.B, 6);

        // Score 9-9
        state = ScorePoints(state, Team.A, 9);
        state = ScorePoints(state, Team.B, 9);

        state.Status.Should().Be(MatchStatus.InProgress);

        // 10-9 → still not won
        state = ScoringEngine.ScorePoint(state, Team.A);
        state.Status.Should().Be(MatchStatus.InProgress);

        // 10-10 → still going
        state = ScoringEngine.ScorePoint(state, Team.B);
        state.Status.Should().Be(MatchStatus.InProgress);

        // 11-10 → still not won
        state = ScoringEngine.ScorePoint(state, Team.A);
        state.Status.Should().Be(MatchStatus.InProgress);

        // 12-10 → won!
        state = ScoringEngine.ScorePoint(state, Team.A);
        state.Status.Should().Be(MatchStatus.Completed);
        state.Winner.Should().Be(Team.A);
    }

    // Test 26: Maxi mode sets 1 and 2 are normal
    [Fact]
    public void MaxiMode_SetsOneAndTwo_AreNormal()
    {
        var state = CreateTestMatch(format: MatchFormat.Maxi);

        // Set 1 plays normally with regular tiebreak at 6-6
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 5);
        state = WinGame(state, Team.A); // 6-5
        state = WinGame(state, Team.B); // 6-6 → normal tiebreak

        state.CurrentGame.IsTiebreak.Should().BeTrue();

        // Normal tiebreak wins at 7
        state = ScorePoints(state, Team.A, 7);

        state.Sets[0].Winner.Should().Be(Team.A);
        state.Sets[0].GamesA.Should().Be(7);
        state.Sets[0].GamesB.Should().Be(6);
    }

    // Test 27: FormatMatchSummary includes tiebreak scores
    [Fact]
    public void FormatMatchSummary_IncludesTiebreakScores()
    {
        var state = CreateTestMatch();
        // Set 1: tiebreak to 7-6(7-3)
        state = WinGames(state, Team.A, 5);
        state = WinGames(state, Team.B, 5);
        state = WinGame(state, Team.A);
        state = WinGame(state, Team.B); // 6-6 → tiebreak
        state = ScorePoints(state, Team.B, 3);
        state = ScorePoints(state, Team.A, 7);

        var summary = ScoringEngine.FormatMatchSummary(state);
        summary.Should().Contain("7-6(7-3)");
    }

    // Test 28: Undo works in maxi tiebreak
    [Fact]
    public void MaxiTiebreak_Undo_WorksCorrectly()
    {
        var state = CreateTestMatch(format: MatchFormat.Maxi);
        state = WinGames(state, Team.A, 6);
        state = WinGames(state, Team.B, 6);

        // Score some maxi tiebreak points
        state = ScorePoints(state, Team.A, 5);
        state = ScorePoints(state, Team.B, 3);

        // Undo
        state = ScoringEngine.UndoLastPoint(state);

        state.CurrentGame.TiebreakPointsA.Should().Be(5);
        state.CurrentGame.TiebreakPointsB.Should().Be(2);
    }

    // Test 29: Match point detection in maxi tiebreak
    [Fact]
    public void MaxiTiebreak_MatchPoint_Detected()
    {
        var state = CreateTestMatch(format: MatchFormat.Maxi);
        state = WinGames(state, Team.A, 6);
        state = WinGames(state, Team.B, 6);

        // Score 9-5 in maxi tiebreak → A is at match point
        state = ScorePoints(state, Team.A, 9);
        state = ScorePoints(state, Team.B, 5);

        MatchRules.IsMatchPoint(state).Should().BeTrue();
    }
}
