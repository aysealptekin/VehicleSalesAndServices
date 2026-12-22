using System.Security.Cryptography;
using System.Text;

namespace AracSatisServis
{
    public static class SecurityHelper
    {
        public static string ComputeSha256UnicodeHex(string plainText)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(plainText ?? string.Empty);
            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(bytes);
                var sb = new StringBuilder(hashBytes.Length * 2);
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}
