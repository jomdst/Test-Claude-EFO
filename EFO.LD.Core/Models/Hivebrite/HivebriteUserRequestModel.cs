using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Hivebrite
{
    public class HivebriteUserRequestModel
    {
        [JsonProperty(PropertyName = "user")]
        public UserRequestModel User { get; set; }
    }

    public class UserRequestModel
    {

        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

        [JsonProperty(PropertyName = "firstname")]
        public string Firstname { get; set; }

        [JsonProperty(PropertyName = "lastname")]
        public string Lastname { get; set; }

        // static api fields
        [JsonProperty(PropertyName = "primary_email_choice")]
        public string PrimaryEmailChoice { get; set; } = "email";

        [JsonProperty(PropertyName = "role_id")]
        public int RoleId { get; set; } = 4628;

        [JsonProperty(PropertyName = "sub_network_ids")]
        public List<int> SubNetworkIds { get; set; } = new List<int> { 37656 };

        [JsonProperty(PropertyName = "notify_after_create")]
        public string NotifyAfterCreate { get; set; } = "primary_email";
        // static api fields
    }

    public class HivebriteUpdateUserRequestModel
    {
        [JsonProperty(PropertyName = "id")]
        public long UserId { get; set; }

        [JsonProperty(PropertyName = "role_id")]
        public int RoleId { get; set; }
    }

    public class HivebriteUpdatedUserRequestModel
    {
        [JsonProperty(PropertyName = "user")]
        public HivebriteUpdateUserDataModel User { get; set; }
    }

    public class HivebriteUpdateUserDataModel
    {
        [JsonProperty(PropertyName = "role_id")]
        public int RoleId { get; set; }
    }
}
