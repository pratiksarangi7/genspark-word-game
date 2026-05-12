using System.ComponentModel.Design;
using GameApplication.Models;
using Npgsql;

namespace GameApplication.DAL
{
    public class WordRepository
    {
        NpgsqlConnection connection;
        public WordRepository()
        {
            connection = ConnectionHelper.GetConnection();
        }
        public List<Word> GetWords()
        {
            List<Word> words = [];
            try
            {
                connection.Open();
                string query = $"select * from words";
                NpgsqlCommand command = new(query, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Word w = new(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2));
                    words.Add(w);
                }
                return words;

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
            finally
            {
                connection.Close();
            }
        }
    }
}