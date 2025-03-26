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

        public sealed class ProcessLead
        {
            public static string PROCESS_LEAD_COUNT = "PROCESS_LEAD_COUNT";
            public static string PROCESS_LEAD_HANDLER_DURATION = "PROCESS_LEAD_HANDLER_DURATION ";
            public static string PROCESS_LEAD_GENERAL_ERROR_COUNT = "PROCESS_LEAD_GENERAL_ERROR_COUNT";
        }

        public sealed class TALSuppression
        {
            public static string PROCESS_TALSUPPRESSION_COUNT = "PROCESS_TALSUPPRESSION_COUNT";
            public static string PROCESS_TALSUPPRESSION_HANDLER_DURATION = "PROCESS_TALSUPPRESSION_HANDLER_DURATION ";
            public static string PROCESS_TALSUPPRESSION_GENERAL_ERROR_COUNT = "PROCESS_TALSUPPRESSION_GENERAL_ERROR_COUNT";
        }
    }
}
