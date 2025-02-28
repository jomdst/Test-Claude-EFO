using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class EntryResultModel
    {
        public int CampaignId { get; set; }
        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }
        [JsonProperty(PropertyName = "form_id")]
        public int? FormId { get; set; }
        [JsonProperty(PropertyName = "publisher_created_date__c")]
        public DateTime? PublisherCreatedDate { get; set; }
        public string JsonResult { get; set; }
    }
}
