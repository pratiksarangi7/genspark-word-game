using System.Text;

namespace GameApplication.Generators
{
    internal class FeedbackGenerator
    {
        public static string GetFeedback(string guess, string system)
        {
            // the dictionary stores the count of characters in the string the system has chosen
            Console.WriteLine($"Guess: {guess}, System: {system}");
            Dictionary<char, int> systemStringCharCnt = new();
            foreach (char c in system)
            {
                if (systemStringCharCnt.ContainsKey(c))
                    systemStringCharCnt[c]++;
                else
                    systemStringCharCnt[c] = 1;
            }
            char[] feedback = new char[5];
            // 1st pass: for correct position correct letter
            for (int i = 0; i < 5; i++)
            {
                if (guess[i] == system[i])
                {
                    feedback[i] = 'G';
                    systemStringCharCnt[system[i]]--;
                }
            }
            // 2nd pass: for other 2 cases
            for (int i = 0; i < 5; i++)
            {
                // Skip if we already marked it G
                if (feedback[i] == 'G') continue;

                // Check if the guessed letter is in the dictionary and still has remaining count
                if (systemStringCharCnt.ContainsKey(guess[i]) && systemStringCharCnt[guess[i]] > 0)
                {
                    feedback[i] = 'Y';
                    systemStringCharCnt[guess[i]]--;
                }
                else
                {
                    feedback[i] = 'X';
                }
            }
            Console.WriteLine(feedback);
            return new string(feedback);
        }
    }
}