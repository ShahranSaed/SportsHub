using System;
using System.Data;
using System.Data.SqlClient;
using SportsHub.Helpers;
using SportsHub.Models;

namespace SportsHub.Data
{
    /// <summary>Handles authentication and account creation in the Users table.</summary>
    public class UserRepository
    {
        /// <summary>
        /// Validates email/password with PBKDF2 and returns the concrete
        /// User subclass for the stored role (polymorphism).
        /// Steps: 1) find user by email, 2) reject inactive/suspended
        /// accounts, 3) verify password hash, 4) build the role object.
        /// Returns null + a user-friendly message on any failure —
        /// the same generic "Invalid email or password" text is used
        /// for unknown email and wrong password (no account enumeration).
        /// Database errors are NOT caught here; LoginForm catches them.
        /// </summary>
        public User Login(string email, string password, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                message = "Email and password are required.";
                return null;
            }

            const string sql = @"
SELECT TOP 1 UserId, FullName, Email, PasswordHash, Phone, Role, IsActive
FROM dbo.Users
WHERE Email = @Email;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        message = "Invalid email or password.";
                        return null;
                    }

                    bool isActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]);
                    if (!isActive)
                    {
                        message = "Your account is inactive or suspended.";
                        return null;
                    }

                    string storedHash = reader["PasswordHash"] == DBNull.Value
                        ? string.Empty
                        : reader["PasswordHash"].ToString();

                    if (!PasswordHelper.VerifyPassword(password, storedHash))
                    {
                        message = "Invalid email or password.";
                        return null;
                    }

                    int userId = Convert.ToInt32(reader["UserId"]);
                    string fullName = reader["FullName"].ToString();
                    string userEmail = reader["Email"].ToString();
                    string phone = reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString();
                    string role = reader["Role"].ToString();

                    User user = CreateUserByRole(role);
                    if (user == null)
                    {
                        message = "Unsupported user role: " + role;
                        return null;
                    }

                    user.UserId = userId;
                    user.FullName = fullName;
                    user.Email = userEmail;
                    user.Phone = phone;
                    user.Role = role;
                    return user;
                }
            }
        }

        /// <summary>
        /// True if the email is already registered (Users.Email is UNIQUE,
        /// so this is also the guard against duplicate sign-ups).
        /// </summary>
        public bool EmailExists(string email)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        // Generic users-only registration (no shop). NOTE: the sign-up
        // screen does NOT use this method for Shop Owners — SignUpForm
        // inserts the User AND the pending Shop in one transaction so
        // a failure can never leave a half-created account/shop.
        // Returns the new UserId, or 0 with errorMessage set on failure.
        public int RegisterUser(
            string fullName,
            string email,
            string password,
            string phone,
            string role,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            if (EmailExists(email))
            {
                errorMessage = "An account with this email already exists.";
                return 0;
            }

            string passwordHash = PasswordHelper.HashPassword(password);

            const string sql = @"
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, IsActive)
VALUES (@FullName, @Email, @PasswordHash, @Phone, @Role, 1);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName.Trim();
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
                command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone.Trim();
                command.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role.Trim();

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private User CreateUserByRole(string role)
        {
            switch ((role ?? string.Empty).Trim())
            {
                case "Admin":
                    return new AdminUser();
                case "ShopOwner":
                    return new ShopOwnerUser();
                case "Customer":
                    return new CustomerUser();
                default:
                    return null;
            }
        }
    }
}
