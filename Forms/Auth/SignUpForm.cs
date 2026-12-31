using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using SportsHub.Data;
using SportsHub.Helpers;

namespace SportsHub.Forms.Auth
{
    // Sign Up: creates a Customer account,
    // or a Shop Owner account + pending Shop record.
    public partial class SignUpForm : Form
    {
        private bool passwordVisible = false;

        // After a successful sign up, LoginForm reads this
        // to fill the email box.
        public string RegisteredEmail { get; private set; }

        // Shared palette colours (same values as the Designer file).
        private readonly Color Mint = UiTheme.Mint;
        private readonly Color StatusError = UiTheme.StatusError;

        public SignUpForm()
        {
            RegisteredEmail = "";
            InitializeComponent();

            // cmbType.SelectedIndexChanged is wired in the Designer
            // (SignUpForm.Designer.cs) so clicking cmbType in the
            // Designer navigates straight to cmbType_SelectedIndexChanged.
        }

        /// <summary>Shows a coloured status line below the form fields.</summary>
        private void ShowStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }

        /// <summary>True when the selected account type is Shop Owner.</summary>
        private bool IsShopOwner()
        {
            return cmbType.SelectedIndex == 1;
        }

        /// <summary>Email must look like name@domain.com.</summary>
        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);

                return address.Address == email &&
                       email.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Bangladesh phone: 11 digits starting with 01.</summary>
        private bool IsValidPhone(string phone)
        {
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

        /// <summary>
        /// Creates the User inside a transaction; for a Shop Owner it also
        /// creates a pending (IsApproved = 0) Shop record atomically.
        /// </summary>
        private bool RegisterAccount(
            string fullName,
            string email,
            string phone,
            string password,
            string role,
            string shopName,
            string shopAddress,
            out string message)
        {
            message = string.Empty;
            UserRepository userRepo = new UserRepository();

            if (userRepo.EmailExists(email))
            {
                message = "An account with this email already exists.";
                return false;
            }

            string passwordHash = PasswordHelper.HashPassword(password);

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        const string insertUserSql = @"
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
VALUES (@FullName, @Email, @PasswordHash, @Phone, @Role, 1);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int newUserId;
                        using (SqlCommand cmdUser = new SqlCommand(insertUserSql, conn, tx))
                        {
                            cmdUser.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                            cmdUser.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                            cmdUser.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                            cmdUser.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;
                            cmdUser.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;

                            newUserId = Convert.ToInt32(cmdUser.ExecuteScalar());
                        }

                        if (role == "ShopOwner")
                        {
                            const string insertShopSql = @"
INSERT INTO dbo.Shops (OwnerId, ShopName, Description, Address, Phone, Email, IsApproved, IsActive)
VALUES (@OwnerId, @ShopName, @Description, @Address, @Phone, @Email, 0, 1);";

                            using (SqlCommand cmdShop = new SqlCommand(insertShopSql, conn, tx))
                            {
                                cmdShop.Parameters.Add("@OwnerId", SqlDbType.Int).Value = newUserId;
                                cmdShop.Parameters.Add("@ShopName", SqlDbType.NVarChar, 150).Value = shopName;
                                cmdShop.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                                    "Registered via SportsHub Sign Up";
                                cmdShop.Parameters.Add("@Address", SqlDbType.NVarChar, 300).Value = shopAddress;
                                cmdShop.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                                    string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;
                                cmdShop.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;

                                cmdShop.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();

                        message = role == "ShopOwner"
                            ? "Account created! Your shop is pending admin approval."
                            : "Account created successfully! You can now log in.";
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ---------- events ----------

        /// <summary>Shows or hides the extra shop fields when account type changes.</summary>
        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            shopPanel.Visible = IsShopOwner();
            ShowStatus("", Color.Silver);
        }

        /// <summary>Enter submits the sign-up form.</summary>
        private void SignUpForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnCreate.Enabled)
            {
                e.SuppressKeyPress = true;
                btnCreate_Click(btnCreate, EventArgs.Empty);
            }
        }

        /// <summary>Toggles visibility of both password boxes.</summary>
        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;

            txtPassword.UseSystemPasswordChar = !passwordVisible;
            txtConfirmPassword.UseSystemPasswordChar = !passwordVisible;

            btnShowPassword.Text = passwordVisible ? "HIDE" : "SHOW";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>Validates all fields and creates the account in the database.</summary>
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string shopName = txtShopName.Text.Trim();
            string shopAddress = txtShopAddress.Text.Trim();
            bool owner = IsShopOwner();

            // ----- validation -----

            if (name.Length < 3)
            {
                ShowStatus("Full name must have at least 3 characters.", StatusError);
                txtName.Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowStatus("Please enter a valid email address.", StatusError);
                txtEmail.Focus();
                return;
            }

            if (owner || phone.Length > 0)
            {
                if (!IsValidPhone(phone))
                {
                    ShowStatus("Phone must be 11 digits and start with 01.", StatusError);
                    txtPhone.Focus();
                    return;
                }
            }

            if (owner)
            {
                if (shopName.Length < 2)
                {
                    ShowStatus("Please enter your shop name.", StatusError);
                    txtShopName.Focus();
                    return;
                }

                if (shopAddress.Length < 5)
                {
                    ShowStatus("Please enter your shop address.", StatusError);
                    txtShopAddress.Focus();
                    return;
                }
            }

            if (txtPassword.Text.Length < 8)
            {
                ShowStatus("Password must contain at least 8 characters.", StatusError);
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowStatus("Passwords do not match.", StatusError);
                txtConfirmPassword.Focus();
                return;
            }

            // ----- save to the database -----

            btnCreate.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                ShowStatus("Creating your account...", Mint);
                Application.DoEvents();

                string role = owner ? "ShopOwner" : "Customer";

                string message;
                bool success = RegisterAccount(
                    name, email, phone, txtPassword.Text,
                    role, shopName, shopAddress, out message);

                if (success)
                {
                    MessageBox.Show(message, "SportsHub",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RegisteredEmail = email;
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    ShowStatus(message, StatusError);
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Sign up failed. Please try again.", StatusError);
                UiMessages.Error(ex, "Creating your account", "Sign Up Error");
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

        private void lblLogoHub_Click(object sender, EventArgs e)
        {

        }

        private void lblType_Click(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }
    }
}
