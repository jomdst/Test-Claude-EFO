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
            public static string PROCESS_LEAD_HANDLER_DURATION = "PROCESS_LEAD_HANDLER_DURATION";
            public static string PROCESS_LEAD_GENERAL_ERROR_COUNT = "PROCESS_LEAD_GENERAL_ERROR_COUNT";
        }

        public sealed class AdestraLeadsListHeader
        {
            public static string PROCESS_LEADS_LIST_HEADER_COUNT = "PROCESS_LEADS_LIST_HEADER_COUNT";
            public static string PROCESS_LEADS_LIST_HEADER_DURATION = "PROCESS_LEADS_LIST_HEADER_DURATION";
            public static string PROCESS_LEADS_LIST_HEADER_ERROR_COUNT = "PROCESS_LEADS_LIST_HEADER_ERROR_COUNT";
        }
        public sealed class AdestraLeadsListItems
        {
            public static string PROCESS_LEADS_LIST_ITEMS_COUNT = "PROCESS_LEADS_LIST_ITEMS_COUNT";
            public static string PROCESS_LEADS_LIST_ITEMS_DURATION = "PROCESS_LEADS_LIST_ITEMS_DURATION";
            public static string PROCESS_LEADS_LIST_ITEMS_ERROR_COUNT = "PROCESS_LEADS_LIST_ITEMS_ERROR_COUNT";
        }

        public sealed class AdestraLeadsListCrawler
        {
            public static string PROCESS_LEADS_LIST_CRAWLER_COUNT = "PROCESS_LEADS_LIST_CRAWLER_COUNT";
            public static string PROCESS_LEADS_LIST_CRAWLER_DURATION = "PROCESS_LEADS_LIST_CRAWLER_DURATION";
            public static string PROCESS_LEADS_LIST_CRAWLER_ERROR_COUNT = "PROCESS_LEADS_LIST_CRAWLER_ERROR_COUNT";
        }

    }
}
