using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraCampaignListModel
    {
        [JsonProperty(PropertyName = "campaigns")]
        public IEnumerable<AdestraCampaignModel> Campaigns { get; set; }
    }

    public class AdestraCampaignModel
    {
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "subject_line")]
        public string SubjectLine { get; set; }

        [JsonProperty(PropertyName = "description")]
        public string Description { get; set; }

        [JsonProperty(PropertyName = "published_date")]
        public DateTime? PublishedDate { get; set; }

        [JsonProperty(PropertyName = "published")]
        public bool? Published { get; set; }

        [JsonProperty(PropertyName = "launched")]
        public bool? Launched { get; set; }

        [JsonProperty(PropertyName = "edited_date")]
        public DateTime? EditedDate { get; set; }

        [JsonProperty(PropertyName = "project_id")]
        public int ProjectId { get; set; }

        [JsonProperty(PropertyName = "owner_user_id")]
        public int OwnerUserId { get; set; }

        [JsonProperty(PropertyName = "list_id")]
        public int ListId { get; set; }

        [JsonProperty(PropertyName = "colour")]
        public string Colour { get; set; }

        [JsonProperty(PropertyName = "has_attachments")]
        public bool? HasAttachments { get; set; }

        [JsonProperty(PropertyName = "filter_id")]
        public int? FilterId { get; set; }

        [JsonProperty(PropertyName = "client_ref")]
        public string ClientRef { get; set; }
    }

}
