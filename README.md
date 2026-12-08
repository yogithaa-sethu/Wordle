# Wordle - C# Console Game

A C# console-based Wordle game where players try to guess a randomly selected word within five attempts.

## Features
- Four difficulty levels: 3, 4, 5, and 6-letter words.
- Randomly selected words from CSV word lists.
- Colour-coded feedback:
  - Green: Correct letter in the correct position.
  - Yellow: Correct letter in the wrong position.
  - Grey: Letter is not in the word.
- Hint system with hints based on word length.
- Option to quit a round and reveal the correct word.

## Technologies
- C#
- .NET 8
- CSV files

## How to Run

1. Clone or download this repository.
2. Open the project folder in a terminal.
3. Run:

   ```powershell
   dotnet run
   ```

4. Select a word length from the main menu and start guessing!

## Project Structure

- `Program.cs` - Main menu and game navigation.
- `3_letter.cs` - Three-letter word game.
- `4_letter.cs` - Four-letter word game.
- `5_letter.cs` - Five-letter word game.
- `6_letter.cs` - Six-letter word game.
- `WordLists/` - CSV files containing the word lists.
- `Wordle.csproj` - Project configuration.

## Future Improvements
- Add additional difficulty levels.
- Expand the word lists.
- Improve the user interface and gameplay experience.