using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LeadDownloadDetailsModel : BaseTrackedModel
    {
        public string Email { get; set; }
        public int SiteId { get; set; }
        public string SiteName { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public DateTime DateDownloaded { get; set; }
        public string AssetDownloaded { get; set; }
        public string Url { get; set; }
        public string IPAddress { get; set; }
    }
}
