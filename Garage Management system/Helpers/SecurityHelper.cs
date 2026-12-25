using System.Security.Cryptography;
using System.Text;

namespace Garage_Management_system.Helpers
{
    public static class SecurityHelper
    {
        /// <summary>
        /// Converts a plain-text password into a SHA-256 hexadecimal hash.
        /// </summary>
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();

                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}