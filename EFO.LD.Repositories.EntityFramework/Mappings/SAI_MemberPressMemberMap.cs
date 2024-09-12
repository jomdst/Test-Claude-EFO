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
    public class SAI_MemberPressMemberMap : BaseTrackedMap<SAI_MemberPressMember>
    {
        public SAI_MemberPressMemberMap() { }
        public override void Configure(EntityTypeBuilder<SAI_MemberPressMember> builder)
        {
            builder.ToTable("sai_memberpress_members");

            builder.Property(t => t.MemberId).HasColumnName("member_id");
            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.FirstName).HasColumnName("first_name");
            builder.Property(t => t.LastName).HasColumnName("last_name");
            builder.Property(t => t.MembershipId).HasColumnName("membership_id");
            builder.Property(t => t.MembershipTitle).HasColumnName("membership_title");
            builder.Property(t => t.EventType).HasColumnName("event_type");
            builder.Property(t => t.MemberSubscriptionId).HasColumnName("member_subs_id");
            builder.Property(t => t.SubscriptionKey).HasColumnName("subscription_key");
            builder.Property(t => t.HivebriteUserId).HasColumnName("hivebrite_user_id");
            builder.Property(t => t.HivebriteRoleId).HasColumnName("hivebrite_role_id");
            builder.Property(t => t.HivebriteGroupId).HasColumnName("hivebrite_group_id");

            base.Configure(builder);
        }
    }
}
