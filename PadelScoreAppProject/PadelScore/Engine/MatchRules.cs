using PadelScore.Models;

namespace PadelScore.Engine;

/// <summary>
/// Static helpers for determining game, set, and match outcomes.
/// </summary>
public static class MatchRules
{
    /// <summary>
    /// Determines whether the current game has been won, considering the deuce mode.
    /// Regular game: first to reach point index 4 (game point after 40) with appropriate deuce handling.
    /// Tiebreak games are handled separately by TiebreakRules.
    /// </summary>
    public static (bool Won, Team? Winner) IsGameWon(GameState game, DeuceMode deuceMode)
    {
        if (game.IsTiebreak)
        {
            // Tiebreak: first to 7, win by 2
            if (game.TiebreakPointsA >= 7 || game.TiebreakPointsB >= 7)
            {
                int diff = game.TiebreakPointsA - game.TiebreakPointsB;
                if (diff >= 2) return (true, Team.A);
                if (diff <= -2) return (true, Team.B);
            }
            return (false, null);
        }

        // Regular game scoring: points stored as 0,1,2,3 mapping to 0,15,30,40
        // A point value of 4 means the player scored past 40

        // If in deuce state, the DeuceResolver handles win detection,
        // but we can also check the result here for consistency.
        if (game.IsDeuce)
        {
            // In deuce, a game is won only if advantage holder scores again.
            // The Advantage field being set + a subsequent point = win.
            // But since DeuceResolver manages state transitions, we check
            // if points have advanced past the deuce state.
            // After DeuceResolver resolves a win, it should set points to 4.
            if (game.PointsA >= 4) return (true, Team.A);
            if (game.PointsB >= 4) return (true, Team.B);
            return (false, null);
        }

        // Before deuce: standard progression 0->15->30->40->game
        // PointsA/B represent the point index: 0=0, 1=15, 2=30, 3=40, 4=game
        if (game.PointsA >= 4) return (true, Team.A);
        if (game.PointsB >= 4) return (true, Team.B);

        return (false, null);
    }

    /// <summary>
    /// Determines whether the current set has been won.
    /// Win conditions: reach 6 games with 2+ game lead, or reach 7 after tiebreak (7-6).
    /// </summary>
    public static (bool Won, Team? Winner) IsSetWon(SetState set)
    {
        int a = set.GamesA;
        int b = set.GamesB;

        // Win at 6+ with 2-game lead (e.g., 6-4, 6-3, 6-2, 6-1, 6-0)
        if (a >= 6 && a - b >= 2) return (true, Team.A);
        if (b >= 6 && b - a >= 2) return (true, Team.B);

        // Win at 7 after tiebreak (7-6)
        if (a == 7 && b == 6) return (true, Team.A);
        if (b == 7 && a == 6) return (true, Team.B);

        return (false, null);
    }

    /// <summary>
    /// Determines whether the match has been won (first to SetsToWin sets).
    /// </summary>
    public static (bool Won, Team? Winner) IsMatchWon(MatchState state)
    {
        int setsToWin = state.Settings.SetsToWin;
        int setsA = state.SetsWonBy(Team.A);
        int setsB = state.SetsWonBy(Team.B);

        if (setsA >= setsToWin) return (true, Team.A);
        if (setsB >= setsToWin) return (true, Team.B);

        return (false, null);
    }

    /// <summary>
    /// Returns true if the set score is 6-6, meaning a tiebreak is needed.
    /// </summary>
    public static bool IsTiebreakNeeded(SetState set)
    {
        return set.GamesA == 6 && set.GamesB == 6;
    }

    /// <summary>
    /// Returns true if the current set is a maxi tiebreak (3rd set in Maxi format).
    /// </summary>
    public static bool IsMaxiTiebreak(MatchState state)
    {
        return state.Settings.MatchFormat == MatchFormat.Maxi
            && state.CurrentSetIndex == 2;
    }

