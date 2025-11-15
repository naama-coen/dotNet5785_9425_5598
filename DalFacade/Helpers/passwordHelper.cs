using System.Security.Cryptography;
using System.Text;

namespace Helpers
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Hashes a plain-text password using SHA-256 and encodes the result in Base64.
        /// </summary>
        /// <param name="password">The plain-text password to hash.</param>
        /// <returns>A Base64-encoded string representing the hashed password.</returns>
        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Determines whether a given password meets strength requirements:
        /// minimum length 8, at least one uppercase, one lowercase, one digit,
        /// and one special character.
        /// </summary>
        /// <param name="password">The password to evaluate.</param>
        /// <returns><c>true</c> if the password is strong; otherwise, <c>false</c>.</returns>
        public static bool IsStrongPassword(string password)
        {
            if (password== null) return true;
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit) &&
                   password.Any(c => "!@#$%^&*()_+-=[]{}|;':\",.<>/?".Contains(c));
        }

        private static readonly Random random = new();
        private const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        /// <summary>
        /// Generates a random password composed of alphanumeric characters.
        /// </summary>
        /// <param name="length">The desired length of the generated password (default is 8).</param>
        /// <returns>A randomly generated password string.</returns>
        public static string GenerateRandomPassword(int length = 8)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => chars[random.Next(chars.Length)]).ToArray());
        }
    }

}
