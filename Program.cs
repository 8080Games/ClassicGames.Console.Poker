using ClassicGames.Console;
using ClassicGames.Engine;
using ClassicGames.Games;

namespace ClassicGames.Console.Poker;

class Program
{
    static void Main(string[] args)
    {
        var runner = new PokerRunner();
        runner.Run();
    }
}

class PokerRunner : ConsoleGameRunner
{
    protected override GameEngine CreateGame()
    {
        return PokerGame.CreateGame();
    }
}
