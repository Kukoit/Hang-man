using System;
using System.Collections.Generic;
using System.Linq;

class HangmanGame
{
    static void Main()
    {
        const int MAX_ATTEMPTS = 10; 

        // List of words to choose from
        List<string> words = new List<string>
        {
            "camel", 
            "cat",
            "chicken",
            
        };

        // Select a random word
        Random random = new Random();
        string randomWord = words[random.Next(words.Count)];

        // Initialize game state
        char[] guessedWord = new char[randomWord.Length];
        for (int i = 0; i < guessedWord.Length; i++)
        {
            guessedWord[i] = '_';
        }
               
        int attempts = MAX_ATTEMPTS;
        bool wordGuessed = false;

        Console.WriteLine("=== WORD GUESSING GAME ===");
        Console.WriteLine($"The word has {randomWord.Length} letters.");
        Console.WriteLine($"You have {MAX_ATTEMPTS} attempts to guess the word.\n");

        // Main  loop

        while (attempts > 0 && !wordGuessed) 
        {
            
            // Display current state
            Console.WriteLine($"\nAttempt {attempts}/{MAX_ATTEMPTS}");
            Console.WriteLine($"Word: {string.Join(" ", guessedWord)}");
           
            // Get player input
            Console.Write("\nGuess a letter: ");
            string input = Console.ReadLine();
                      
            char letter = input[0];

            // Check if letter is in the word

            bool letterFound = randomWord.Contains(letter);

            if (letterFound)
            {
                for (int i = 0; i < randomWord.Length; i++)
                {
                    if (randomWord[i] == letter)
                    {
                        guessedWord[i] = letter;
                    }
                }
                Console.WriteLine($"Great! '{letter}' is in the word!");
                Console.WriteLine($"Word: {string.Join(" ", guessedWord)}");
            }
            else
            {
                Console.WriteLine($"Sorry! '{letter}' is not in the word.");
                attempts--; 
            }

            // Check if word is completely guessed
            if (string.Join("", guessedWord) == randomWord)
            {
                wordGuessed = true;
                break;
            }
        }

        // Display final result
        Console.Clear();
        Console.WriteLine("\n=== GAME OVER ===");
        if (wordGuessed)
        {
            Console.WriteLine($"Congratulations! You guessed the word: {randomWord}");
            Console.WriteLine($"You completed it in {MAX_ATTEMPTS - attempts} attempts!");
        }
        else
        {
            Console.WriteLine($"Game Over! You ran out of attempts.");
            Console.WriteLine($"The word was: {randomWord}");
        }
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}