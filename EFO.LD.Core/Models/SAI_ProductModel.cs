using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class SAI_ProductModel : BaseTrackedModel
    {
        public string StripeProductId { get; set; }
        public string StripeProductName { get; set; }
        public string StripeProductDescription { get; set; }
        public bool IsWebhook { get; set; }
    }
}
