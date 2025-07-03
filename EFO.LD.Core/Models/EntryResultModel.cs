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
        public int WorkspaceId { get; set; }

        public int CampaignId { get; set; }

        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

        [JsonProperty(PropertyName = "form_id")]
        public int? FormId { get; set; }

        [JsonProperty(PropertyName = "publisher_created_date__c")]
        public DateTime? PublisherCreatedDate { get; set; }

        [JsonProperty(PropertyName = "asset_downloaded__c")]
        public string AssetDownloaded { get; set; }

        [JsonProperty(PropertyName = "link_url")]
        public string LinkUrl { get; set; }

        [JsonProperty(PropertyName = "cq_response1__c")]
        public string Cq1Response { get; set; }

        [JsonProperty(PropertyName = "cq_response2__c")]
        public string Cq2Response { get; set; }

        [JsonProperty(PropertyName = "second_touch_asset__c")]
        public string SecondTouchAsset { get; set; }

        [JsonProperty(PropertyName = "second_touch_timestamp__c")]
        public DateTime? SecondTouchTimestamp { get; set; }

        public Dictionary<string, string> CustomQuestionReponses { get; set; }

        public string JsonResult { get; set; }
        public bool? IsReprocessedLead { get; set; }
    }
}
