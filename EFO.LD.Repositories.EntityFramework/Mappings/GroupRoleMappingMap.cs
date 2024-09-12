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
    public class GroupRoleMappingMap : BaseMap<GroupRoleMapping>
    {
        public GroupRoleMappingMap() { }

        public override void Configure(EntityTypeBuilder<GroupRoleMapping> builder)
        {
            builder.ToTable("group_role_mappings");

            builder.Property(t => t.UserGroupMappingId).HasColumnName("user_group_mapping_id");
            builder.Property(t => t.RoleId).HasColumnName("role_id");

            base.Configure(builder);
        }
    }
}
