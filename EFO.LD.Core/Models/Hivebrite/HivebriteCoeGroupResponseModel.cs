using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Hivebrite
{

    public class HivebriteCoeGroupResponseModel
    {
        [JsonProperty(PropertyName = "group_id")]
        public long GroupId { get; set; }

        [JsonProperty(PropertyName = "user_id")]
        public long UserId { get; set; }

        [JsonProperty(PropertyName = "status")]
        public string Status { get; set; }

        [JsonProperty(PropertyName = "joined_at")]
        public DateTime JoinedAt { get; set; }

        [JsonProperty(PropertyName = "notifications")]
        public bool notifications { get; set; }
    }
}
