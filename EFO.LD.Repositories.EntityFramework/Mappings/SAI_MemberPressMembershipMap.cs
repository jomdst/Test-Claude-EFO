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
    public class SAI_MemberPressMembershipMap : BaseTrackedMap<SAI_MemberPressMembership>
    {
        public SAI_MemberPressMembershipMap() { }
        public override void Configure(EntityTypeBuilder<SAI_MemberPressMembership> builder)
        {
            builder.ToTable("sai_memberpress_memberships");

            builder.Property(t => t.MembershipId).HasColumnName("membership_id");
            builder.Property(t => t.MembershipTitle).HasColumnName("membership_title");
            builder.Property(t => t.MembershipStatus).HasColumnName("membership_status");
            builder.Property(t => t.IsFreeTrial).HasColumnName("is_free_trial");
            builder.Property(t => t.IsBulkUpload).HasColumnName("is_bulk_upload");

            base.Configure(builder);
        }
    }
}
