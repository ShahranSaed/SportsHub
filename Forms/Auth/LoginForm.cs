using System;
using System.Drawing;
using System.Windows.Forms;
using SportsHub.Data;
using SportsHub.Helpers;
using SportsHub.Models;

namespace SportsHub.Forms.Auth
{
    /// <summary>Sign-in screen: authenticates a user and opens their role dashboard.</summary>
    public partial class LoginForm : Form
    {
        private bool passwordVisible = false;

        // Shared palette colours (same values as the Designer file).
        private readonly Color Dark = UiTheme.DarkHeader;
        private readonly Color Green = UiTheme.Accent;
        private readonly Color LightGreen = UiTheme.Mint;
        private readonly Color InputColor = UiTheme.AuthInput;

        public LoginForm()
        {
            InitializeComponent();

            // Keep the login panel inside the visible screen area
            int maxHeight = Screen.PrimaryScreen.WorkingArea.Height - 60;
            if (ClientSize.Height > maxHeight)
                ClientSize = new Size(ClientSize.Width, maxHeight);

            UiTheme.StyleCursor(btnLogin);
        }

        /// <summary>Shows a coloured status line below the login fields.</summary>
        private void ShowStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }

        // ---------- events ----------

        /// <summary>Enter submits the login form.</summary>
        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnLogin.Enabled)
            {
                e.SuppressKeyPress = true;
                btnLogin_Click(btnLogin, EventArgs.Empty);
            }
        }

        /// <summary>Toggles password visibility.</summary>
        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;
            txtPassword.UseSystemPasswordChar = !passwordVisible;
            btnShowPassword.Text = passwordVisible ? "HIDE" : "SHOW";
        }

        /// <summary>Opens Sign Up and pre-fills the new email on success.</summary>
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            using (SignUpForm signUp = new SignUpForm())
            {
                if (signUp.ShowDialog(this) == DialogResult.OK)
                {
                    txtEmail.Text = signUp.RegisteredEmail;
                    txtPassword.Clear();
                    ShowStatus("Account created. Please log in.", LightGreen);
                    txtPassword.Focus();
                }
            }
        }

        /// <summary>
        /// Verifies credentials via UserRepository and opens the dashboard
        /// returned by the polymorphic User.CreateDashboard() method.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (email.Length == 0 || password.Length == 0)
            {
                ShowStatus("Please enter your email and password.", UiTheme.StatusError);
                return;
            }

            btnLogin.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                ShowStatus("Checking your account...", LightGreen);
                Application.DoEvents();

                string message;
                User user = new UserRepository().Login(email, password, out message);

                if (user == null)
                {
                    ShowStatus(message, UiTheme.StatusError);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Session.CurrentUser = user;

                Form dashboard = user.CreateDashboard();
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.Show();
                Hide();
            }
            catch (Exception ex)
            {
                ShowStatus("Could not connect to the database.", UiTheme.StatusError);
                UiMessages.Error(ex, "Signing in", "Login Error");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLogin.Enabled = true;
            }
        }

        /// <summary>Dashboard closed (Logout): clear session and show Login again.</summary>
        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Clear();
            txtPassword.Clear();
            ShowStatus("You have been logged out.", LightGreen);
            Show();
            txtEmail.Focus();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }
    }
}
