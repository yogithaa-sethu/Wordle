using System;
using System.Collections.Generic;
using System.IO;

namespace Wordle
{
    internal class _6_letter
    {
        public static void StartGame6()
        {
            List<string> wordList = new List<string>();

            if (File.Exists("WordLists/Wordle6.csv"))
            {
                string[] lines = File.ReadAllLines("WordLists/Wordle6.csv");

                foreach (string line in lines)
                {
                    string word = line.ToUpper(); // Convert to uppercase (sequencing)
                    wordList.Add(word);
                }
            }
            else
            {
                Console.WriteLine("File not found.");
                return;
            }
            // Generate a random word from the csv

            Random rand = new Random();
            string targetWord = wordList[rand.Next(wordList.Count)];
            int tries = 5;
            int hintLimit = 4;
            Console.WriteLine("(Type Q to quit or H for a hint)");

            // max of 6 tries
            //iteration 
            while (tries > 0)
            {
                Console.Write("\nEnter your 6-letter guess: ");
                string userGuess = Console.ReadLine().ToUpper();
                // to quit the game
                // Selection
                if (userGuess == "Q")
                {
                    Console.WriteLine("\nThe word was:");
                    foreach (char letter in targetWord)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write(" " + letter + " ");
                        Console.ResetColor();
                    }
                    Console.WriteLine();

                    break;
                }
                // to get a hint
                if (userGuess == "H")
                {
                    if (hintLimit > 0)
                    {
                        Hint6(targetWord);
                        hintLimit--;
                    }
                    else
                    {
                        Console.WriteLine("No more hints available.");
                    }
                    continue;
                }

                if (userGuess.Length != 6)
                {
                    Console.WriteLine("Guess must be exactly 6 letters.");
                    continue;
                }

                WordleBox6(userGuess, targetWord);
                // if the user's guess matches the generated word
                if (userGuess == targetWord)
                {
                    Console.WriteLine("Correct! You guessed the word!");
                    return;
                }

                tries--;

                Console.WriteLine($"Tries remaining: {tries}");
                // when user is out of tries
                if (tries == 0)
                {
                    Console.WriteLine("\nOut of tries. The word was:");
                    foreach (char letter in targetWord)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write(" " + letter + " ");
                        Console.ResetColor();
                    }
                    Console.WriteLine();
                }
            }
        }

        public static void WordleBox6(string guess, string target)
        {
            for (int i = 0; i < guess.Length; i++)
            {
                // if one of the lettres matches a letter hwich the user guessed
                char letter = guess[i];
                // if the lettre is in the right position
                if (letter == target[i])
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                // if the letter is in the word
                else if (target.Contains(letter))
                {
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                // if the letter is not in the word
                else
                {
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.White;
                }

                Console.Write(" " + letter + " ");
                Console.ResetColor();
            }

            Console.WriteLine();
        }

        public static void Hint6(string targetWord)
        {
            // revealing one of the positions whcih the user asked for

            Console.Write("Which position do you want to reveal? (1-6): ");
            string pos = Console.ReadLine();//position input

            if (pos == "1")
            {
                char hintLetter = targetWord[0];
                Console.Write("Position 1 is letter: ");
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($" {hintLetter} ");
                Console.ResetColor();
                Console.WriteLine();
            }
            else if (pos == "2")
            {
                char hintLetter = targetWord[1];
                Console.Write("Position 2 is letter: ");
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($" {hintLetter} ");
                Console.ResetColor();
                Console.WriteLine();
            }
            else if (pos == "3")
            {
                char hintLetter = targetWord[2];
                Console.Write("Position 3 is letter: ");
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($" {hintLetter} ");
                Console.ResetColor();
                Console.WriteLine();
            }
            else if (pos == "4")
            {
                char hintLetter = targetWord[3];
                Console.Write("Position 4 is letter: ");
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($" {hintLetter} ");
                Console.ResetColor();
                Console.WriteLine();
            }
            else if (pos == "5")
            {
                char hintLetter = targetWord[4];
                Console.Write("Position 5 is letter: ");
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($" {hintLetter} ");
                Console.ResetColor();
                Console.WriteLine();
            }
            else if (pos == "6")
            {
                char hintLetter = targetWord[5];
                Console.Write("Position 6 is letter: ");
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($" {hintLetter} ");
                Console.ResetColor();
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Invalid position. Please enter a number between 1 and 6.");
            }
        }
    }
}
