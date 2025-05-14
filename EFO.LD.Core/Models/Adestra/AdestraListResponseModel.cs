using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraLeadsListModel
    {
        [JsonProperty(PropertyName = "lists")]
        public IEnumerable<AdestraListResponseModel> LeadsList { get; set; }
    }

    public class AdestraListResponseModel
    {
        [JsonProperty(PropertyName = "table_id")]
        public int TableId { get; set; }

        [JsonProperty(PropertyName = "id")]
        public int ListId { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string ListName { get; set; }

        [JsonProperty(PropertyName = "description")]
        public string ListDescription { get; set; }

        [JsonProperty(PropertyName = "count")]
        public int? ListCount { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string ListType { get; set; }

        [JsonProperty(PropertyName = "expiry_period")]
        public string ExpiryPeriod { get; set; }

        [JsonProperty(PropertyName = "workspace_id")]
        public int? WorkspaceId { get; set; }

        [JsonProperty(PropertyName = "owner_user_id")]
        public int? OwnerUserId { get; set; }
    }
}
