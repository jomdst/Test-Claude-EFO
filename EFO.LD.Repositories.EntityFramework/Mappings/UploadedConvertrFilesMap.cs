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
    public  class UploadedConvertrFilesMap : BaseTrackedMap<UploadedConvertrFiles>
    {
        public UploadedConvertrFilesMap() { }
        public override void Configure(EntityTypeBuilder<UploadedConvertrFiles> builder)
        {
            builder.ToTable("uploaded_convertr_files");

            builder.Property(t => t.FileName).HasColumnName("filename");
            builder.Property(t => t.Label).HasColumnName("label");
            builder.Property(t => t.Tag).HasColumnName("tag");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.FormId).HasColumnName("form_id");
            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.UploadedStatus).HasColumnName("uploaded_status");
            builder.Property(t => t.TotalLeadsCount).HasColumnName("total_leads_count");
            builder.Property(t => t.SuccessfulLeadsCount).HasColumnName("successful_leads_count");
            builder.Property(t => t.SuccessfulLeadsFileName).HasColumnName("successful_leads_filename");
            builder.Property(t => t.FailedLeadsCount).HasColumnName("failed_leads_count");
            builder.Property(t => t.FailedLeadsFileName).HasColumnName("failed_leads_filename");

            base.Configure(builder);
        }
    }
}
