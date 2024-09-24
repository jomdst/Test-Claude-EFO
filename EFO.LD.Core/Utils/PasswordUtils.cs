using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public class PasswordUtils
    {
        public static string GenerateRandomPassword()
        {
            const string LowerCases = "abcdefghijklmnopqursuvwxyz";
            const string UpperCases = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string Numbers = "123456789";
            var charSet = string.Concat(LowerCases, UpperCases, Numbers);

            var password = new StringBuilder();
            var random = new Random();
            for (var i = 0; i < 10; i++)
                password.Append(charSet[random.Next(charSet.Length - 1)]);

            return password.ToString();
        }
    }
}
