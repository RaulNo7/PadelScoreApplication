using PadelScore.Models;

namespace PadelScore.Engine;

public static class ServeRotationService
{
    public static ServeState InitializeServe(
        Team firstServingTeam, PlayerInfo firstServer,
        TeamInfo teamA, TeamInfo teamB)
    {
        var state = new ServeState
        {
            ServingTeam = firstServingTeam,
            ServingPlayer = firstServer
        };

        // Set next servers: the other player on each team
        if (firstServingTeam == Team.A)
        {
            state.TeamANextServer = firstServer.Id == teamA.Player1.Id ? teamA.Player2 : teamA.Player1;
            state.TeamBNextServer = teamB.Player1;
        }
        else
        {
            state.TeamBNextServer = firstServer.Id == teamB.Player1.Id ? teamB.Player2 : teamB.Player1;
            state.TeamANextServer = teamA.Player1;
        }

        return state;
    }

    public static ServeState RotateServe(
        ServeState current, TeamInfo teamA, TeamInfo teamB,
        bool isNewSet, bool isTiebreak)
    {
        var next = current.Clone();
        next.IsManualOverride = false;

        if (isNewSet)
        {
            // New set: the team that was receiving serves first
            return SwitchServingTeam(next, teamA, teamB);
        }

        // Regular game: alternate serving team
        return SwitchServingTeam(next, teamA, teamB);
    }

    public static ServeState RotateTiebreakServe(
        ServeState current, int totalTiebreakPoints,
        TeamInfo teamA, TeamInfo teamB)
    {
        if (!TiebreakRules.ShouldSwitchServeInTiebreak(totalTiebreakPoints))
            return current;

        var next = current.Clone();
        next.IsManualOverride = false;
        return SwitchServingTeam(next, teamA, teamB);
    }

    public static ServeState OverrideServer(ServeState current, Team team, PlayerInfo player,
        TeamInfo teamA, TeamInfo teamB)
    {
        var next = current.Clone();
        next.ServingTeam = team;
        next.ServingPlayer = player;
        next.IsManualOverride = true;

        // Update next server for the overridden team so rotation stays correct
        if (team == Team.A)
            next.TeamANextServer = GetOtherPlayer(player, teamA);
        else
            next.TeamBNextServer = GetOtherPlayer(player, teamB);

        return next;
    }

    private static ServeState SwitchServingTeam(ServeState state, TeamInfo teamA, TeamInfo teamB)
    {
        if (state.ServingTeam == Team.A)
        {
            // Switch to Team B: use their queued next server, then rotate for next time
            state.ServingTeam = Team.B;
            state.ServingPlayer = state.TeamBNextServer;
            state.TeamBNextServer = GetOtherPlayer(state.TeamBNextServer, teamB);
        }
        else
        {
            // Switch to Team A: use their queued next server, then rotate for next time
            state.ServingTeam = Team.A;
            state.ServingPlayer = state.TeamANextServer;
            state.TeamANextServer = GetOtherPlayer(state.TeamANextServer, teamA);
        }

        return state;
    }

    private static PlayerInfo GetOtherPlayer(PlayerInfo current, TeamInfo team)
    {
        return current.Id == team.Player1.Id ? team.Player2 : team.Player1;
    }
}
