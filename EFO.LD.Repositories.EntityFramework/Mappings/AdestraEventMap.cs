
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
    public class AdestraEventMap : BaseTrackedMap<AdestraEvent>
    {
        public AdestraEventMap() { }
        public override void Configure(EntityTypeBuilder<AdestraEvent> builder)
        {
            builder.ToTable("adestra_events");

            builder.Property(t => t.LeadListItemId).HasColumnName("lead_list_item_id");
            builder.Property(t => t.WorkspaceId).HasColumnName("workspace_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.LaunchId).HasColumnName("launch_id");
            builder.Property(t => t.ContactId).HasColumnName("contact_id");
            builder.Property(t => t.EventType).HasColumnName("event_type");            
            builder.Property(t => t.TimeStamp).HasColumnName("time_stamp");
            builder.Property(t => t.LinkUrl).HasColumnName("link_url");


            base.Configure(builder);
        }
    }
}
