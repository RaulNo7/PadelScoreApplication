using PadelScore.Models;

namespace PadelScore.Engine;

public static class TiebreakRules
{
    public static (bool GameWon, Team? Winner, GameState UpdatedGame) ScoreTiebreakPoint(
        GameState game, Team scoringTeam, int targetPoints = 7)
    {
        var updated = game.Clone();

        if (scoringTeam == Team.A)
            updated.TiebreakPointsA++;
        else
            updated.TiebreakPointsB++;

        int a = updated.TiebreakPointsA;
        int b = updated.TiebreakPointsB;

        // First to target, win by 2
        if (a >= targetPoints || b >= targetPoints)
        {
            int diff = a - b;
            if (diff >= 2)
                return (true, Team.A, updated);
            if (diff <= -2)
                return (true, Team.B, updated);
        }

        return (false, null, updated);
    }

    public static bool ShouldSwitchServeInTiebreak(int totalTiebreakPoints)
    {
        // First point: after 1 point, then every 2 points
        if (totalTiebreakPoints == 1) return true;
        if (totalTiebreakPoints > 1 && (totalTiebreakPoints - 1) % 2 == 0) return true;
        return false;
    }
}
