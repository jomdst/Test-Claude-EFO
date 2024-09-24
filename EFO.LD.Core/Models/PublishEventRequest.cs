using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class PublishEventRequest
    {
        public PublishEventRequest()
        {
            Entries = new List<PublishEventRequestEntry>();
        }

        public List<PublishEventRequestEntry> Entries { get; private set; }
    }

    public class PublishEventRequestEntry
    {
        public string Detail { get; set; }
        public DateTime Time { get; set; }
        //public string EventBusName { get; set; }
        //public string DetailType { get; set; }
        //public string Source { get; set; }
    }

    public class PublishEventResponse
    {
    }
}
