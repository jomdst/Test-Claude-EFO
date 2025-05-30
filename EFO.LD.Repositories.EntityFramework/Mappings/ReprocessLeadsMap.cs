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
    public class ReprocessLeadsMap : BaseTrackedMap<ReprocessLeads>
    {
        public ReprocessLeadsMap() { }
        public override void Configure(EntityTypeBuilder<ReprocessLeads> builder)
        {
            builder.ToTable("reprocess_leads");

            builder.Property(t => t.LeadsListHeaderId).HasColumnName("leads_list_header_id");
            builder.Property(t => t.CampaignId).HasColumnName("campaign_id");
            builder.Property(t => t.WorkspaceId).HasColumnName("workspace_id");
            builder.Property(t => t.TableId).HasColumnName("table_id");
            builder.Property(t => t.ListId).HasColumnName("list_id");
            builder.Property(t => t.ListName).HasColumnName("list_name");
            builder.Property(t => t.ListCount).HasColumnName("list_count");

            base.Configure(builder);
        }
    }
}
