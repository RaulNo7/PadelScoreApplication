using FluentAssertions;
using PadelScore.Engine;
using PadelScore.Models;

namespace PadelScore.Tests.Engine;

public class DeuceResolverTests
{
    private static GameState CreateDeuceGame(int deuceCount = 1, Team? advantage = null)
    {
        return new GameState
        {
            PointsA = 3,
            PointsB = 3,
            IsDeuce = true,
            DeuceCount = deuceCount,
            Advantage = advantage
        };
    }

    [Fact]
    public void Advantage_NoAdvantage_SetsAdvantage()
    {
        var game = CreateDeuceGame();
        var result = DeuceResolver.ResolveDeucePoint(game, Team.A, DeuceMode.Advantage);

        result.Result.Should().Be(GameResult.Continue);
        result.UpdatedGame.Advantage.Should().Be(Team.A);
    }

    [Fact]
    public void Advantage_HasAdvantage_SameTeamScores_WinsGame()
    {
        var game = CreateDeuceGame(advantage: Team.A);
        var result = DeuceResolver.ResolveDeucePoint(game, Team.A, DeuceMode.Advantage);

        result.Result.Should().Be(GameResult.GameWon);
        result.Winner.Should().Be(Team.A);
    }

    [Fact]
    public void Advantage_HasAdvantage_OtherTeamScores_BackToDeuce()
    {
        var game = CreateDeuceGame(advantage: Team.A);
        var result = DeuceResolver.ResolveDeucePoint(game, Team.B, DeuceMode.Advantage);

        result.Result.Should().Be(GameResult.Continue);
        result.UpdatedGame.Advantage.Should().BeNull();
        result.UpdatedGame.DeuceCount.Should().Be(2);
    }

    [Fact]
    public void GoldenPoint_AtDeuce_WinsImmediately()
    {
        var game = CreateDeuceGame();
        var result = DeuceResolver.ResolveDeucePoint(game, Team.B, DeuceMode.GoldenPoint);

        result.Result.Should().Be(GameResult.GameWon);
        result.Winner.Should().Be(Team.B);
    }

    [Fact]
    public void KillerPoint_DeuceCount1_PlaysAdvantage()
    {
        var game = CreateDeuceGame(deuceCount: 1);
        var result = DeuceResolver.ResolveDeucePoint(game, Team.A, DeuceMode.KillerPoint);

        result.Result.Should().Be(GameResult.Continue);
        result.UpdatedGame.Advantage.Should().Be(Team.A);
    }

    [Fact]
    public void KillerPoint_DeuceCount2_WinsImmediately()
    {
        var game = CreateDeuceGame(deuceCount: 2);
        var result = DeuceResolver.ResolveDeucePoint(game, Team.A, DeuceMode.KillerPoint);

        result.Result.Should().Be(GameResult.GameWon);
        result.Winner.Should().Be(Team.A);
    }

    [Fact]
    public void StarPoint_DeuceCount1_PlaysAdvantage()
    {
        var game = CreateDeuceGame(deuceCount: 1);
        var result = DeuceResolver.ResolveDeucePoint(game, Team.A, DeuceMode.StarPoint);

        result.Result.Should().Be(GameResult.Continue);
        result.UpdatedGame.Advantage.Should().Be(Team.A);
    }

    [Fact]
    public void StarPoint_DeuceCount2_PlaysAdvantage()
    {
        var game = CreateDeuceGame(deuceCount: 2);
        var result = DeuceResolver.ResolveDeucePoint(game, Team.A, DeuceMode.StarPoint);

        result.Result.Should().Be(GameResult.Continue);
        result.UpdatedGame.Advantage.Should().Be(Team.A);
    }

    [Fact]
    public void StarPoint_DeuceCount3_WinsImmediately()
    {
        var game = CreateDeuceGame(deuceCount: 3);
        var result = DeuceResolver.ResolveDeucePoint(game, Team.A, DeuceMode.StarPoint);

        result.Result.Should().Be(GameResult.GameWon);
        result.Winner.Should().Be(Team.A);
    }
}
