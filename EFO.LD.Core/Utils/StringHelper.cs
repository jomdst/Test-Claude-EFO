using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public static class StringHelper
    {
        public static string ToTitleCase(string convertString)
        {
            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

            string response = string.Empty;

            response = textInfo.ToTitleCase(convertString);
            Console.WriteLine(convertString);

            return response;
        }
    }
}
