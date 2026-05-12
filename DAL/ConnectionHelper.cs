using Npgsql;

namespace GameApplication.DAL
{
    public class ConnectionHelper
    {
        private static readonly string _connectionString =
            "Host=localhost;Port=5432;Database=gamedb;Username=postgres;Password=Pratik@Postgres";
        
        public static NpgsqlConnection GetConnection()
        {
            NpgsqlConnection connection=new(_connectionString);
            return connection;
        }
    }
}