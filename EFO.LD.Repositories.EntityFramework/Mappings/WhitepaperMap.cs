using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Mappings.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFO.LD.Repositories.EntityFramework.Mappings
{
    public class WhitepaperMap : BaseTrackedMap<Whitepaper>
    {
        public WhitepaperMap() { }

        public override void Configure(EntityTypeBuilder<Whitepaper> builder)
        {
            builder.ToTable("whitepapers");

            builder.Property(t => t.WhitepaperId).HasColumnName("whitepaper_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.Title).HasColumnName("title");
            builder.Property(t => t.SiteId).HasColumnName("site_id");

            base.Configure(builder);
        }
    }
}
