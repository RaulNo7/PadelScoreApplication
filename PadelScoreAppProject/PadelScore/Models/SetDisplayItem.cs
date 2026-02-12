namespace PadelScore.Models;

public class SetDisplayItem
{
    public string SetScore { get; set; } = string.Empty;
    public string TiebreakScore { get; set; } = string.Empty;
    public bool HasTiebreak { get; set; }
}
