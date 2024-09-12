using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IContentHubQueueSettings
    {
        string ProcessCampaignQueueUrl { get; set; }
        string SaveWhitePaperFileQueueUrl { get; set; }
        string QueueRegion { get; set; }
        string CampaignDistributorUrl { get; set; }
        string WhitePaperDistributorUrl { get; set; }
        string WhitePaperScriptDistQueueUrl { get; set; }
        string CampaignScriptDistQueueUrl { get; set; }
        string WhitePaperDistributorDLQUrl { get; set; }
        string CampaignDistributorDLQUrl { get; set; }
    }
}
