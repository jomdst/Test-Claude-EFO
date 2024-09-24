using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Stripe
{
    public class StripeSubscriptionRequestModel
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string ProductId { get; set; }
        public string PlanPriceId { get; set; }
        public bool IsFreeTrial { get; set; }
        public DateTime? TrialEnd { get; set; }
        public int? TrialPeriodDays { get; set; }
    }
}
