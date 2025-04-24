using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraEventModel
    {
        [JsonProperty(PropertyName = "events")]
        public IEnumerable<AdestraSearchModel> Events { get; set; }
    }

    public class AdestraEventStreamModel
    {
        [JsonProperty(PropertyName = "events")]
        public IEnumerable<AdestraStreamModel> Events { get; set; }
    }

    public class AdestraSearchModel
    {
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "launch_id")]
        public int LaunchId { get; set; }

        [JsonProperty(PropertyName = "contact_id")]
        public int ContactId { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "timestamp")]
        public DateTime? TimeStamp { get; set; }

        [JsonProperty(PropertyName = "link_url")]
        public string LinkUrl { get; set; }
    }

    public class AdestraStreamModel
    {
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

        [JsonProperty(PropertyName = "launch_id")]
        public int LaunchId { get; set; }

        [JsonProperty(PropertyName = "contact_id")]
        public int ContactId { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "timestamp")]
        public DateTime? TimeStamp { get; set; }

        [JsonProperty(PropertyName = "link_url")]
        public string LinkUrl { get; set; }
    }
}
