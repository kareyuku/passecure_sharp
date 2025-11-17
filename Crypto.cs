using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Passecure
{
    internal static class Crypto
    {

        public static string EncryptWithPassword(string plain, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 200000, HashAlgorithmName.SHA256);
            byte[] key = pbkdf2.GetBytes(32);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encryptor = aes.CreateEncryptor();
            byte[] cipher = encryptor.TransformFinalBlock(
                Encoding.UTF8.GetBytes(plain), 0, plain.Length);

            byte[] full = new byte[salt.Length + aes.IV.Length + cipher.Length];
            Buffer.BlockCopy(salt, 0, full, 0, salt.Length);
            Buffer.BlockCopy(aes.IV, 0, full, salt.Length, aes.IV.Length);
            Buffer.BlockCopy(cipher, 0, full, salt.Length + aes.IV.Length, cipher.Length);

            return Convert.ToBase64String(full);
        }

        public static string Encrypt(string plainText, byte[] key)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encryptor = aes.CreateEncryptor();
            byte[] cipher = encryptor.TransformFinalBlock(
                Encoding.UTF8.GetBytes(plainText), 0, plainText.Length);

            byte[] result = new byte[aes.IV.Length + cipher.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(cipher, 0, result, aes.IV.Length, cipher.Length);

            return Convert.ToBase64String(result);
        }

        public static string DecryptWithPassword(string encrypted, string password)
        {
            byte[] full = Convert.FromBase64String(encrypted);

            byte[] salt = full[..16];
            byte[] iv = full[16..32];
            byte[] cipher = full[32..];

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 200000, HashAlgorithmName.SHA256);
            byte[] key = pbkdf2.GetBytes(32);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            byte[] plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);

            return Encoding.UTF8.GetString(plainBytes);
        }

        public static string Decrypt(string encryptedText, byte[] key)
        {
            byte[] full = Convert.FromBase64String(encryptedText);

            byte[] iv = full[..16];
            byte[] cipher = full[16..];

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            byte[] plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);

            return Encoding.UTF8.GetString(plainBytes);
        }

        public static string GeneratePassword(int length = 16)
        {
            const string chars =
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                "abcdefghijklmnopqrstuvwxyz" +
                "0123456789" +
                "!@#$%^&*()-_=+[]{};:,.<>?";

            byte[] randomBytes = RandomNumberGenerator.GetBytes(length);
            var sb = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int index = randomBytes[i] % chars.Length;
                sb.Append(chars[index]);
            }

            return sb.ToString();
        }

    }
}
