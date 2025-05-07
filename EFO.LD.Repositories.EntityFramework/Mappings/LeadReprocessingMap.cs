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
    public class LeadReprocessingMap : BaseTrackedMap<LeadReprocessing>
    {
        public LeadReprocessingMap() { }
        public override void Configure(EntityTypeBuilder<LeadReprocessing> builder)
        {
            builder.ToTable("lead_reprocessing");

            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.FormId).HasColumnName("form_id");
            builder.Property(t => t.Cq1Response).HasColumnName("cq1_response");
            builder.Property(t => t.Cq2Response).HasColumnName("cq2_Response");
            builder.Property(t => t.FilePath).HasColumnName("file_path");
            builder.Property(t => t.IsWordpressRecord).HasColumnName("is_wordpress_record");
            builder.Property(t => t.IsReprocessed).HasColumnName("is_reprocessed");
            builder.Property(t => t.PublisherCreatedDate).HasColumnName("publisher_created_date__c");
            builder.Property(t => t.LinkUrl).HasColumnName("link_url");

            base.Configure(builder);
        }
    }
}
