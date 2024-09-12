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
    public class SAI_ProductMap : BaseTrackedMap<SAI_Product>
    {
        public SAI_ProductMap() { }
        public override void Configure(EntityTypeBuilder<SAI_Product> builder)
        {
            builder.ToTable("sai_products");

            builder.Property(t => t.StripeProductId).HasColumnName("stripe_product_id");
            builder.Property(t => t.StripeProductName).HasColumnName("stripe_product_name");
            builder.Property(t => t.StripeProductDescription).HasColumnName("stripe_product_description");
            builder.Property(t => t.IsWebhook).HasColumnName("is_webhook");

            base.Configure(builder);
        }
    }
}
