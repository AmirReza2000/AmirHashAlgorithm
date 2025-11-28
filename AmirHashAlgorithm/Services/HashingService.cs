using System;
using System.Security.Cryptography;
using System.Text;

namespace AmirHashAlgorithm.Services
{
    public class HashingService
    {
        public string ComputeSha256(string value, string? salt = null)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var trimmedValue = value.Trim();
            if (string.IsNullOrEmpty(trimmedValue))
            {
                throw new ArgumentException("Value cannot be empty.", nameof(value));
            }

            var saltedValue = string.IsNullOrWhiteSpace(salt)
                ? trimmedValue
                : trimmedValue + salt.Trim();

            using var sha256 = SHA256.Create();
            var valueBytes = Encoding.UTF8.GetBytes(saltedValue);
            var hashBytes = sha256.ComputeHash(valueBytes);
            return ConvertToHex(hashBytes);
        }

        private static string ConvertToHex(byte[] hashBytes)
        {
            var builder = new StringBuilder(hashBytes.Length * 2);
            foreach (var hashByte in hashBytes)
            {
                builder.Append(hashByte.ToString("x2"));
            }

            return builder.ToString();
        }
    }
}
