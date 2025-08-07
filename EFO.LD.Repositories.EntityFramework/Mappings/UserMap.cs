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
    public class UserMap : BaseTrackedMap<User>
    {
        public UserMap() { }
        public override void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.Property(t => t.FirstName).HasColumnName("first_name");
            builder.Property(t => t.LastName).HasColumnName("last_name");
            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.MobileNumber).HasColumnName("mobile_number");
            builder.Property(t => t.ProviderType).HasColumnName("provider_type");
            builder.Property(t => t.ProviderTypeName).HasColumnName("provider_type_name");
            builder.Property(t => t.MobileNumber).HasColumnName("mobile_number");
            builder.Property(t => t.IsPasswordResetRequired).HasColumnName("is_password_reset_required");
            builder.Property(t => t.IsActive).HasColumnName("is_active");
            builder.Property(t => t.IsLocked).HasColumnName("is_locked");

            base.Configure(builder);
        }
    }
}
