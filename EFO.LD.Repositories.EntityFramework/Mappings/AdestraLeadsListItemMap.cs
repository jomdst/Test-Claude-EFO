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
    public class AdestraLeadsListItemMap : BaseTrackedMap<AdestraLeadsListItem>
    {
        public AdestraLeadsListItemMap() { }
        public override void Configure(EntityTypeBuilder<AdestraLeadsListItem> builder)
        {
            builder.ToTable("adestra_leads_list_items");

            builder.Property(t => t.LeadsListHeaderId).HasColumnName("leads_list_header_id");
            builder.Property(t => t.ListId).HasColumnName("list_id");
            builder.Property(t => t.ContactId).HasColumnName("contact_id");
            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.FirstName).HasColumnName("first_name");
            builder.Property(t => t.LastName).HasColumnName("last_name");
            builder.Property(t => t.WorkspaceId).HasColumnName("workspace_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.LaunchId).HasColumnName("launch_id");

            base.Configure(builder);
        }
    }
}
