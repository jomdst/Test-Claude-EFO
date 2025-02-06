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

    public class AdestraSearchModel
    {
        [JsonProperty(PropertyName = "id")]
        public Int64 Id { get; set; }

        [JsonProperty(PropertyName = "launch_id")]
        public Int64 LaunchId { get; set; }

        [JsonProperty(PropertyName = "contact_id")]
        public Int64 ContactId { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "timestamp")]
        public DateTime? TimeStamp { get; set; }
    }
}
