using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public class CheckSumHelper
    {
        public static string GenerateMD5Hash(string plaintext)
        {
            using (MD5 md5 = MD5.Create())
            {
                return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(plaintext))).Replace("-", "");
            }
        }

        public static string GenerateCheckSum<T>(T dto)
        {
            StringBuilder stringToChecksum = new StringBuilder();
            foreach (PropertyInfo prop in dto.GetType().GetProperties())
            {
                if (prop.GetValue(dto, null) != null)
                {
                    if (prop.Name != "Checksum")
                    {
                        string data = prop.GetValue(dto, null).ToString();

                        if (!string.IsNullOrEmpty(data))
                            stringToChecksum.Append(data);
                    }
                }
            }

            return GenerateMD5Hash(stringToChecksum.ToString());
        }
    }
}
