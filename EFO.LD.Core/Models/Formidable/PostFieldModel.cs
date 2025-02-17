using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Formidable
{
    public class PostFieldModel
    {
        [JsonProperty(PropertyName = "form_id")]
        public string FormId { get; set; }

        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

        [JsonProperty(PropertyName = "firstname")]
        public string FirstName { get; set; }

        [JsonProperty(PropertyName = "lastname")]
        public string LastName { get; set; }

        [JsonProperty(PropertyName = "cq_response1__c")]
        public string cq1 { get; set; }

        [JsonProperty(PropertyName = "cq_response1__c")]
        public string cq2 { get; set; }
    }
}
