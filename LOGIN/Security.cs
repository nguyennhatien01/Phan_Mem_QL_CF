using System;
using System.Security.Cryptography;
using System.Text;

namespace LOGIN
{
    public static class Security
    {
        public static string HashPassword(string input)
        {
            if (input == null) return string.Empty;
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static string Escape(string s)
        {
            if (s == null) return string.Empty;
            return s.Replace("'", "''");
        }
    }
}
