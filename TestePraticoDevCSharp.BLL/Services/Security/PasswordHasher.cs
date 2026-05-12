using System.Security.Cryptography;
using System.Text;

namespace TestePraticoDevCSharp.Services.Security
{
    internal static class PasswordHasher
    {
        public static string Sha256(string input)
        {
            if (input == null) input = string.Empty;

            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder(hash.Length * 2);
                for (var i = 0; i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
