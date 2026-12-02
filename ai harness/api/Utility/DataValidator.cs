using System.Text.RegularExpressions;

namespace Utility
{
    public class DataValidator
    {
        public static bool ValidatePassWord(string password, out string error)
        {
            error = string.Empty;

            if (!Regex.IsMatch(password, "[^a-zA-Z0-9]")
                || !Regex.IsMatch(password, "[0-9]")
                || !Regex.IsMatch(password, "[a-z]")
                ||
                !Regex.IsMatch(password, "[A-Z]")
                || password.Length < 8
                || string.IsNullOrWhiteSpace(password))
            {
                error = Message.M4;
                return false;
            }

            return true;
        }


        private static readonly Regex EmailRegex = new Regex(
       @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$",
       RegexOptions.Compiled);

        public static bool ValidateEmail(string email, out string error)
        {
            error = string.Empty;

            if (!EmailRegex.IsMatch(email)
                || string.IsNullOrWhiteSpace(email))
            {
                error = Message.M3;
                return false;
            }

            return true;
        }
    }
}
