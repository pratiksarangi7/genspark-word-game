using GameApplication.Models;
using Npgsql;

namespace GameApplication.DAL
{
    public class UserRepository
    {
        NpgsqlConnection connection;
        public UserRepository()
        {
            connection = ConnectionHelper.GetConnection();
        }
        public User? CreateUser(User user)
        {
            try
            {
                connection.Open();
                string query = $"insert into users(username, passwordhash) values('{user.Username}', '{user.PasswordHash}')";
                var command = new NpgsqlCommand(query, connection);
                var result = command.ExecuteNonQuery();
                return user;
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

        public User? GetUser(string username)
        {
            try
            {
                connection.Open();
                Console.WriteLine("User name: ", username);
                string query = $"SELECT userid, username, passwordhash, createdat from users where username='{username}'";
                var command = new NpgsqlCommand(query, connection);
                var result = command.ExecuteReader();
                if (result.Read())
                {
                    User user = new(result.GetString(1), result.GetString(2)) { Id = result.GetInt32(0), CreatedAt = result.GetDateTime(3) };
                    return user;
                }
                else
                {
                    Console.WriteLine("User not found!");
                }
                return null;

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