using EFO.LD.Repositories.EntityFramework.Entities.Base;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class Whitepaper : BaseTracked
    {
        public long Id { get; set; }
        public int WhitepaperId { get; set; }
        public int CampaignId { get; set; }
        public string Title { get; set; }
        public short SiteId { get; set; }
    }
}
