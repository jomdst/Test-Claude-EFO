using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Lambda.Base.Settings
{
    public class QueueSettings : IQueueSettings
    {
        public string QueueURL { get; set; }
        public string QueueRegion { get; set; }
        public string CampaignDistributorUrl { get; set; }
        public string WhitePaperDistributorUrl { get; set; }
        public string WhitePaperHandlerUrl { get; set; }
    }
}
