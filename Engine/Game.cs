using GameApplication.DAL;
using GameApplication.Exceptions;
using GameApplication.Generators;
using GameApplication.Models;
using GameApplication.Services;
using GameApplication.Validators;

namespace GameApplication.Engine
{
    internal class Game
    {
        static string GetAttemptBasedComments(int attempt)
        {
            switch (attempt)
            {
                case 1:
                    return "Genius!";
                case 2:
                    return "Excellent!";
                case 3:
                    return "Great Job!";
                case 4:
                    return "Good work!";
                case 5:
                    return "Nice try!";
                case 6:
                    return "That was close!";
            }
            return "";
        }
        public static void PlayGame(User user)
        {
            int attempts;
            // previous guesses are tracked using hash set
            HashSet<string> prevGuesses = [];

            // the while(true) enables the 'Replay' requirement
            bool guessed = false;
            GameService gameService = new();
            WordService wordService = new();
            while (true)
            {
                Console.WriteLine("Start!");
                Console.WriteLine("Enter level you want to play in 1/2:");
                string lvlStr = Console.ReadLine() ?? "";
                int lvl = Convert.ToInt16(lvlStr);
                attempts = 0;
                // the word provider will provide words based on selected level randomly.
                // string systemWord = new WordProvider(lvl).RandomWordProvider();
                string systemWord = wordService.getRandomWord(lvl);
                while (attempts < 6)
                {
                    attempts++;
                    Console.Write($"Enter your guess(5 letter word, attempt: {attempts}): ");
                    try
                    {
                        string userGuess = Console.ReadLine() ?? "";
                        userGuess = userGuess.ToUpper();
                        GuessValidator.Validate(userGuess);
                        // after validation, checking if the user has already made the same guess earlier: 
                        if (prevGuesses.Contains(userGuess))
                        {
                            attempts--;
                            Console.WriteLine("Duplicate attempt. Please try again");
                            continue;
                        }
                        // if the guess is fresh, we continue with the logic: 
                        prevGuesses.Add(userGuess);
                        string feedback = FeedbackGenerator.GetFeedback(userGuess, systemWord);
                        if (feedback == "GGGGG") Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Your guess: {userGuess}");
                        Console.WriteLine($"Feedback: {feedback}");
                        if (feedback == "GGGGG")
                        {
                            Console.WriteLine("Guessed correctly! ");
                            // score being printed here: 
                            Console.WriteLine($"Your score: {10 - attempts} ");
                            string comment = GetAttemptBasedComments(attempts);
                            Console.WriteLine($"User: {user.Id}, {user.Username}");
                            GameRecord gameRecord = new(user.Id, lvl, systemWord, attempts, true, 10 - attempts);
                            gameService.CreateGame(gameRecord);
                            Console.WriteLine(comment);
                            Console.ResetColor();
                            guessed = true;
                            break;
                        }
                    }
                    catch (InvalidGuessException e)
                    {
                        Console.WriteLine(e.Message);
                        attempts--;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Something went wrong, {e.Message}");
                        attempts--;
                    }
                }
                // print this only when user has consumed all attempts and couldn't get correct guess
                if (!guessed) Console.WriteLine("All attempts are over.");
                Console.Write("Press 1 to play again, any other key to exit: ");
                string userInp = Console.ReadLine() ?? "";
                if (userInp != "1") return;
            }

        }
    }
}
