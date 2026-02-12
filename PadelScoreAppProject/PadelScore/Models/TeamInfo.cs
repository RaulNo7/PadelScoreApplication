namespace PadelScore.Models;

public class TeamInfo
{
    public PlayerInfo Player1 { get; set; } = new();
    public PlayerInfo Player2 { get; set; } = new();

    public string DisplayName => $"{Player1.Name} / {Player2.Name}";

    public TeamInfo() { }

    public TeamInfo(PlayerInfo player1, PlayerInfo player2)
    {
        Player1 = player1;
        Player2 = player2;
    }
}