    /// <summary>
    /// Returns true if the serving/receiving team is one point away from winning the match.
    /// This is true when a team needs one more set to win AND is at set point in the current set,
    /// or is at game point in a set-deciding game.
    /// </summary>
    public static bool IsMatchPoint(MatchState state)
    {
        int setsToWin = state.Settings.SetsToWin;

        // Check if either team is one set away from winning
        bool teamAOneSetAway = state.SetsWonBy(Team.A) == setsToWin - 1;
        bool teamBOneSetAway = state.SetsWonBy(Team.B) == setsToWin - 1;

        if (!teamAOneSetAway && !teamBOneSetAway)
            return false;

        // If a team is one set away from winning, check if they are also at set point
        if (teamAOneSetAway && IsTeamAtSetPoint(state, Team.A))
            return true;
        if (teamBOneSetAway && IsTeamAtSetPoint(state, Team.B))
            return true;

        return false;
    }

    /// <summary>
    /// Returns true if either team is one game away from winning the current set
    /// AND is at game point in the current game.
    /// </summary>
    public static bool IsSetPoint(MatchState state)
    {
        return IsTeamAtSetPoint(state, Team.A) || IsTeamAtSetPoint(state, Team.B);
    }

    /// <summary>
    /// In KillerPoint mode, returns true when DeuceCount >= 2 (meaning the next deuce is sudden death).
    /// </summary>
    public static bool IsKillerPoint(GameState game, DeuceMode deuceMode)
    {
        if (deuceMode != DeuceMode.KillerPoint) return false;
        return game.IsDeuce && game.DeuceCount >= 2;
    }

    /// <summary>
    /// In StarPoint mode, returns true when DeuceCount >= 3 (meaning the next deuce is sudden death).
    /// </summary>
    public static bool IsStarPoint(GameState game, DeuceMode deuceMode)
    {
        if (deuceMode != DeuceMode.StarPoint) return false;
        return game.IsDeuce && game.DeuceCount >= 3;
    }

    #region Private helpers

    /// <summary>
    /// Checks whether the specified team is currently at set point:
    /// they would win the set if they win the current game, and they are at game point.
    /// </summary>
    private static bool IsTeamAtSetPoint(MatchState state, Team team)
    {
        var set = state.CurrentSet;
        int teamGames = team == Team.A ? set.GamesA : set.GamesB;
        int otherGames = team == Team.A ? set.GamesB : set.GamesA;

        bool wouldWinSet = false;

        // Maxi tiebreak: winning the tiebreak wins the set directly
        if (IsMaxiTiebreak(state))
        {
            wouldWinSet = true;
        }
        // Standard set win: at 5 games and opponent has 4 or fewer
        else if (teamGames >= 5 && teamGames - otherGames >= 1 && teamGames >= 5)
        {
            // If team has 5+ games and winning this game would give 6+ with a 2-game lead
            if (teamGames + 1 >= 6 && (teamGames + 1) - otherGames >= 2)
                wouldWinSet = true;
        }
        // Tiebreak win: at 6-6 in a tiebreak
        else if (state.CurrentGame.IsTiebreak && set.GamesA == 6 && set.GamesB == 6)
        {
            // In tiebreak, winning gives 7-6
            wouldWinSet = true;
        }

        if (!wouldWinSet) return false;

        // Now check if the team is at game point
        return IsTeamAtGamePoint(state, team);
    }

    /// <summary>
    /// Checks whether the specified team is at game point in the current game.
    /// </summary>
    private static bool IsTeamAtGamePoint(MatchState state, Team team)
    {
        var game = state.CurrentGame;

        if (game.IsTiebreak)
        {
            int teamPoints = team == Team.A ? game.TiebreakPointsA : game.TiebreakPointsB;
            int otherPoints = team == Team.A ? game.TiebreakPointsB : game.TiebreakPointsA;

            // At game point if at (target-1)+ and leading by 1+
            int target = IsMaxiTiebreak(state) ? 10 : 7;
            return teamPoints >= (target - 1) && teamPoints > otherPoints;
        }

        if (game.IsDeuce)
        {
            // In deuce, team is at game point if they have advantage
            return game.Advantage == team;
        }

        // Regular game: team at 40 (point index 3) while opponent has less than 3
        int tp = team == Team.A ? game.PointsA : game.PointsB;
        int op = team == Team.A ? game.PointsB : game.PointsA;

        return tp == 3 && op < 3;
    }

    #endregion
}
