namespace review;

public class Player
{
    public string Name { get; private set; }
    public int Score { get; private set; }

    public Player(string name)
    {
        this.Name = name;
        this.Score = 0;
    }
}