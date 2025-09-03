using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Mappings.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFO.LD.Repositories.EntityFramework.Mappings
{
    public class LeadAutoUploadMap : BaseTrackedMap<LeadAutoUpload>
    {
        public LeadAutoUploadMap() { }
        public override void Configure(EntityTypeBuilder<LeadAutoUpload> builder)
        {
            builder.ToTable("lead_auto_upload");
         
            builder.Property(t => t.CampaignId).HasColumnName("campaignId");
            builder.Property(t => t.FormId).HasColumnName("formId");
            builder.Property(t => t.Active).HasColumnName("active");
            builder.Property(t => t.StartDate).HasColumnName("start_date");
            builder.Property(t => t.EndDate).HasColumnName("end_date");
            builder.Property(t => t.CronSchedule).HasColumnName("cron_schedule");
            builder.Property(t => t.TotalOrder).HasColumnName("total_order");
            builder.Property(t => t.PublishedBy).HasColumnName("published_by");
            builder.Property(t => t.CampaignDomainLimit).HasColumnName("campaign_domain_limit");
            


            base.Configure(builder);
        }
    }

    public class LeadAutoUploadRecordsMap : BaseTrackedMap<LeadAutoUploadRecords>
    {
        public LeadAutoUploadRecordsMap() { }
        public override void Configure(EntityTypeBuilder<LeadAutoUploadRecords> builder)
        {
            builder.ToTable("lead_auto_upload_records");

            builder.Property(t => t.LeadAutoUploadId).HasColumnName("lead_auto_upload_id");
            builder.Property(t => t.Action).HasColumnName("action");
            builder.Property(t => t.Result).HasColumnName("result");
            builder.Property(t => t.Remarks).HasColumnName("remarks");
            builder.Property(t => t.LeadsInQueue).HasColumnName("leads_in_queue");
            builder.Property(t => t.Invalid).HasColumnName("invalid");
            builder.Property(t => t.Valid).HasColumnName("valid");
            builder.Property(t => t.TotalPublished).HasColumnName("total_published");
            builder.Property(t => t.TotalOrder).HasColumnName("total_order");
            builder.Property(t => t.UpdatedByUser).HasColumnName("updated_by_user");

            builder.HasOne(t => t.LeadAutoUpload)
                .WithMany(t => t.LeadAutoUploadRecords)
                .HasForeignKey(t => t.LeadAutoUploadId);               

            base.Configure(builder);
        }
    }
}
