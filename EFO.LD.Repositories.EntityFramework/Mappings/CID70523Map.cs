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
    public class CID70523Map : CampaignBaseMap<CID70523>
    {
        public CID70523Map() 
        {
        
        }

        public override void Configure(EntityTypeBuilder<CID70523> builder)
        {

            builder.ToTable("cid_70523");

            builder.Property(e => e.JobLevel).HasColumnName("job_level_c");
            builder.Property(e => e.JobFunction).HasColumnName("job_function_c");
            builder.Property(e => e.AssetDownloaded).HasColumnName("asset_downloaded__c");
            builder.Property(e => e.PublisherCreatedDate).HasColumnName("publisher_created_date__c");
            builder.Property(e => e.CqResponse1).HasColumnName("cq_response1__c");
            builder.Property(e => e.TitleValidation).HasColumnName("title_validation__c");
            builder.Property(e => e.CqResponse2).HasColumnName("cq_response2__c");
            builder.Property(e => e.WhitePaper).HasColumnName("whitepaper");
            builder.Property(e => e.LinkedinUrl).HasColumnName("linkedinurl_c");
            builder.Property(e => e.PromotionType).HasColumnName("promotion_type__c");

            base.Configure(builder);
        }
    }
}
