using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Mappings.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Mappings
{
    public class LeadDownloadDetailsMap : BaseTrackedMap<LeadDownloadDetails>
    {
        public LeadDownloadDetailsMap() { }
        public override void Configure(EntityTypeBuilder<LeadDownloadDetails> builder)
        {
            builder.ToTable("lead_download_details");

            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.SiteId).HasColumnName("site_id");
            builder.Property(t => t.SiteName).HasColumnName("site_name");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.FormId).HasColumnName("form_id");
            builder.Property(t => t.DateDownloaded).HasColumnName("date_downloaded");
            builder.Property(t => t.AssetDownloaded).HasColumnName("asset_downloaded");
            builder.Property(t => t.Url).HasColumnName("url");
            builder.Property(t => t.IPAddress).HasColumnName("ip_address");

            base.Configure(builder);
        }
    }
}
