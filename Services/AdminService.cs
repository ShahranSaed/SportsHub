using System;
using System.Data;
using System.Data.SqlClient;
using SportsHub.Data;
using SportsHub.Helpers;

namespace SportsHub.Services
{
    /// <summary>First-run Super Admin setup and detection.</summary>
    public class AdminService
    {
        // True if an Admin with a real password already exists.
        // Throws an exception if the database can not be reached.
        public bool HasConfiguredAdmin()
        {
            string query = @"
SELECT COUNT(*)
FROM dbo.Users
WHERE Role = 'Admin'
AND PasswordHash <> 'PASSWORD_HASH_NOT_CONFIGURED';";

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    int count = Convert.ToInt32(
                        command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        // Creates the FIRST Super Admin (called by AdminSetupForm only).
        // The single SQL batch below returns SELECT 1 / SELECT 0:
        //   1 = created (or placeholder admin row claimed), COMMIT
        //   0 = refused (an admin already exists, or email is taken
        //       by a non-admin account), ROLLBACK
        // Race-safe: the checks and the insert/update run in one
        // transaction, so two first-runs can never create two admins.
        public bool CreateInitialAdmin(
            string fullName,
            string email,
            string password,
            string phone,
            out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                message = "All required fields must be completed.";
                return false;
            }

            if (password.Length < 8)
            {
                message = "Password must contain at least 8 characters.";
                return false;
            }

            string passwordHash =
                PasswordHelper.HashPassword(password);

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        try
                        {
                            // Three cases handled in SQL (see method comment):
                            // A) a real admin exists        -> SELECT 0 (refuse)
                            // B) placeholder admin has this email
                            //    (PasswordHash = 'PASSWORD_HASH_NOT_CONFIGURED',
                            //     e.g. seeded by a setup script) -> UPDATE it, SELECT 1
                            // C) email is new                -> INSERT admin, SELECT 1
                            // D) email belongs to a normal user -> SELECT 0 (refuse)
                            string query = @"
-- Setup is allowed only once: stop if an Admin
-- with a real password already exists.
IF EXISTS
(
    SELECT 1
    FROM dbo.Users
    WHERE Role = 'Admin'
    AND PasswordHash <> 'PASSWORD_HASH_NOT_CONFIGURED'
)
BEGIN
    SELECT 0;
    RETURN;
END

IF EXISTS
(
    SELECT 1
    FROM dbo.Users
    WHERE Email = @Email
)
BEGIN
    IF EXISTS
    (
        SELECT 1
        FROM dbo.Users
        WHERE Email = @Email
        AND Role = 'Admin'
        AND PasswordHash = 'PASSWORD_HASH_NOT_CONFIGURED'
    )
    BEGIN
        UPDATE dbo.Users
        SET
            FullName = @FullName,
            PasswordHash = @PasswordHash,
            Phone = @Phone,
            IsActive = 1
        WHERE Email = @Email
        AND Role = 'Admin';

        SELECT 1;
    END
    ELSE
    BEGIN
        SELECT 0;
    END
END
ELSE
BEGIN
    INSERT INTO dbo.Users
    (
        FullName,
        Email,
        PasswordHash,
        Phone,
        Role,
        IsActive
    )
    VALUES
    (
        @FullName,
        @Email,
        @PasswordHash,
        @Phone,
        'Admin',
        1
    );

    SELECT 1;
END";

                            using (SqlCommand command =
                                new SqlCommand(
                                    query, connection, transaction))
                            {
                                command.Parameters.Add(
                                    "@FullName",
                                    SqlDbType.NVarChar, 100
                                ).Value = fullName.Trim();

                                command.Parameters.Add(
                                    "@Email",
                                    SqlDbType.NVarChar, 150
                                ).Value = email.Trim();

                                command.Parameters.Add(
                                    "@PasswordHash",
                                    SqlDbType.NVarChar, 255
                                ).Value = passwordHash;

                                command.Parameters.Add(
                                    "@Phone",
                                    SqlDbType.NVarChar, 20
                                ).Value = string.IsNullOrWhiteSpace(phone)
                                    ? (object)DBNull.Value
                                    : phone.Trim();

                                int result = Convert.ToInt32(
                                    command.ExecuteScalar()
                                );

                                if (result == 1)
                                {
                                    transaction.Commit();

                                    message =
                                        "Admin account created successfully.";

                                    return true;
                                }

                                transaction.Rollback();

                                message =
                                    "Setup is not allowed. An administrator " +
                                    "is already configured, or this email " +
                                    "is already used by another account.";

                                return false;
                            }
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = "Admin creation failed: " + ex.Message;
                return false;
            }
        }
    }
}