using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QM.Core.Helpers
{
    public static class SecurityHelper
    {
        // Güvenlik için 32 byte (256 bit) anahtar ve 16 byte (128 bit) IV kullanıyoruz
        private static readonly int KeySize = 32;
        private static readonly int IVSize = 16;

        /// <summary>
        /// Metni şifreler
        /// </summary>
        /// <param name="plainText">Şifrelenecek metin</param>
        /// <param name="password">Şifreleme için kullanılacak parola</param>
        /// <returns>Base64 formatında şifrelenmiş metin</returns>
        public static string Encrypt(string plainText, string password = "com.oguzhan.ozturk")
        {
            try
            {
                if (string.IsNullOrEmpty(plainText))
                    throw new ArgumentNullException(nameof(plainText));
                if (string.IsNullOrEmpty(password))
                    throw new ArgumentNullException(nameof(password));

                byte[] saltBytes = GenerateRandomBytes(KeySize);
                byte[] ivBytes = GenerateRandomBytes(IVSize);
                byte[] keyBytes = GenerateKey(password, saltBytes);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = keyBytes;
                    aes.IV = ivBytes;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Salt ve IV'yi şifreli metnin başına ekliyoruz
                        ms.Write(saltBytes, 0, saltBytes.Length);
                        ms.Write(ivBytes, 0, ivBytes.Length);

                        using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }

                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch (Exception e)
            {

                return e.Message;
            }
        }

        /// <summary>
        /// Şifrelenmiş metni çözer
        /// </summary>
        /// <param name="encryptedText">Base64 formatında şifrelenmiş metin</param>
        /// <param name="password">Şifre çözmek için kullanılacak parola</param>
        /// <returns>Çözülmüş metin</returns>
        public static string Decrypt(string encryptedText, string password = "com.oguzhan.ozturk")
        {
            try
            {
                if (string.IsNullOrEmpty(encryptedText))
                    throw new ArgumentNullException(nameof(encryptedText));
                if (string.IsNullOrEmpty(password))
                    throw new ArgumentNullException(nameof(password));

                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);

                if (encryptedBytes.Length < KeySize + IVSize)
                    throw new ArgumentException("Şifrelenmiş metin geçersiz formatta.");

                byte[] saltBytes = new byte[KeySize];
                byte[] ivBytes = new byte[IVSize];
                byte[] cipherTextBytes = new byte[encryptedBytes.Length - KeySize - IVSize];

                Buffer.BlockCopy(encryptedBytes, 0, saltBytes, 0, KeySize);
                Buffer.BlockCopy(encryptedBytes, KeySize, ivBytes, 0, IVSize);
                Buffer.BlockCopy(encryptedBytes, KeySize + IVSize, cipherTextBytes, 0, cipherTextBytes.Length);

                byte[] keyBytes = GenerateKey(password, saltBytes);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = keyBytes;
                    aes.IV = ivBytes;

                    using (MemoryStream ms = new MemoryStream(cipherTextBytes))
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
            catch (Exception e)
            {
                return e.Message;

            }
        }

        #region LOGICS
        /// <summary>
        /// Belirtilen uzunlukta rastgele byte dizisi oluşturur
        /// </summary>
        private static byte[] GenerateRandomBytes(int length)
        {
            byte[] randomBytes = new byte[length];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        /// <summary>
        /// Parola ve salt kullanarak anahtar oluşturur
        /// </summary>
        private static byte[] GenerateKey(string password, byte[] salt)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                return deriveBytes.GetBytes(KeySize);
            }
        }
        #endregion
    }

}
