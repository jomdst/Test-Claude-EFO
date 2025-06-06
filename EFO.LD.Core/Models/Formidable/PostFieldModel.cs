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
        public string Cq1 { get; set; }

        [JsonProperty(PropertyName = "cq_response2__c")]
        public string Cq2 { get; set; }

        [JsonProperty(PropertyName = "publisher_created_date__c")]
        public DateTime PublisherCreatedDate { get; set; }

        [JsonProperty(PropertyName = "asset_downloaded__c")]
        public string AssetDownloaded { get; set; }

        [JsonProperty(PropertyName = "link_url")]
        public string LinkUrl { get; set; }

        [JsonProperty(PropertyName = "second_touch_timestamp__c")]
        public DateTime? SecondTouchTimestamp { get; set; }
    }
}
