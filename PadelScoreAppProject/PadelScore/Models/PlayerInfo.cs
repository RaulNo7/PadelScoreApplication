namespace PadelScore.Models;

public class PlayerInfo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    public PlayerInfo() { }

    public PlayerInfo(string name)
    {
        Name = name;
    }
}
