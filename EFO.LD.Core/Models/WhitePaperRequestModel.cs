using System.Collections.Generic;

namespace EFO.LD.Core.Models
{
    public class WhitePaperRequestModel
    {
        public List<int> CampaignIds { get; set; } = new List<int>();
        public List<int> WhitePaperIds { get; set; } = new List<int>();
        public List<int> SiteIds { get; set; } = new List<int>();
        public string WpStatusQuery { get; set; } = string.Empty;
        public long ConvrtrExpiresIn { get; set; }
        public string ConvrtrAccessToken { get; set; }
        public string Username { get; set; }
    }
    public class LandingPageRequestModel
    {
        public List<int> CampaignIds { get; set; } = new List<int>();
        public List<int> LandingPageIds { get; set; } = new List<int>();
        public string ScriptName { get; set; }
    }
    public class WhitePaperDownloadRequestModel
    {
        public int CampaignId { get; set; }
        public int WhitepaperId { get; set;}
        public string Filename { get; set; }
        public string FileExtension { get; set; }
        public string ContentType { get; set; }
    }
}
