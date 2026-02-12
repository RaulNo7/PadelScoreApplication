using FluentAssertions;
using PadelScore.Engine;
using PadelScore.Models;

namespace PadelScore.Tests.Engine;

public class TiebreakTests
{
    [Fact]
    public void ScoreTiebreakPoint_IncreasesPoints()
    {
        var game = new GameState { IsTiebreak = true };
        var (_, _, updated) = TiebreakRules.ScoreTiebreakPoint(game, Team.A);

        updated.TiebreakPointsA.Should().Be(1);
        updated.TiebreakPointsB.Should().Be(0);
    }

    [Fact]
    public void ScoreTiebreakPoint_FirstToSeven_WinsWithTwoPointLead()
    {
        var game = new GameState { IsTiebreak = true, TiebreakPointsA = 6, TiebreakPointsB = 4 };
        var (won, winner, _) = TiebreakRules.ScoreTiebreakPoint(game, Team.A);

        won.Should().BeTrue();
        winner.Should().Be(Team.A);
    }

    [Fact]
    public void ScoreTiebreakPoint_SevenToSix_DoesNotWin()
    {
        var game = new GameState { IsTiebreak = true, TiebreakPointsA = 6, TiebreakPointsB = 6 };
        var (won, _, _) = TiebreakRules.ScoreTiebreakPoint(game, Team.A);

        won.Should().BeFalse();
    }

    [Fact]
    public void ScoreTiebreakPoint_EightToSix_Wins()
    {
        var game = new GameState { IsTiebreak = true, TiebreakPointsA = 7, TiebreakPointsB = 6 };
        var (won, winner, _) = TiebreakRules.ScoreTiebreakPoint(game, Team.A);

        won.Should().BeTrue();
        winner.Should().Be(Team.A);
    }

    [Fact]
    public void ScoreTiebreakPoint_MaxiTarget10_DoesNotWinAtSeven()
    {
        var game = new GameState { IsTiebreak = true, TiebreakPointsA = 6, TiebreakPointsB = 4 };
        var (won, _, _) = TiebreakRules.ScoreTiebreakPoint(game, Team.A, targetPoints: 10);

        won.Should().BeFalse();
    }

    [Fact]
    public void ScoreTiebreakPoint_MaxiTarget10_WinsAtTen()
    {
        var game = new GameState { IsTiebreak = true, TiebreakPointsA = 9, TiebreakPointsB = 7 };
        var (won, winner, _) = TiebreakRules.ScoreTiebreakPoint(game, Team.A, targetPoints: 10);

        won.Should().BeTrue();
        winner.Should().Be(Team.A);
    }

    [Fact]
    public void ScoreTiebreakPoint_MaxiTarget10_TenToNine_DoesNotWin()
    {
        var game = new GameState { IsTiebreak = true, TiebreakPointsA = 9, TiebreakPointsB = 9 };
        var (won, _, _) = TiebreakRules.ScoreTiebreakPoint(game, Team.A, targetPoints: 10);

        won.Should().BeFalse();
    }

    [Fact]
    public void ScoreTiebreakPoint_MaxiTarget10_ElevenToNine_Wins()
    {
        var game = new GameState { IsTiebreak = true, TiebreakPointsA = 10, TiebreakPointsB = 9 };
        var (won, winner, _) = TiebreakRules.ScoreTiebreakPoint(game, Team.A, targetPoints: 10);

        won.Should().BeTrue();
        winner.Should().Be(Team.A);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]   // After first point
    [InlineData(2, false)]
    [InlineData(3, true)]   // After 3rd point (1 + 2)
    [InlineData(4, false)]
    [InlineData(5, true)]   // After 5th point (1 + 2 + 2)
    public void ShouldSwitchServeInTiebreak_CorrectRotation(int totalPoints, bool expected)
    {
        TiebreakRules.ShouldSwitchServeInTiebreak(totalPoints).Should().Be(expected);
    }
}
