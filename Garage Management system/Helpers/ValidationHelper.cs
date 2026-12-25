using System;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Garage_Management_system.Helpers
{
    public static class ValidationHelper
    {
        /// <summary>
        /// Checks that a phone number contains only valid characters and 7 to 15 digits.
        /// </summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Allow digits, spaces, +, -, and parentheses
            if (!Regex.IsMatch(phone.Trim(), @"^[0-9+\-\s()]+$"))
                return false;

            // Count actual digits
            string digitsOnly = Regex.Replace(phone, @"\D", "");
            return digitsOnly.Length >= 7 && digitsOnly.Length <= 15;
        }

        /// <summary>
        /// Validates email format using System.Net.Mail.MailAddress.
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                MailAddress addr = new MailAddress(email.Trim());
                return addr.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }
    }
}