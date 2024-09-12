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
    public class RoleMap : BaseTrackedMap<Role>
    {
        public RoleMap() { }
        public override void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("roles");

            builder.Property(t => t.RoleName).HasColumnName("role_name");
            builder.Property(t => t.IsActive).HasColumnName("is_active");

            base.Configure(builder);
        }
    }
}
