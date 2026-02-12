namespace PadelScore.Models;

public class ServeState
{
    public Team ServingTeam { get; set; }
    public PlayerInfo ServingPlayer { get; set; } = new();
    public PlayerInfo TeamANextServer { get; set; } = new();
    public PlayerInfo TeamBNextServer { get; set; } = new();
    public bool IsManualOverride { get; set; }

    public ServeState Clone()
    {
        return new ServeState
        {
            ServingTeam = ServingTeam,
            ServingPlayer = ServingPlayer,
            TeamANextServer = TeamANextServer,
            TeamBNextServer = TeamBNextServer,
            IsManualOverride = IsManualOverride
        };
    }
}
