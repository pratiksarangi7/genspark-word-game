using System.Linq.Expressions;
using GameApplication.Models;
using Npgsql;

namespace GameApplication.DAL
{
    public class GameRepository
    {
        NpgsqlConnection connection;
        public GameRepository()
        {
            connection = ConnectionHelper.GetConnection();
        }
        public GameRecord? createGameRecord(GameRecord g)
        {
            try
            {
                connection.Open();
                string query=$"insert into games(userId, level, targetword, attemptsUsed, wasguessedCorrectly, score) values ({g.UserId}, {g.Level}, '{g.TargetWord}', {g.AttemptsUsed}, {g.GuessedCorrectly}, {g.Score} )";
                var command=new NpgsqlCommand(query, connection);
                var result=command.ExecuteNonQuery();
                return g;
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