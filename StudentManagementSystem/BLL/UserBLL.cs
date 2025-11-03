using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System;

namespace StudentManagementSystem.BLL
{
    /// <summary>
    /// Business Logic Layer for User authentication and management
    /// </summary>
    public class UserBLL
    {
        private readonly UserDAL _userDAL;

        public UserBLL()
        {
            _userDAL = new UserDAL();
        }

        /// <summary>
        /// Validates and authenticates a user login
        /// </summary>
        public User Login(string username, string password, out string message)
        {
            message = string.Empty;

            // Validate input
            if (string.IsNullOrWhiteSpace(username))
            {
                message = "Username is required.";
                return null;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                message = "Password is required.";
                return null;
            }

            // Trim whitespace
            username = username.Trim();

            // Authenticate user
            User user = _userDAL.AuthenticateUser(username, password, out string errorMessage);

            if (user == null)
            {
                if (string.IsNullOrEmpty(errorMessage))
                {
                    message = "Invalid username or password.";
                }
                else
                {
                    message = errorMessage;
                }
                return null;
            }

            // Check if user account is active
            if (!user.IsActive)
            {
                message = "Your account has been deactivated. Please contact the administrator.";
                return null;
            }

            message = $"Welcome, {user.FullName}!";
            return user;
        }

        /// <summary>
        /// Validates username format
        /// </summary>
        private bool ValidateUsername(string username)
        {
            // Username must be 3-50 characters
            if (username.Length < 3 || username.Length > 50)
                return false;

            // Username can only contain letters, numbers, and underscores
            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c) && c != '_')
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Validates password strength
        /// </summary>
        private bool ValidatePassword(string password, out string validationMessage)
        {
            validationMessage = string.Empty;

            // Minimum length check
            if (password.Length < 6)
            {
                validationMessage = "Password must be at least 6 characters long.";
                return false;
            }

            // Maximum length check
            if (password.Length > 100)
            {
                validationMessage = "Password is too long (max 100 characters).";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Gets user information by username
        /// </summary>
        public User GetUserByUsername(string username, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                message = "Username is required.";
                return null;
            }

            return _userDAL.GetUserByUsername(username.Trim(), out message);
        }

        /// <summary>
        /// Changes user password with validation
        /// </summary>
        public bool ChangePassword(User user, string oldPassword, string newPassword, out string message)
        {
            message = string.Empty;

            // Validate inputs
            if (string.IsNullOrWhiteSpace(oldPassword))
            {
                message = "Current password is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                message = "New password is required.";
                return false;
            }

            // Validate new password strength
            if (!ValidatePassword(newPassword, out string validationMessage))
            {
                message = validationMessage;
                return false;
            }

            // Check if new password is same as old password
            if (oldPassword == newPassword)
            {
                message = "New password must be different from current password.";
                return false;
            }

            // Change password
            bool result = _userDAL.ChangePassword(user.Id, oldPassword, newPassword, out string errorMessage);

            if (result)
            {
                message = "Password changed successfully!";
            }
            else
            {
                message = errorMessage;
            }

            return result;
        }
    }
}