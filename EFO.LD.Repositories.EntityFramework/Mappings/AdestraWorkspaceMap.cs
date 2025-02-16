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
    public class AdestraWorkspaceMap : BaseTrackedMap<AdestraWorkspace>
    {
        public AdestraWorkspaceMap() { }
        public override void Configure(EntityTypeBuilder<AdestraWorkspace> builder)
        {
            builder.ToTable("adestra_workspaces");

            builder.Property(t => t.SiteName).HasColumnName("site_name");
            builder.Property(t => t.WorkspaceId).HasColumnName("workspace_id");
            builder.Property(t => t.WorkspaceName).HasColumnName("workspace_name");
            builder.Property(t => t.WorkspaceDescription).HasColumnName("workspace_description");
            builder.Property(t => t.OwnerUserId).HasColumnName("owner_user_id");
            builder.Property(t => t.IsActive).HasColumnName("is_active");

            base.Configure(builder);
        }
    }
}
