using EFO.LD.Repositories.EntityFramework.Entities.Base;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class SAI_User : BaseTracked
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string StripeCustomerId { get; set; }
        public string StripeProductId { get; set; }
        public string StripeSubscriptionId { get; set; }
        public string StripeSubscriptionStatus { get; set; }
        public string StripeInvoiceId { get; set; }
        public string StripeEvent { get; set; }
        public long HivebriteUserId { get; set; }
        public long HivebriteRoleId { get; set; }
        public long HivebriteGroupId { get; set; }
        public string SiteUrl { get; set; }
    }
}
