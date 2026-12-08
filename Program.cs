using System;
using System.Collections.Generic;
using System.ComponentModel;
using Wordle;

namespace Wordle
{
    class Program
    {
        static void Main(string[] args)

        {
            while (true)
            {

                Console.WriteLine("\nWelcome to Wordle! \nWhat letter word would you like to guess?  \n3. 3-letter word \n4. 4-letter word \n5. 5-letter word \n6. 6-letter word \n7. Exit");
                string userInput = Console.ReadLine();

                // 3 letter word
                if (userInput == "3")
                {
                    _3_letter.StartGame3();
                }
                // 4 leter word
                else if (userInput == "4")
                {
                    _4_letter.StartGame4();
                }
                // 5 lette word
                else if (userInput == "5")
                {
                    _5_letter.StartGame5();
                }
                // 6 letter word
                else if (userInput == "6")
                {
                    _6_letter.StartGame6();
                }
                // exit
                else if (userInput == "7")
                {
                    Console.WriteLine("\nBye!");
                    break;
                }
                else
                {
                    Console.WriteLine("\nInvalid Input. Try again");
                }
            }

        }
    }
}


       
       
