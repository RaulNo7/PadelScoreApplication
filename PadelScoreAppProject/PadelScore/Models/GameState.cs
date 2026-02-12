namespace PadelScore.Models;

public class GameState
{
    public int PointsA { get; set; }
    public int PointsB { get; set; }
    public bool IsDeuce { get; set; }
    public Team? Advantage { get; set; }
    public int DeuceCount { get; set; }
    public bool IsTiebreak { get; set; }
    public int TiebreakPointsA { get; set; }
    public int TiebreakPointsB { get; set; }

    public GameState Clone()
    {
        return new GameState
        {
            PointsA = PointsA,
            PointsB = PointsB,
            IsDeuce = IsDeuce,
            Advantage = Advantage,
            DeuceCount = DeuceCount,
            IsTiebreak = IsTiebreak,
            TiebreakPointsA = TiebreakPointsA,
            TiebreakPointsB = TiebreakPointsB
        };
    }
}
