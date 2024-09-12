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
    public class SAI_SiteUrlMap : BaseTrackedMap<SAI_SiteUrl>
    {
        public SAI_SiteUrlMap() { }
        public override void Configure(EntityTypeBuilder<SAI_SiteUrl> builder)
        {
            builder.ToTable("sai_site_urls");

            builder.Property(t => t.SiteUrl).HasColumnName("site_url");

            base.Configure(builder);
        }
    }
}
