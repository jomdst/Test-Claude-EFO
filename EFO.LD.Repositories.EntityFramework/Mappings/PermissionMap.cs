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
    public class PermissionMap : BaseTrackedMap<Permission>
    {
        public PermissionMap() { }
        public override void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("permissions");

            builder.Property(t => t.PermissionName).HasColumnName("permission_name");
            builder.Property(t => t.ProductId).HasColumnName("product_id");
            builder.Property(t => t.IsActive).HasColumnName("is_active");

            base.Configure(builder);
        }
    }
}
