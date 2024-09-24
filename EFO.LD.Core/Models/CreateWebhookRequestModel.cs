using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreateWebhookRequestModel
    {
        public string ApiEndpoint { get; set; }
        public IEnumerable<string> Events { get; set; }
    }
}
