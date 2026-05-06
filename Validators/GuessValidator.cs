using GameApplication.Exceptions;

namespace GameApplication.Validators
{
    internal class GuessValidator
    {
        public static void Validate(string guess)
        {
            // handles empty input: 
            if (string.IsNullOrWhiteSpace(guess))
                throw new InvalidGuessException("Input cannot be empty");
            // handles length case: < or > 5
            if (guess.Length != 5)
                throw new InvalidGuessException("Guess must be exactly 5 letters");
            // handles numbers/special character case
            if (!guess.All(char.IsLetter))
                throw new InvalidGuessException("Guess can only contain letters");
        }
    }
}