using EFO.LD.Repositories.EntityFramework.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Mappings.Base
{
    public abstract class BaseTrackedMap<T> : BaseMap<T> where T : BaseTracked
    {
        public override void Configure(EntityTypeBuilder<T> builder)
        {
            base.Configure(builder);

            builder.Property(t => t.CreatedOn).HasColumnName("created_on");
            builder.Property(t => t.CreatedBy).HasColumnName("created_by");
            builder.Property(t => t.UpdatedOn).HasColumnName("updated_on");
            builder.Property(t => t.UpdatedBy).HasColumnName("updated_by");
        }
    }
}
