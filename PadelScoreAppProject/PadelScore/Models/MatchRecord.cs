using SQLite;

namespace PadelScore.Models;

[Table("Matches")]
public class MatchRecord
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string TeamAPlayer1 { get; set; } = string.Empty;
    public string TeamAPlayer2 { get; set; } = string.Empty;
    public string TeamBPlayer1 { get; set; } = string.Empty;
    public string TeamBPlayer2 { get; set; } = string.Empty;
    public string SetScores { get; set; } = string.Empty;
    public string DeuceMode { get; set; } = string.Empty;
    public string Winner { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string MatchStateJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
