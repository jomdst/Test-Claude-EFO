using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EFO.LD.Core.Events
{
    public class SaveWhitePaperFileInvoked
    {
        [JsonProperty("campaignId")]
        [JsonPropertyName("campaignId")]
        public int CampaignId { get; set; }

        [JsonProperty("whitePaperId")]
        [JsonPropertyName("whitePaperId")]
        public int WhitePaperId { get; set; }

        [JsonProperty("whitePaperFileIdfresh")]
        [JsonPropertyName("whitePaperFileId")]
        public int WhitePaperFileId { get; set; }

        [JsonProperty("fileName")]
        [JsonPropertyName("fileName")]
        public string FileName { get; set; }
    }
}
