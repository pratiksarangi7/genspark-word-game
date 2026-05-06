namespace GameApplication.Providers
{
    internal class WordProvider
    {
        readonly int Level;
        static readonly List<string> WordsLvl1=["HARRY", "BARRY", "CARRY", "PIZZA"];
        // static readonly List<string> WordsLvl1=["PLANT"];
        static readonly List<string> WordsLvl2 = ["ABCDE", "BCEFG", "GHIKL", "KLMNO", "JONNY", "BOBBY", "MANGO", "APPLE", "DRAGO", "MICSK", "RCBRR"];

        public WordProvider(int level)
        {
            this.Level=level;
        }

        public string RandomWordProvider()
        {
            List<string> words;
            if (this.Level == 1) words=WordsLvl1;
            else words=WordsLvl2;
            int index = Random.Shared.Next(0, words.Count);
            return words[index];
        }
    }
}