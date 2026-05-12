using GameApplication.DAL;

namespace GameApplication.Services
{
    public class WordService
    {
        WordRepository wordRepository = new();

        public string getRandomWord(int level)
        {
            var words = wordRepository.GetWords().Where((word) => word.Level == level).ToList();
            int index = Random.Shared.Next(0, words.Count());
            return words[index].Text;
        }
    }
}