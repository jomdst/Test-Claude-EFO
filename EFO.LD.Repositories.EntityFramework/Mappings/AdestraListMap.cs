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
    public class AdestraListMap : BaseTrackedMap<AdestraList>
    {
        public AdestraListMap() { }
        public override void Configure(EntityTypeBuilder<AdestraList> builder)
        {
            builder.ToTable("adestra_lists");

            builder.Property(t => t.Page).HasColumnName("page");
            builder.Property(t => t.Take).HasColumnName("take");
            builder.Property(t => t.Skip).HasColumnName("skip");
            builder.Property(t => t.LastId).HasColumnName("last_id");
            builder.Property(t => t.PageResult).HasColumnName("page_result");
            builder.Property(t => t.JsonResult).HasColumnName("json_result");

            base.Configure(builder);
        }
    }
}
