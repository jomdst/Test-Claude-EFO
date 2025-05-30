using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public static class LogUtils
    {
        public static void LogInfo(string log)
        {
            Console.WriteLine(log);
        }

        public static void LogERROR(string log)
        {
            Console.WriteLine($"ERROR: {log}");
        }

        public static void LogERROR(Exception exception, string log = "")
        {
            Console.WriteLine($"ERROR: {log} {exception.ToString()}");
        }
    }
}
