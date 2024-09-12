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
    public class OrganizationMap : BaseTrackedMap<Organization>
    {
        public OrganizationMap() { }
        public override void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("organizations");

            builder.Property(t => t.OrgName).HasColumnName("org_name");
            builder.Property(t => t.IsActive).HasColumnName("is_active");
            builder.Property(t => t.IsPublic).HasColumnName("is_public");

            base.Configure(builder);
        }
    }
}
