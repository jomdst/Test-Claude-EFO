using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public sealed class Metrics
    {
        public static string UNHANDLEDERROR = "UNHANDLEDERROR";
        public static string STARTUPINVOCATION = "STARTUPINVOCATION";
        public static string EMAIL_SENT = "METRIC_EMAIL_SENT";
        public static string EMAIL_PUBLISHED = "METRIC_EMAIL_PUBLISHED";
    }

    public class MetricUtils
    {
        public static void RecordCounter(string counterName, Dictionary<string, string> additionalInfo = null)
        {
            string addInfo = "";
            if (additionalInfo != null && additionalInfo.Count() > 0)
            {
                addInfo = " , " + string.Join(", ", additionalInfo.Select(x => x.Key + ": " + x.Value));
            }

            Console.WriteLine(counterName + addInfo); // custom metric to be recorded by aws metric filter
        }

        public static void RecordMetricLog(string entry)
        {
            Console.WriteLine(entry); // custom metric to be recorded by aws metric filter
        }

        public static void RecordDuration(string metricName, double totalMilliseconds)
        {
            Console.WriteLine($"{metricName}: {totalMilliseconds}");
        }

        public static void TrackDuration(string metricName, Action doAction)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            try
            {
                doAction();
            }
            finally
            {
                stopWatch.Stop();
                // NOTE: Do not add prefix/suffix values otherwise will get computed as values
                Console.WriteLine($"{metricName}: {stopWatch.Elapsed.TotalMilliseconds}");
            }
            stopWatch = null;
        }

        public static void RecordScalar(string metricName, double value)
        {
            // NOTE: Do not add prefix/suffix values otherwise will get computed as values
            Console.WriteLine($"{metricName}: {value}");
        }

        public static void RecordScalar(string metricName, int value)
        {
            // NOTE: Do not add prefix/suffix values otherwise will get computed as values
            Console.WriteLine($"{metricName}: {value}");
        }
    }

}
