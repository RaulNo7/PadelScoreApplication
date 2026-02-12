namespace PadelScore.Models;

public class MatchState
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public TeamInfo TeamA { get; set; } = new();
    public TeamInfo TeamB { get; set; } = new();
    public List<SetState> Sets { get; set; } = new();
    public int CurrentSetIndex { get; set; }
    public GameState CurrentGame { get; set; } = new();
    public ServeState ServeState { get; set; } = new();
    public MatchStatus Status { get; set; } = MatchStatus.Setup;
    public Team? Winner { get; set; }
    public MatchSettings Settings { get; set; } = new();
    public List<PointEvent> PointHistory { get; set; } = new();
    public Team OriginalServingTeam { get; set; }
    public PlayerInfo OriginalServingPlayer { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public SetState CurrentSet => Sets.Count > CurrentSetIndex ? Sets[CurrentSetIndex] : new SetState();

    public int SetsWonBy(Team team) =>
        Sets.Count(s => s.Winner == team);

    public MatchState Clone()
    {
        return new MatchState
        {
            Id = Id,
            TeamA = TeamA,
            TeamB = TeamB,
            Sets = Sets.Select(s => s.Clone()).ToList(),
            CurrentSetIndex = CurrentSetIndex,
            CurrentGame = CurrentGame.Clone(),
            ServeState = ServeState.Clone(),
            Status = Status,
            Winner = Winner,
            Settings = new MatchSettings
            {
                DeuceMode = Settings.DeuceMode,
                SetsToWin = Settings.SetsToWin,
                MatchFormat = Settings.MatchFormat
            },
            PointHistory = new List<PointEvent>(PointHistory),
            OriginalServingTeam = OriginalServingTeam,
            OriginalServingPlayer = OriginalServingPlayer,
            CreatedAt = CreatedAt,
            CompletedAt = CompletedAt
        };
    }
}
