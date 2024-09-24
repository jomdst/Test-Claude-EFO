using System.Collections.Generic;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace EFO.LD.Core.Models
{
    public class CampaignDistributorModel
    {
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("status")]
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonProperty("sites")]
        [JsonPropertyName("sites")]
        public List<int> Sites { get; set; } = new List<int>();

        [JsonProperty("wpStatusQuery")]
        [JsonPropertyName("wpStatusQuery")]
        public string WpStatusQuery { get; set; } = string.Empty;
        
        [JsonProperty("limit")]
        [JsonPropertyName("limit")]
        public int Limit { get; set; }

        [JsonProperty("scriptName")]
        [JsonPropertyName("scriptName")]
        public string ScriptName { get; set; }

        [JsonProperty("skip")]
        [JsonPropertyName("skip")]
        public int Skip { get; set; }

        [JsonProperty("take")]
        [JsonPropertyName("take")]
        public int Take { get; set; }

        [JsonProperty("pageUpperbound")]
        [JsonPropertyName("pageUpperbound")]
        public int PageUpperbound { get; set; }

        [JsonProperty("pageLowerbound")]
        [JsonPropertyName("pageLowerbound")]
        public int PageLowerbound { get; set; }

        [JsonProperty("username")]
        [JsonPropertyName("username")]
        public string Username { get; set; }
    }
}
