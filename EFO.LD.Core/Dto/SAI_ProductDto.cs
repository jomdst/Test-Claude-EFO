using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class SAI_ProductDto : BaseTrackedDto
    {
        public string StripeProductId { get; set; }
        public string StripeProductName { get; set; }
        public string StripeProductDescription { get; set; }
        public bool IsWebhook { get; set; }
    }
}
