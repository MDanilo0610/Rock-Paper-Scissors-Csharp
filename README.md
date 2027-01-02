# Rock, Paper, Scissors in C#!

Simple game made in C# with the intent of learning OOP and design. Challenge based on the book: *The C# Player's guide*

## How to run it

- Install the .NET 8 SDK or higher;
- Clone this repo in your machine;
- Run `dotnet run` on the project's folder terminal.

*If your .NET version is higher than 8, change the project's version to yours in the `RockPaperScissors.csproj`'s `<TargetFramework></TargetFramework>`*

## How this game works

The game is based on a `Match` system, using `RockPaperScissorsGame` to control its logic and state and a `Main()` method responsible for runing it, showing the game state and changing the `Player`'s `Choice`. 

## Flaws

Currently, `Match` isn't that necessary since the game doesn't save its state on a separate file, because I've limited myself only to what I learned up until page 194 of the previously mentioned book. And the original challenge was only diagraming what I thought it would be necessary to make this game, so ¯\\_(ツ)_/¯.

### Do I plan to change it?

Nah. It's a good project to look back to, as I did my best with my current resources.
