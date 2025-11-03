using System;

namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Represents a user entity for authentication
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public User()
        {
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        public User(int id, string username, string fullName, string role, bool isActive)
        {
            Id = id;
            Username = username;
            FullName = fullName;
            Role = role;
            IsActive = isActive;
            Password = string.Empty;
            CreatedAt = DateTime.Now;
        }

        /// <summary>
        /// Checks if user is an administrator
        /// </summary>
        public bool IsAdmin => Role == "Admin";

        /// <summary>
        /// Override ToString for display purposes
        /// </summary>
        public override string ToString()
        {
            return $"{Username} ({Role})";
        }
    }
}