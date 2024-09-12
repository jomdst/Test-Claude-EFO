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
    public class GroupMap : BaseTrackedMap<Group>
    {
        public GroupMap() { }
        public override void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable("groups");

            builder.Property(t => t.GroupName).HasColumnName("group_name");
            builder.Property(t => t.IsActive).HasColumnName("is_active");

            base.Configure(builder);
        }
    }
}
