using StudentManagementSystem.BLL;
using StudentManagementSystem.Models;
using System;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    /// <summary>
    /// Login form for user authentication
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly UserBLL _userBLL;
        private int _loginAttempts = 0;
        private const int MaxLoginAttempts = 5;

        public User AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            _userBLL = new UserBLL();

            // Set focus to username field
            this.Load += (s, e) => txtUsername.Focus();

            // Allow Enter key to submit
            txtUsername.KeyPress += TextBox_KeyPress;
            txtPassword.KeyPress += TextBox_KeyPress;
        }

        /// <summary>
        /// Handles Enter key press to submit login
        /// </summary>
        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.Handled = true;
            }
        }

        /// <summary>
        /// Login button click event - Authenticates user
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Check if maximum login attempts exceeded
            if (_loginAttempts >= MaxLoginAttempts)
            {
                MessageBox.Show("Too many failed login attempts. The application will now close.",
                    "Login Locked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // Get credentials
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Disable login button to prevent multiple clicks
            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";
            this.Cursor = Cursors.WaitCursor;

            try
            {
                // Attempt login
                User user = _userBLL.Login(username, password, out string message);

                if (user != null)
                {
                    // Login successful
                    AuthenticatedUser = user;

                    MessageBox.Show(message, "Login Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Set dialog result and close
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Login failed
                    _loginAttempts++;
                    int remainingAttempts = MaxLoginAttempts - _loginAttempts;

                    string errorMessage = message;
                    if (remainingAttempts > 0)
                    {
                        errorMessage += $"\n\nRemaining attempts: {remainingAttempts}";
                    }

                    MessageBox.Show(errorMessage, "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // Clear password field
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during login:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Re-enable login button
                btnLogin.Enabled = true;
                btnLogin.Text = "LOGIN";
                this.Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Show/Hide password checkbox event
        /// </summary>
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0'; // Show password
            }
            else
            {
                txtPassword.PasswordChar = '●'; // Hide password
            }
        }
    }
}