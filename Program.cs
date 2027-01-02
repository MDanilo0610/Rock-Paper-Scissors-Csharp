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
    ShowMatchStatus(match, message);

    MakePlayerChoose(player1);

    Console.Clear();
    ShowMatchStatus(match, message);

    MakePlayerChoose(player2);

    var winner = game.PlayRound();

    if (winner == null)
        message = "It's a draw!";
    else
    {
        var loser = winner == match.Player1 ? match.Player2 : match.Player1;
        message = $"{winner.Name} chose {winner.Choice} and {loser.Name} chose {loser.Choice}. {winner.Name} won!";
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

void ShowMatchStatus(Match match, string message)
{
    Console.WriteLine($@"{message}
{"Name",-20}{"Wins",-20}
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

    public Player? PlayRound()
    {
        var winner = WhoBeats(Match.Player1, Match.Player2);
        SetWinner(winner);
        return winner;
    }

    private void SetWinner(Player? player)
    {
        if (player == null)
            Match.Draws++;
        else
            player.WonMatches++;
    }

    private Player? WhoBeats(Player player1, Player player2)
    {
        if (player1.Choice == player2.Choice) return null;

        if ((player1.Choice, player2.Choice) == (PlayerChoice.Rock, PlayerChoice.Scissors)) return player1;
        if ((player1.Choice, player2.Choice) == (PlayerChoice.Scissors, PlayerChoice.Paper)) return player1;
        if ((player1.Choice, player2.Choice) == (PlayerChoice.Paper, PlayerChoice.Rock)) return player1;

        return player2;
    }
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
}

public enum PlayerChoice
{
    Rock,
    Paper,
    Scissors
}
