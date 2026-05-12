namespace GameApplication.Models
{
    public class User
    {
        public User(string username, string passwordhash)
        {
            this.Username=username;
            this.PasswordHash=passwordhash;
        }

        public int Id { get; set; }
        public string Username { get; set; }=String.Empty;
        public string PasswordHash { get; set; }=String.Empty;
        public DateTime CreatedAt { get; set; }
    }
}