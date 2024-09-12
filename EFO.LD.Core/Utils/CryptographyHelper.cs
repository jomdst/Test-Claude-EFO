using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace EFO.LD.Core.Utils
{
    public class CryptographyHelper
    {
        public static string EncryptPassword(string password, string key)
        {
            var md5Hash = GetMd5HashByteArray(password);

            return Encrypt(ASCIIEncoding.ASCII.GetString(md5Hash), key);
        }

        public static bool TestPassword(string input, string key, string testData)
        {
            //return EncryptPassword(input, key) == testData;
            return Decrypt(testData, key) == ASCIIEncoding.ASCII.GetString(GetMd5HashByteArray(input));
        }

        /// <summary>
        /// Encrypt raw using password
        /// </summary>
        /// <param name="raw">Data</param>
        /// <param name="password">Password</param>
        /// <returns>Encrypted data</returns>
        public static string Encrypt(string raw, string password)
        {
            byte[] encryptedBuffer = null;

            var salt = GetMd5HashByteArray(password);
            var rawBuffer = ASCIIEncoding.ASCII.GetBytes(raw);

            using (MemoryStream ms = new MemoryStream())
            {
                using (RijndaelManaged AES = new RijndaelManaged())
                {
                    AES.KeySize = 256;
                    AES.BlockSize = 128;

                    var key = new Rfc2898DeriveBytes(password, salt, 1000);
                    AES.Key = key.GetBytes(AES.KeySize / 8);
                    AES.IV = key.GetBytes(AES.BlockSize / 8);

                    AES.Mode = CipherMode.CBC;

                    using (var cs = new CryptoStream(ms, AES.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(rawBuffer, 0, rawBuffer.Length);
                        cs.Close();
                    }
                    encryptedBuffer = ms.ToArray();
                }
            }

            return Convert.ToBase64String(encryptedBuffer);
        }

        /// <summary>
        /// Decrypt encrypted data using password
        /// </summary>
        /// <param name="encryptedData"></param>
        /// <param name="password"></param>
        /// <returns>Raw data</returns>
        public static string Decrypt(string encryptedData, string password)
        {
            byte[] decryptedBuffer = null;

            var salt = GetMd5HashByteArray(password);
            var encryptedBuffer = Convert.FromBase64String(encryptedData);

            using (MemoryStream ms = new MemoryStream())
            {
                using (RijndaelManaged AES = new RijndaelManaged())
                {
                    AES.KeySize = 256;
                    AES.BlockSize = 128;

                    var key = new Rfc2898DeriveBytes(password, salt, 1000);
                    AES.Key = key.GetBytes(AES.KeySize / 8);
                    AES.IV = key.GetBytes(AES.BlockSize / 8);

                    AES.Mode = CipherMode.CBC;

                    using (var cs = new CryptoStream(ms, AES.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(encryptedBuffer, 0, encryptedBuffer.Length);
                        cs.Close();
                    }
                    decryptedBuffer = ms.ToArray();
                }
            }

            return ASCIIEncoding.ASCII.GetString(decryptedBuffer);
        }

        public static string GetMd5Hash(string input)
        {

            MD5 md5;

            //Instantiate MD5CryptoServiceProvider, get bytes for original password and compute hash (encoded password)
            md5 = new MD5CryptoServiceProvider();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(input));

            return ConvertByteArrayToHex(data);
        }

        private static ICryptoTransform GetEncryptor(string key, bool decrypt = false)
        {
            // Create a new instance of the AesManaged class.  This generates a new key and initialization vector (IV).
            AesManaged myAes = new AesManaged();

            var cipherKey = Encoding.ASCII.GetBytes(key + key);

            // Override the cipher mode, key and IV
            myAes.Mode = CipherMode.ECB;
            myAes.IV = new byte[16] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }; // CRB mode uses an empty IV
            myAes.KeySize = 256;
            myAes.BlockSize = 128;
            myAes.Key = cipherKey;  // Byte array representing the key
            myAes.Padding = PaddingMode.None;

            // Create a encryption object to perform the stream transform.
            return !decrypt ? myAes.CreateEncryptor() : myAes.CreateDecryptor();
        }

        private static byte[] GetMd5HashByteArray(string input)
        {

            MD5 md5;

            //Instantiate MD5CryptoServiceProvider, get bytes for original password and compute hash (encoded password)
            md5 = new MD5CryptoServiceProvider();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Return the byteArray
            return data;
        }

        private static string ConvertByteArrayToHex(byte[] data)
        {
            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString().ToUpper();
        }

        // Verify a hash against a string.
        private static bool VerifyMd5Hash(string input, string hash)
        {
            // Hash the input.
            string hashOfInput = GetMd5Hash(input);

            // Create a StringComparer an compare the hashes.
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            if (0 == comparer.Compare(hashOfInput, hash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
