using System;
using MySqlConnector;

namespace Garage_Management_system.Data
{
    public static class Database
    {
        // Update Port or Password here if your XAMPP MySQL settings are different
        private static readonly string connectionString =
            "Server=localhost;Port=3306;Database=GarageDB;User ID=root;Password=;";

        /// <summary>
        /// Creates and returns a new MySqlConnection for GarageDB.
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        /// <summary>
        /// Tests whether the application can connect to GarageDB.
        /// </summary>
        public static bool TestConnection(out string message)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    message = "Successfully connected to GarageDB!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Database connection failed:\n" + ex.Message;
                return false;
            }
        }
    }
}