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
    public class UserGroupMappingMap : BaseMap<UserGroupMapping>
    {
        public UserGroupMappingMap() { }

        public override void Configure(EntityTypeBuilder<UserGroupMapping> builder)
        {
            builder.ToTable("user_group_mappings");

            builder.Property(t => t.GroupdId).HasColumnName("group_id");
            builder.Property(t => t.UserId).HasColumnName("user_id");
            builder.Property(t => t.OrgId).HasColumnName("org_id");

            base.Configure(builder);
        }
    }
}
