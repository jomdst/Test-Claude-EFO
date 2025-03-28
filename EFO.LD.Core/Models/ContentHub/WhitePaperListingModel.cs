using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ContentHub
{
    public class WhitePaperListingModel
    {
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string CampaignStatus { get; set; }
        public DateTime CampaignEndDate { get; set; }
        public List<LandingPageListingModel> LandingPages { get; set; } = new List<LandingPageListingModel> { };
    }

    public class LandingPageListingModel
    {
        public int LandingPageId { get; set; }
        public string Title { get; set; }
        public string WhitePaperLink { get; set; }
        public string ContentHubWhitePaperLinksJson { get; set; }
        public string DDGLinksJson { get; set; }
        public DateTime? LastSyncDateTime { get; set; }
        public string UpdatedBy { get; set; }
    }
}
