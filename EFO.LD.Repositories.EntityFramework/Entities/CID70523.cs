using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class CID70523 : CampaignBaseEntity
    {
        [JsonPropertyName("job_level_c")]
        public string JobLevel { get; set; }
        [JsonPropertyName("job_function_c")]
        public string JobFunction { get; set; }
        [JsonPropertyName("asset_downloaded__c")]
        public string AssetDownloaded { get; set; }
        [JsonPropertyName("publisher_created_date__c")]
        public string PublisherCreatedDate { get; set; }
        [JsonPropertyName("cq_response1__c")]
        public string CqResponse1 { get; set; }
        [JsonPropertyName("title_validation__c")]
        public string TitleValidation { get; set; }
        [JsonPropertyName("cq_response2__c")]
        public string CqResponse2 { get; set; }
        [JsonPropertyName("whitepaper")]
        public string WhitePaper { get; set; }
        [JsonPropertyName("linkedinurl_c")]
        public string LinkedinUrl { get; set; }
        [JsonPropertyName("promotion_type__c")]
        public string PromotionType { get; set; }
    }
}
