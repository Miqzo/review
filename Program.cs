namespace review;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to team creation!");

        List<Player> team = new List<Player>();

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Enter player name: ");
            string? playerName = Console.ReadLine();
            if (string.IsNullOrEmpty(playerName))
            {
                Console.WriteLine("Player name can't be empty, please try again.");
                i--; // Decrement to repeat this iteration
                continue;
            }
            else
            {
                Player player = new Player(playerName);
                team.Add(player);
                Console.WriteLine($"Player {player.Name} added to the team");
            }
        }

        Console.WriteLine("Your team:");
        foreach (var player in team)
        {
            Console.WriteLine($"- {player.Name}");
        }
    }
}
