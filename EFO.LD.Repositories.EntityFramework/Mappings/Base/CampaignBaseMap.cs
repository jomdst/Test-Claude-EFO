using EFO.LD.Repositories.EntityFramework.Entities.Base;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Mappings.Base
{
    public abstract class CampaignBaseMap<T> : IEntityTypeConfiguration<T> where T : CampaignBaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id).HasColumnName("id");
            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.FirstName).HasColumnName("firstName");
            builder.Property(t => t.LastName).HasColumnName("lastName");
            builder.Property(t => t.Address).HasColumnName("address");
            builder.Property(t => t.Country).HasColumnName("country");
            builder.Property(t => t.City).HasColumnName("city");
            builder.Property(t => t.State).HasColumnName("state");
            //builder.Property(t => t.Province).HasColumnName("province");
            builder.Property(t => t.PostCode).HasColumnName("postcode");
            builder.Property(t => t.Telephone).HasColumnName("telephone");
            builder.Property(t => t.CompanyName).HasColumnName("companyname");
            builder.Property(t => t.CompanySize).HasColumnName("companysize");
            builder.Property(t => t.CompanyRevenue).HasColumnName("companyrevenue");
            builder.Property(t => t.Industry).HasColumnName("industry");
            builder.Property(t => t.JobTitle).HasColumnName("jobtitle");

        }
    }
}
