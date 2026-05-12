namespace GameApplication.Models
{
    public class GameRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int Level { get; set; }
        public string TargetWord { get; set; } = String.Empty;
        public int AttemptsUsed { get; set; }
        public bool GuessedCorrectly { get; set; } = false;
        public int Score { get; set; }
        public int PlayedAt { get; set; }
        public GameRecord(int userId, int level, string targetWord, int attemptsUsed, bool guessedCorrectly, int score)
        {
            UserId = userId;
            Level = level;
            TargetWord = targetWord;
            AttemptsUsed = attemptsUsed;
            GuessedCorrectly = guessedCorrectly;
            Score = score;
        }

        // Recommended: Add an empty constructor for ADO.NET / Frameworks
        public GameRecord() { }
    }
}