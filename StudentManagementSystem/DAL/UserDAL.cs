using MySql.Data.MySqlClient;
using StudentManagementSystem.Models;
using System;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for User authentication operations
    /// </summary>
    public class UserDAL
    {
        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        public User AuthenticateUser(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            User user = null;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Query to authenticate user
                    string query = @"SELECT id, username, password, full_name, role, is_active 
                                   FROM users 
                                   WHERE username = @username AND password = @password AND is_active = TRUE";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        // Use parameterized queries to prevent SQL injection
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User
                                {
                                    Id = reader.GetInt32("id"),
                                    Username = reader.GetString("username"),
                                    FullName = reader.GetString("full_name"),
                                    Role = reader.GetString("role"),
                                    IsActive = reader.GetBoolean("is_active")
                                };
                            }
                        }
                    }

                    // Update last login time if user found
                    if (user != null)
                    {
                        UpdateLastLogin(user.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Authentication error: {ex.Message}";
            }

            return user;
        }

        /// <summary>
        /// Updates the last login timestamp for a user
        /// </summary>
        private void UpdateLastLogin(int userId)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE users SET last_login = NOW() WHERE id = @userId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Silently fail - login timestamp is not critical
            }
        }

        /// <summary>
        /// Checks if a username exists in the database
        /// </summary>
        public bool UsernameExists(string username)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM users WHERE username = @username";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets user information by username
        /// </summary>
        public User GetUserByUsername(string username, out string errorMessage)
        {
            errorMessage = string.Empty;
            User user = null;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT id, username, full_name, role, is_active, created_at, last_login 
                                   FROM users 
                                   WHERE username = @username";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User
                                {
                                    Id = reader.GetInt32("id"),
                                    Username = reader.GetString("username"),
                                    FullName = reader.GetString("full_name"),
                                    Role = reader.GetString("role"),
                                    IsActive = reader.GetBoolean("is_active"),
                                    CreatedAt = reader.GetDateTime("created_at"),
                                    LastLogin = reader.IsDBNull(reader.GetOrdinal("last_login"))
                                        ? null
                                        : reader.GetDateTime("last_login")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error retrieving user: {ex.Message}";
            }

            return user;
        }

        /// <summary>
        /// Changes user password (for future enhancement)
        /// </summary>
        public bool ChangePassword(int userId, string oldPassword, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Verify old password first
                    string verifyQuery = "SELECT COUNT(*) FROM users WHERE id = @userId AND password = @oldPassword";
                    using (var verifyCmd = new MySqlCommand(verifyQuery, connection))
                    {
                        verifyCmd.Parameters.AddWithValue("@userId", userId);
                        verifyCmd.Parameters.AddWithValue("@oldPassword", oldPassword);

                        int count = Convert.ToInt32(verifyCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            errorMessage = "Current password is incorrect.";
                            return false;
                        }
                    }

                    // Update to new password
                    string updateQuery = "UPDATE users SET password = @newPassword WHERE id = @userId";
                    using (var updateCmd = new MySqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.AddWithValue("@userId", userId);
                        updateCmd.Parameters.AddWithValue("@newPassword", newPassword);

                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error changing password: {ex.Message}";
                return false;
            }
        }
    }
}