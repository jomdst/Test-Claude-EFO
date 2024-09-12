using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Mappings.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFO.LD.Repositories.EntityFramework.Mappings
{
    public class SAI_UserMap : BaseTrackedMap<SAI_User>
    {
        public SAI_UserMap() { }
        public override void Configure(EntityTypeBuilder<SAI_User> builder)
        {
            builder.ToTable("sai_users");

            builder.Property(t => t.Email).HasColumnName("email");
            builder.Property(t => t.FirstName).HasColumnName("first_name");
            builder.Property(t => t.MiddleName).HasColumnName("middle_name");
            builder.Property(t => t.LastName).HasColumnName("last_name");
            builder.Property(t => t.StripeCustomerId).HasColumnName("stripe_customer_id");
            builder.Property(t => t.StripeProductId).HasColumnName("stripe_product_id");
            builder.Property(t => t.StripeSubscriptionId).HasColumnName("stripe_subscription_id");
            builder.Property(t => t.StripeSubscriptionStatus).HasColumnName("stripe_subscription_status");
            builder.Property(t => t.StripeInvoiceId).HasColumnName("stripe_invoice_id");
            builder.Property(t => t.StripeEvent).HasColumnName("stripe_event");
            builder.Property(t => t.HivebriteUserId).HasColumnName("hivebrite_user_id");
            builder.Property(t => t.HivebriteRoleId).HasColumnName("hivebrite_role_id");
            builder.Property(t => t.HivebriteGroupId).HasColumnName("hivebrite_group_id");
            builder.Property(t => t.SiteUrl).HasColumnName("site_url");

            base.Configure(builder);
        }
    }
}
