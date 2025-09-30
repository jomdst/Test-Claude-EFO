using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Mappings.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFO.LD.Repositories.EntityFramework.Mappings
{
    public class InvalidLeadsBatchJobLogMap : BaseTrackedMap<InvalidLeadsBatchJobLog>
    {
        public InvalidLeadsBatchJobLogMap() { }
        public override void Configure(EntityTypeBuilder<InvalidLeadsBatchJobLog> builder)
        {
            builder.ToTable("invalid_leads_batch_job_logs");

            builder.Property(t => t.StartedAt).HasColumnName("started_at");
            builder.Property(t => t.CompletedAt).HasColumnName("completed_at");
            builder.Property(t => t.CreatedTsStart).HasColumnName("created_ts_start");
            builder.Property(t => t.CreatedTsEnd).HasColumnName("created_ts_end");
            builder.Property(t => t.LeadCount).HasColumnName("lead_count");
            builder.Property(t => t.Status).HasColumnName("job_status");

            base.Configure(builder);
        }
    }

    public class InvalidLeadMap : BaseTrackedMap<InvalidLead>
    {
        public InvalidLeadMap() { }
        public override void Configure(EntityTypeBuilder<InvalidLead> builder)
        {
            builder.ToTable("invalid_leads");

            builder.Property(t => t.LeadId).HasColumnName("lead_id");
            builder.Property(t => t.LeadCreatedAt).HasColumnName("lead_created_at");
            builder.Property(t => t.Publisher).HasColumnName("publisher");
            builder.Property(t => t.PublisherId).HasColumnName("publisher_id");
            builder.Property(t => t.FirstName).HasColumnName("first_name");
            builder.Property(t => t.LastName).HasColumnName("last_name");
            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.PostCode).HasColumnName("post_code");
            builder.Property(t => t.Advertiser).HasColumnName("advertiser");
            builder.Property(t => t.AdvertiserId).HasColumnName("advertiser_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.CampaignName).HasColumnName("campaign_name");
            builder.Property(t => t.QAFlags).HasColumnName("qa_flags");
            builder.Property(t => t.InvalidReasons).HasColumnName("invalid_reasons");
            builder.Property(t => t.InvalidLeadsBatchJobLogId).HasColumnName("invalid_leads_batch_job_log_id");
            builder.Property(t => t.Version).HasColumnName("version");
            builder.Property(t => t.CurrentVersion).HasColumnName("current_version");

            base.Configure(builder);
        }
    }

    public class InvalidProcessorJobLeadMap : BaseTrackedMap<InvalidProcessorJobLead>
    {
        public InvalidProcessorJobLeadMap() { }
        public override void Configure(EntityTypeBuilder<InvalidProcessorJobLead> builder)
        {
            builder.ToTable("invalid_processor_job_leads");

            builder.Property(t => t.ProcessorJobLeadId).HasColumnName("processor_job_lead_id");
            builder.Property(t => t.CreatedTs).HasColumnName("created_ts");
            builder.Property(t => t.LeadId).HasColumnName("lead_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.Message).HasColumnName("message");
            builder.Property(t => t.ProcessorJobId).HasColumnName("processor_job_id");
            builder.Property(t => t.CampaignJobLabel).HasColumnName("campaign_job_label");
            builder.Property(t => t.InvalidLeadsBatchJobLogId).HasColumnName("invalid_leads_batch_job_log_id");

            base.Configure(builder);
        }
    }
}
