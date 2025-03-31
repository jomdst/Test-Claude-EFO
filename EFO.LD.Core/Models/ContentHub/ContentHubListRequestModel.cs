using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ContentHub
{
    public class ContentHubListRequestModel : BaseListRequestModel
    {
        public int CampaignId { get; set; }
        public List<int> CampaignIds { get; set; } = new List<int>();
        public string CampaignName { get; set; }
        public int WhitePaperId { get; set; }
        public List<int> WhitePaperIds { get; set; } = new List<int>();
        public int LandingPageId { get; set; }
        public int SiteId { get; set; }
        public int CompanyId { get; set; }
        public List<int> CompanyIds { get; set; } = new List<int>();
        public string CompanyName { get; set; }
        public string Title { get; set; }
        public string BatchId { get; set; }
        public List<int> StatusIds { get; set; } = new List<int>();
    }
}
