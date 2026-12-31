using System;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using SportsHub.Helpers;
using SportsHub.Services;

namespace SportsHub.Forms.SuperAdmin
{
    /// <summary>
    /// First-run setup screen that creates the single Super Admin account.
    /// After this succeeds, Program.cs opens LoginForm on every later run.
    /// </summary>
    public partial class AdminSetupForm : Form
    {
        private bool passwordVisible = false;

        private readonly Color LightGreen = UiTheme.Mint;

        public AdminSetupForm()
        {
            InitializeComponent();

            // Never make the form taller than the visible screen area
            int maxHeight = Screen.PrimaryScreen.WorkingArea.Height - 60;
            if (ClientSize.Height > maxHeight)
                ClientSize = new Size(ClientSize.Width, maxHeight);

            txtName.Focus();
        }

        // =========================================
        // ENTER KEY
        // =========================================

        private void AdminSetupForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnCreate.Enabled)
            {
                e.SuppressKeyPress = true;
                btnCreate_Click(btnCreate, EventArgs.Empty);
            }
        }

        // =========================================
        // SHOW / HIDE PASSWORD
        // =========================================

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;

            txtPassword.UseSystemPasswordChar = !passwordVisible;
            txtConfirmPassword.UseSystemPasswordChar = !passwordVisible;

            btnShowPassword.Text = passwordVisible ? "HIDE" : "SHOW";
        }

        // =========================================
        // VALIDATION HELPERS
        // =========================================

        // Email must look like name@domain.com
        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);
                return address.Address == email && email.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        // Phone is optional. If typed, it must have
        // 11 digits and start with 01 (Bangladesh).
        private bool IsValidPhone(string phone)
        {
            if (phone.Length == 0)
                return true;

            if (phone.Length != 11)
                return false;

            if (!phone.StartsWith("01"))
                return false;

            for (int i = 0; i < phone.Length; i++)
            {
                if (!char.IsDigit(phone[i]))
                    return false;
            }

            return true;
        }

        // =========================================
        // ADMIN ACCOUNT CREATION
        // =========================================

        /// <summary>Validates the admin details and creates the initial admin account.</summary>
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (name.Length == 0 ||
                email.Length == 0 ||
                txtPassword.Text.Length == 0 ||
                txtConfirmPassword.Text.Length == 0)
            {
                ShowStatus("Please complete all required fields.", Color.OrangeRed);
                return;
            }

            if (name.Length < 3)
            {
                ShowStatus("Full name must have at least 3 characters.", Color.OrangeRed);
                txtName.Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowStatus("Please enter a valid email address.", Color.OrangeRed);
                txtEmail.Focus();
                return;
            }

            if (!IsValidPhone(phone))
            {
                ShowStatus("Phone must be 11 digits and start with 01.", Color.OrangeRed);
                txtPhone.Focus();
                return;
            }

            if (txtPassword.Text.Length < 8)
            {
                ShowStatus("Password must contain at least 8 characters.", Color.OrangeRed);
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowStatus("Passwords do not match.", Color.OrangeRed);
                txtConfirmPassword.Focus();
                return;
            }

            btnCreate.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                ShowStatus("Creating administrator account...", LightGreen);
                Application.DoEvents();

                AdminService service = new AdminService();

                string message;
                bool success = service.CreateInitialAdmin(
                    name, email, txtPassword.Text, phone, out message);

                if (success)
                {
                    MessageBox.Show(message, "SportsHub",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    ShowStatus(message, Color.OrangeRed);
                    MessageBox.Show(message, "Admin Setup",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Administrator creation failed.", UiTheme.StatusError);
                UiMessages.Error(ex, "Creating the administrator account", "SportsHub Error");
            }
            finally
            {
                if (!IsDisposed)
                {
                    Cursor = Cursors.Default;
                    btnCreate.Enabled = true;
                }
            }
        }

        // =========================================
        // STATUS MESSAGE
        // =========================================

        private void ShowStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }
    }
}
