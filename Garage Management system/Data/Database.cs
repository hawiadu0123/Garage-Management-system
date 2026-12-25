
using MySql.Data.MySqlClient;
using MySqlConnector;

namespace GarageManagementSystem.Data
{
    public static class Database
    {
        private static string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=GarageDB;" +
            "User ID=root;" +
            "Password=;" +
            "SslMode=None;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
