using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraLaunchListModel
    {
        [JsonProperty(PropertyName = "launches")]
        public IEnumerable<AdestraLaunchModel> Launches { get; set; }
    }

    public class AdestraLaunchModel
    {
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "date_started")]
        public DateTime? DateStarted { get; set; }

        [JsonProperty(PropertyName = "date_completed")]
        public DateTime? DateCompleted { get; set; }

        [JsonProperty(PropertyName = "date_scheduled")]
        public DateTime? DateScheduled { get; set; }

        [JsonProperty(PropertyName = "date_created")]
        public DateTime? DateCreated { get; set; }

        [JsonProperty(PropertyName = "campaign_id")]
        public int CampaignId { get; set; }

        [JsonProperty(PropertyName = "launch_label")]
        public string LaunchLabel { get; set; }

        [JsonProperty(PropertyName = "list_id")]
        public int ListId { get; set; }

        [JsonProperty(PropertyName = "user_id")]
        public int UserId { get; set; }

        [JsonProperty(PropertyName = "summary")]
        public AdestraLaunchSummary Summary { get; set; }
    }

    public class AdestraLaunchSummary
    {
        [JsonProperty(PropertyName = "bounce")]
        public int Bounce { get; set; }

        [JsonProperty(PropertyName = "form")]
        public int Form { get; set; }

        [JsonProperty(PropertyName = "total")]
        public int Total { get; set; }

        [JsonProperty(PropertyName = "shared")]
        public int Shared { get; set; }

        [JsonProperty(PropertyName = "simple_version")]
        public int SimpleVersion { get; set; }

        [JsonProperty(PropertyName = "unsub")]
        public int Unsub { get; set; }

        [JsonProperty(PropertyName = "click")]
        public int Click { get; set; }

        [JsonProperty(PropertyName = "known_bounce")]
        public int KnownBounce { get; set; }

        [JsonProperty(PropertyName = "delivered")]
        public int Delivered { get; set; }

        [JsonProperty(PropertyName = "suppressed")]
        public int Suppressed { get; set; }

        [JsonProperty(PropertyName = "undeliverable")]
        public int Undeliverable { get; set; }

        [JsonProperty(PropertyName = "read")]
        public int Read { get; set; }

        [JsonProperty(PropertyName = "webversion")]
        public int WebVersion { get; set; }

        [JsonProperty(PropertyName = "attempted")]
        public int Attempted { get; set; }

        [JsonProperty(PropertyName = "conversion")]
        public int Conversion { get; set; }
    }
}
