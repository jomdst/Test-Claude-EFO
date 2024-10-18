using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public class CSVHelper
    {
        public static string SafelyEncodeToCsvField(string text)
        {
            bool needsEscaping = false;

            if (string.IsNullOrWhiteSpace(text))
                return "";

            text = text
                .Replace(Environment.NewLine, " ")
                .Replace("\r", "")
                .Replace("\n", " ")
                .Replace("’", "'")
                .Trim();

            if (text.Contains('"'))
            {
                text = text.Replace("\"", "\"\"");
                needsEscaping = true;
            }

            if (text.Contains("'"))
            {
                text = text.Replace("'", "\'");
                needsEscaping = true;
            }

            if (text.Contains(','))
            {
                needsEscaping = true;
            }

            if (needsEscaping)
                return $"\"{text}\"";
            else
                return text;
        }
    }
}
