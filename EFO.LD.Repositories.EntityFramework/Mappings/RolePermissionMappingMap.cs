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
    public class RolePermissionMappingMap : BaseMap<RolePermissionMapping>
    {
        public RolePermissionMappingMap() { }

        public override void Configure(EntityTypeBuilder<RolePermissionMapping> builder)
        {
            builder.ToTable("role_permission_mappings");

            builder.Property(t => t.PermissionId).HasColumnName("permission_id");
            builder.Property(t => t.RoleId).HasColumnName("role_id");

            base.Configure(builder);
        }
    }
}
