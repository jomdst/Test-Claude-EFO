using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class SAI_Product : BaseTracked
    {
        public string StripeProductId { get; set; }
        public string StripeProductName { get; set; }
        public string StripeProductDescription { get; set; }
        public bool IsWebhook { get; set; }
    }
}
