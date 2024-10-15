using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Constants
{
    public sealed class MetricConstants
    {
        public static string UNHANDLED_ERROR = "METRIC_UNHANDLED_ERROR";
        public static string HANDLER_DURATION = "METRIC_HANDLER_DURATION";

        public sealed class WhitePaperSync
        {
            public static string WHITE_PAPER_COUNT = "WHITE_PAPER_COUNT";
            public static string WHITE_PAPER_SYNC_COUNT = "WHITE_PAPER_SYNC_COUNT";
            public static string WHITE_PAPER_PER_SITE_ERROR_COUNT = "WHITE_PAPER_PER_SITE_ERROR_COUNT";
            public static string WHITE_PAPER_GENERAL_ERROR_COUNT = "WHITE_PAPER_GENERAL_ERROR_COUNT";
            public static string WHITE_PAPER_HANDLER_DURATION = "WHITE_PAPER_HANDLER_DURATION ";
        }

        public sealed class ProcessLead
        {
            public static string PROCESS_LEAD_COUNT = "PROCESS_LEAD_COUNT";
            public static string PROCESS_LEAD_HANDLER_DURATION = "PROCESS_LEAD_HANDLER_DURATION ";
            public static string PROCESS_LEAD_GENERAL_ERROR_COUNT = "PROCESS_LEAD_GENERAL_ERROR_COUNT";
        }
    }
}
