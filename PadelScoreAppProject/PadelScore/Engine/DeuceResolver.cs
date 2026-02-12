using PadelScore.Models;

namespace PadelScore.Engine;

public enum GameResult { Continue, GameWon }

public class DeuceResult
{
    public GameResult Result { get; set; }
    public Team? Winner { get; set; }
    public GameState UpdatedGame { get; set; } = new();
}

public static class DeuceResolver
{
    public static DeuceResult ResolveDeucePoint(GameState game, Team scoringTeam, DeuceMode mode)
    {
        var updated = game.Clone();

        return mode switch
        {
            DeuceMode.GoldenPoint => ResolveGoldenPoint(updated, scoringTeam),
            DeuceMode.KillerPoint => ResolveKillerPoint(updated, scoringTeam),
            DeuceMode.StarPoint => ResolveStarPoint(updated, scoringTeam),
            _ => ResolveAdvantage(updated, scoringTeam)
        };
    }

    private static DeuceResult ResolveGoldenPoint(GameState game, Team scoringTeam)
    {
        // At deuce, scoring team wins immediately
        SetGameWonPoints(game, scoringTeam);
        return new DeuceResult
        {
            Result = GameResult.GameWon,
            Winner = scoringTeam,
            UpdatedGame = game
        };
    }

    private static DeuceResult ResolveKillerPoint(GameState game, Team scoringTeam)
    {
        // DeuceCount < 2: play advantage mode; DeuceCount >= 2: golden point
        if (game.DeuceCount >= 2)
            return ResolveGoldenPoint(game, scoringTeam);

        return ResolveAdvantage(game, scoringTeam);
    }

    private static DeuceResult ResolveStarPoint(GameState game, Team scoringTeam)
    {
        // DeuceCount < 3: play advantage mode; DeuceCount >= 3: golden point
        if (game.DeuceCount >= 3)
            return ResolveGoldenPoint(game, scoringTeam);

        return ResolveAdvantage(game, scoringTeam);
    }

    private static DeuceResult ResolveAdvantage(GameState game, Team scoringTeam)
    {
        if (game.Advantage == null)
        {
            // No advantage yet — scoring team gains advantage
            game.Advantage = scoringTeam;
            return new DeuceResult
            {
                Result = GameResult.Continue,
                Winner = null,
                UpdatedGame = game
            };
        }

        if (game.Advantage == scoringTeam)
        {
            // Advantage holder scores — wins the game
            SetGameWonPoints(game, scoringTeam);
            return new DeuceResult
            {
                Result = GameResult.GameWon,
                Winner = scoringTeam,
                UpdatedGame = game
            };
        }

        // Other team scores — back to deuce
        game.Advantage = null;
        game.DeuceCount++;
        return new DeuceResult
        {
            Result = GameResult.Continue,
            Winner = null,
            UpdatedGame = game
        };
    }

    private static void SetGameWonPoints(GameState game, Team winner)
    {
        if (winner == Team.A)
            game.PointsA = 4;
        else
            game.PointsB = 4;

        game.IsDeuce = false;
        game.Advantage = null;
    }
}
