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

        public sealed class SaveLead
        {
            public static string SAVE_LEAD_TRIGGERED = "SAVE_LEAD_EVENT_TRIGGERED";
            public static string SAVE_LEAD_METADATA = "SAVE_LEAD_METADATA";
            public static string SAVE_LEAD_PROCESSED = "SAVE_LEAD_PROCESSED";
            public static string SAVE_LEAD_DURATION = "SAVE_LEAD_DURATION";
            public static string SAVE_LEAD_ERROR = "SAVE_LEAD_ERROR";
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

        public sealed class AdestraEvent
        {
            public static string PROCESS_ADESTRA_EVENT_TRIGGERED = "PROCESS_ADESTRA_EVENT_TRIGGERED";
            public static string PROCESS_ADESTRA_EVENT_METADATA = "PROCESS_ADESTRA_EVENT_METADATA";
            public static string PROCESS_ADESTRA_EVENT_PROCESSED = "PROCESS_ADESTRA_EVENT_PROCESSED";
            public static string PROCESS_ADESTRA_EVENT_DURATION = "PROCESS_ADESTRA_EVENT_DURATION";
            public static string PROCESS_ADESTRA_EVENT_ERROR = "PROCESS_ADESTRA_EVENT_ERROR";
        }
        
        public sealed class AdestraLeadsListCrawler
        {
            public static string PROCESS_LEADS_LIST_CRAWLER_COUNT = "PROCESS_LEADS_LIST_CRAWLER_COUNT";
            public static string PROCESS_LEADS_LIST_CRAWLER_DURATION = "PROCESS_LEADS_LIST_CRAWLER_DURATION";
            public static string PROCESS_LEADS_LIST_CRAWLER_ERROR_COUNT = "PROCESS_LEADS_LIST_CRAWLER_ERROR_COUNT";
        }

        public sealed class ReprocessLeads
        {
            public static string REPROCESS_LEADS_COUNT = "REPROCESS_LEADS_COUNT";
            public static string REPROCESS_LEADS_COUNT_DURATION = "REPROCESS_LEADS_COUNT_DURATION";
            public static string REPROCESS_LEADS_COUNT_ERROR_COUNT = "REPROCESS_LEADS_COUNT_ERROR_COUNT";
        }

        public sealed class InvalidLeads {
            public static string INVALID_LEADS_TRIGGERED = "INVALID_LEADS_TRIGGERED";
            public static string INVALID_LEADS_METADATA = "INVALID_LEADS_METADATA";
            public static string INVALID_LEADS_DURATION = "INVALID_LEADS_DURATION";
            public static string INVALID_LEADS_ERROR_COUNT = "INVALID_LEADS_ERROR_COUNT";
        }
    }
}
