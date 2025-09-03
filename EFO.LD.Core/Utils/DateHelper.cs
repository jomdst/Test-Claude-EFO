using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace EFO.LD.Core.Utils
{
    public static class DateHelper
    {
        public static int MonthDifference(DateTime startDate, DateTime endDate)
        {
            endDate = endDate.AddMonths(1);
            var finalStartDate = new DateTime(startDate.Year, startDate.Month, 1);
            var finalEndDate = new DateTime(endDate.Year, endDate.Month, 1);

            int response = 0;
            response = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month);

            TimeSpan difference = endDate - startDate;

            if (response == 0 && difference.Days > 0 && difference.Days < 31)
            {
                response = 1;
            }
            else if (response < 0) 
            {
                response = 0;
            }

            return response;
        }

        public static DateTime ConvertToEasternTime(DateTime timeUtc)
        {
            DateTime easternTime;

            TimeZoneInfo tz = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time")
            : TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

            easternTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, tz);

            return easternTime;
        }
     
    }
}
