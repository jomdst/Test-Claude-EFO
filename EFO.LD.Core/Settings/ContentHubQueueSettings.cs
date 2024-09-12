using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Settings
{
    public class ContentHubQueueSettings : IContentHubQueueSettings
    {
        public string ProcessCampaignQueueUrl { get; set; }
        public string SaveWhitePaperFileQueueUrl { get; set; }
        public string QueueRegion { get; set; }
        public string CampaignDistributorUrl { get; set; }
        public string WhitePaperDistributorUrl { get; set; }
        public string WhitePaperScriptDistQueueUrl { get; set; }
        public string CampaignScriptDistQueueUrl { get; set; }
        public string WhitePaperDistributorDLQUrl { get; set; }
        public string CampaignDistributorDLQUrl { get; set; }
    }
}
