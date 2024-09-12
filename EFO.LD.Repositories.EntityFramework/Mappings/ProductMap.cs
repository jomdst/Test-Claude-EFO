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
    public class ProductMap : BaseTrackedMap<Product>
    {
        public ProductMap() { }
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("products");

            builder.Property(t => t.ProductName).HasColumnName("product_name");
            builder.Property(t => t.IsActive).HasColumnName("is_active");

            base.Configure(builder);
        }
    }
}
