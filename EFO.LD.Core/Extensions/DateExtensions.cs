using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Extensions
{
    public static class DateExtensions
    {
        public static DateTime ConvertToEasternTime(this DateTime value)
        {
            //TimeZoneInfo tz = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            //    ? TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time")
            //    : TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

           TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");



            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(value, "America/New_York");
        }
    }
}
