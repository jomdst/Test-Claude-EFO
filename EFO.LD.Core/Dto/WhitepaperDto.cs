using System;

namespace EFO.LD.Core.Dto
{
    public class WhitepaperDto
    {
        public long Id { get; set; }
        public int WhitepaperId { get; set; }
        public int CampaignId { get; set; }
        public string Title { get; set; }
        public short[] SiteIds { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
