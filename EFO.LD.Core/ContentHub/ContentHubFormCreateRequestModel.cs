using System.Collections.Generic;
using EFO.LD.Core.Models;

namespace EFO.LD.Core.ContentHub
{
    public class ContentHubFormCreateRequestModel
    {
        public int SiteId { get; set; }
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public int LandingPageId { get; set; }
        public int FormId { get; set; }
        public List<FormField> FormFields { get; set; }
        public string WhitePaperLink { get; set; }
    }
}
