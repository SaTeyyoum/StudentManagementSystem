using System;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    /// <summary>
    /// Main entry point for the Student Management System application
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Currently authenticated user (accessible throughout the application)
        /// </summary>
        public static Models.User? CurrentUser { get; set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Enable visual styles for modern UI appearance
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Set high DPI awareness for better display on high-resolution screens
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Show login form first
            using (var loginForm = new LoginForm())
            {
                DialogResult result = loginForm.ShowDialog();

                // If login successful, show main form
                if (result == DialogResult.OK && loginForm.AuthenticatedUser != null)
                {
                    // Store the authenticated user
                    CurrentUser = loginForm.AuthenticatedUser;

                    // Run the main application form
                    Application.Run(new MainForm());
                }
                else
                {
                    // User cancelled login or authentication failed
                    // Application will exit
                }
            }
        }
    }
}