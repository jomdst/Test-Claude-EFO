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
    public class WPSettingMap : BaseTrackedMap<WPSetting>
    {
        public WPSettingMap() { }
        public override void Configure(EntityTypeBuilder<WPSetting> builder)
        {
            builder.ToTable("wp_settings");

            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.EntryPayloadInSeconds).HasColumnName("entry_payload_in_seconds");
            builder.Property(t => t.STEnabled).HasColumnName("st_enabled");
            builder.Property(t => t.EGEnabled).HasColumnName("eg_enabled");
            builder.Property(t => t.TTIEnabled).HasColumnName("tti_enabled");
            builder.Property(t => t.IsConvertrEnabled).HasColumnName("is_convertr_enabled");
            builder.Property(t => t.IsReprocessedEnabled).HasColumnName("is_reprocessed_enabled");
            builder.Property(t => t.ReprocessedFetchSize).HasColumnName("reprocessed_fetch_size");
            builder.Property(t => t.ReprocessedMaxSize).HasColumnName("reprocessed_max_size");
            builder.Property(t => t.ApproximateReceiveCount).HasColumnName("approximate_receive_count");

            base.Configure(builder);
        }
    }
}
