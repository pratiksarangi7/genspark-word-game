namespace GameApplication.Models
{
    public class Word
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Level { get; set; }
        public Word(int id, string text, int Level)
        {
            this.Id = id;
            this.Text = text;
            this.Level = Level;
        }
    }

}