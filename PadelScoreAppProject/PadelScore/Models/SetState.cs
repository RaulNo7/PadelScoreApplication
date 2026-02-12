namespace PadelScore.Models;

public class SetState
{
    public int GamesA { get; set; }
    public int GamesB { get; set; }
    public Team? Winner { get; set; }

    public SetState Clone()
    {
        return new SetState
        {
            GamesA = GamesA,
            GamesB = GamesB,
            Winner = Winner
        };
    }
}
