/* My attempt at making a Rock, Paper and Scissors game through OOP with the contents that I learned with Csharp Player's Guide up until page 194.
 * It's inital challenge was just to plan how the game would work through classes, not actually make it.
 * But by making it I learned hella lot than I would just planning, whose was wrong at first thought.
*/

var player1 = CreatePlayer(1);
var player2 = CreatePlayer(2);

Match match = new(player1, player2);
RockPaperScissorsGame game = new(match);

string message = "";

while (true)
{
    Console.Clear();
    if (message != "") Console.WriteLine(message);
    ShowMatchStatus(match);

    MakePlayerChoose(player1);

    Console.Clear();
    if (message != "") Console.WriteLine(message);
    ShowMatchStatus(match);

    MakePlayerChoose(player2);

    if (player1.Choice == player2.Choice)
    {
        message = "It's a draw!";
        match.Draws++;
        continue;
    }

    if (player1.Beats(player2.Choice))
    {
        message = $"{player1.Name} chose {player1.Choice} and {player2.Name} chose {player2.Choice}, {player1.Name} wins!";
        player1.WonMatches++;
    }
    else
    {
        message = $"{player2.Name} chose {player2.Choice} and {player1.Name} chose {player1.Choice}, {player2.Name} wins!";
        player2.WonMatches++;
    }

}

void MakePlayerChoose(Player player)
{
    Console.Write($@"
{player.Name}, what do you choose?
1. Rock
2. Paper
3. Scissors
");
    var key = Console.ReadKey()!.KeyChar;
    int choice = key switch
    {
        '2' => 2,
        '3' => 3,
        _ => 1
    };

    player.Choice = (PlayerChoice)(choice - 1);
}

void ShowMatchStatus(Match match)
{
    Console.WriteLine($@"{"Name",-20}{"Wins",-20}
{match.Player1.Name,-20}{match.Player1.WonMatches}
{match.Player2.Name,-20}{match.Player2.WonMatches}

Draws: {match.Draws}");
}

Player CreatePlayer(int playerNumber)
{
    Console.Write($"Player {playerNumber}, what's your name? ");
    string name = Console.ReadLine()!;

    return new Player(name);
}

public class RockPaperScissorsGame
{
    public Match Match { get; }

    public RockPaperScissorsGame(Match match) => Match = match;

    // public RockPaperScissorsGame(int matchId) => Match = GetMatch(matchId);

    // private static GetMatch(int matchId) {}

    // public void StoreMatch()
    // {
    //     string matchLog = $"Macth {Match.Id} {Match.Player1.Name} {Match.Player1.WonMatches} {Match.Player2.Name} {Match.Player2.WonMatches} Draws {Match.Draws}";
    // }
}

public class Match
{
    public int Id { get; }
    public Player Player1 { get; }
    public Player Player2 { get; }
    public int Draws { get; set; }

    public Match(Player player1, Player player2) : this(0, player1, player2, 0) { }

    public Match(int id, Player player1, Player player2, int draws) => (Id, Player1, Player2, Draws) = (id, player1, player2, draws);
}

public class Player
{
    public string Name { get; } = "";
    public PlayerChoice Choice { get; set; }
    public int WonMatches { get; set; }

    public Player(string name) => Name = name;

    public bool Beats(PlayerChoice opponentChoice)
    {
        if ((Choice, opponentChoice) == (PlayerChoice.Rock, PlayerChoice.Scissors)) return true;
        if ((Choice, opponentChoice) == (PlayerChoice.Scissors, PlayerChoice.Paper)) return true;
        if ((Choice, opponentChoice) == (PlayerChoice.Paper, PlayerChoice.Rock)) return true;
        return false;
    }
}

public enum PlayerChoice
{
    Rock,
    Paper,
    Scissors
}
