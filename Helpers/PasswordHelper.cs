
using System;
using System.Security.Cryptography;

namespace SportsHub.Helpers
{
    /// <summary>
    /// PBKDF2 password hashing. Stored format:
    /// PBKDF2$iterations$salt(Base64)$hash(Base64).
    /// Versioned formats:
    ///  - "PBKDF2v2$..." = PBKDF2-HMAC-SHA256 (all NEW passwords)
    ///  - "PBKDF2$..."   = legacy PBKDF2 with the .NET Framework
    ///    default PRF (SHA1); VerifyPassword still accepts these so
    ///    accounts created earlier (e.g. the demo seed users) can
    ///    keep logging in. Never change only one side (hash vs
    ///    verify) — that would invalidate every stored password.
    /// Storing iterations+salt in the string lets Verify adapt if
    /// the iteration count is raised for future passwords.
    /// </summary>
    public static class PasswordHelper
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        /// <summary>Generates a random salt and returns a PBKDF2 hash string.</summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");

            byte[] salt = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // New passwords: PBKDF2-HMAC-SHA256, tagged "PBKDF2v2" so
            // verification knows which PRF was used (see class comment).
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                return "PBKDF2v2$" + Iterations + "$" +
                       Convert.ToBase64String(salt) + "$" +
                       Convert.ToBase64String(hash);
            }
        }

        // Verify entered password
        public static bool VerifyPassword(
            string password,
            string storedHash)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(storedHash))
                    return false;

                string[] parts = storedHash.Split('$');

                // Accept current "PBKDF2v2" (SHA256) and legacy "PBKDF2"
                // (framework default PRF) so old passwords keep working.
                bool useSha256 = parts.Length == 4 && parts[0] == "PBKDF2v2";
                if (parts.Length != 4 || (parts[0] != "PBKDF2" && !useSha256))
                    return false;

                int iterations = int.Parse(parts[1]);

                if (iterations < 10000 || iterations > 1000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash =
                    Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize ||
                    expectedHash.Length != HashSize)
                    return false;

                using (var pbkdf2 = useSha256
                    ? new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)
                    : new Rfc2898DeriveBytes(password, salt, iterations))
                {
                    byte[] actualHash =
                        pbkdf2.GetBytes(HashSize);

                    return FixedTimeEquals(
                        actualHash, expectedHash);
                }
            }
            catch
            {
                return false;
            }
        }

        // Compare hashes without early exit
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < a.Length; i++)
                difference |= a[i] ^ b[i];

            return difference == 0;
        }
    }
}
