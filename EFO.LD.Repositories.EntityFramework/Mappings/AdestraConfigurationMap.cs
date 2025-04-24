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
    public class AdestraConfigurationMap : BaseTrackedMap<AdestraConfiguration>
    {
        public AdestraConfigurationMap() { }
        public override void Configure(EntityTypeBuilder<AdestraConfiguration> builder)
        {
            builder.ToTable("adestra_configurations");

            builder.Property(t => t.EventLastId).HasColumnName("event_last_id");
            builder.Property(t => t.Take).HasColumnName("take");
            builder.Property(t => t.Skip).HasColumnName("skip");
            builder.Property(t => t.PageResult).HasColumnName("page_result");
            builder.Property(t => t.JsonResult).HasColumnName("json_result");

            base.Configure(builder);
        }
    }
}
