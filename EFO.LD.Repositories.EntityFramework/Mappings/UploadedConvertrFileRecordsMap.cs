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
    public class UploadedConvertrFileRecordsMap : BaseTrackedMap<UploadedConvertrFileRecords>
    {
        public UploadedConvertrFileRecordsMap() { }
        public override void Configure(EntityTypeBuilder<UploadedConvertrFileRecords> builder)
        {
            builder.ToTable("uploaded_convertr_file_records");

            builder.Property(t => t.UploadedConvertrFileId).HasColumnName("uploaded_convertr_file_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.FormId).HasColumnName("form_id");
            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.JsonResult).HasColumnName("json_result");
            builder.Property(t => t.RecordStatus).HasColumnName("record_status");
            builder.Property(t => t.Remarks).HasColumnName("remarks");
            builder.Property(t => t.UploadedByEmail).HasColumnName("uploaded_by_email");

            base.Configure(builder);
        }
    }
}
