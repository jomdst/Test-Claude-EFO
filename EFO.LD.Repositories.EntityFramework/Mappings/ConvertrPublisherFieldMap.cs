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
    public class ConvertrPublisherFieldMap : BaseTrackedMap<ConvertrPublisherField>
    {
        public ConvertrPublisherFieldMap() { }
        public override void Configure(EntityTypeBuilder<ConvertrPublisherField> builder)
        {
            builder.ToTable("convertr_publisher_fields");

            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.FormId).HasColumnName("form_id");
            builder.Property(t => t.FormName).HasColumnName("form_name");
            builder.Property(t => t.FormFields).HasColumnName("form_fields");

            base.Configure(builder);
        }
    }
}
