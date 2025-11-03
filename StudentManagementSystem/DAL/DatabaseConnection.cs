using MySql.Data.MySqlClient;
using System;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// Manages database connection configuration and provides connection instances
    /// </summary>
    public class DatabaseConnection
    {
        // Connection string - UPDATE THESE VALUES for your MySQL setup
        private static readonly string server = "localhost";
        private static readonly string database = "student_db";
        private static readonly string username = "root";
        private static readonly string password = "kimsour2012"; // Change this!
        private static readonly string port = "3306";

        /// <summary>
        /// Gets the MySQL connection string
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                return $"Server={server};Port={port};Database={database};Uid={username};Pwd={password};";
            }
        }

        /// <summary>
        /// Creates and returns a new MySQL connection
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        /// <summary>
        /// Tests the database connection
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}