namespace PadelScore.Models;

public class PointEvent
{
    public Team ScoringTeam { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
