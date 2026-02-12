namespace PadelScore.Models;

public class MatchSettings
{
    public DeuceMode DeuceMode { get; set; } = DeuceMode.Advantage;
    public int SetsToWin { get; set; } = 2;
    public MatchFormat MatchFormat { get; set; } = MatchFormat.ThreeSets;
}
