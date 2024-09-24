using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Lambda.Base.Settings
{
    public interface IQueueSettings
    {
        string QueueURL { get; set; }
        string QueueRegion { get; set; }
        string CampaignDistributorUrl { get; set; }
        string WhitePaperDistributorUrl { get; set; }
        string WhitePaperHandlerUrl { get; set; }
    }
}
