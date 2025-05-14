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
    public class AdestraLeadsListHeaderMap : BaseTrackedMap<AdestraLeadsListHeader>
    {
        public AdestraLeadsListHeaderMap() { }
        public override void Configure(EntityTypeBuilder<AdestraLeadsListHeader> builder)
        {
            builder.ToTable("adestra_leads_list_header");

            builder.Property(t => t.TableId).HasColumnName("table_id");
            builder.Property(t => t.ListId).HasColumnName("list_id");
            builder.Property(t => t.ListName).HasColumnName("list_name");
            builder.Property(t => t.ListDescription).HasColumnName("list_description");
            builder.Property(t => t.ListCount).HasColumnName("list_count");
            builder.Property(t => t.ListType).HasColumnName("list_type");
            builder.Property(t => t.ExpiryPeriod).HasColumnName("expiry_period");
            builder.Property(t => t.WorkspaceId).HasColumnName("workspace_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.OwnerUserId).HasColumnName("owner_user_id");

            base.Configure(builder);
        }
    }
}
