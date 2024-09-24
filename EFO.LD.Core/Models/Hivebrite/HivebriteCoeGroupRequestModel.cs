using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Hivebrite
{
    public class HivebriteCoeGroupRequestModel
    {
        [JsonProperty(PropertyName = "send_email_invitation")]
        public bool SendEmailInvitation { get; set; } = false;

        [JsonProperty(PropertyName = "members")]
        public List<Member> Members { get; set; }
    }

    public class Member
    {
        [JsonProperty(PropertyName = "group_id")]
        public long GroupId { get; set; } = 34230;

        [JsonProperty(PropertyName = "user_ids")]
        public List<long> UserIds { get; set; }
    }
}
