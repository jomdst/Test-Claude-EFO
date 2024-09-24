using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Memberpress
{
    public class MemberPressMemberModel
    {
        [JsonProperty(PropertyName = "event")]
        public string Event { get; set; }
        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }
        [JsonProperty(PropertyName = "data")]
        public MemberDataModel Data { get; set; }
    }

    public class MemberDataModel
    {
        [JsonProperty(PropertyName = "id")]
        public int MemberId { get; set; }
        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }
        [JsonProperty(PropertyName = "first_name")]
        public string FirstName { get; set; }
        [JsonProperty(PropertyName = "last_name")]
        public string LastName { get; set; }
        [JsonProperty(PropertyName = "active_memberships")]
        public List<ActiveMembershipDataModel> ActiveMembershipModel { get; set; }
        [JsonProperty(PropertyName = "first_txn")]
        public SubscriptionDataModel SubscriptionModel { get; set; }
        [JsonProperty(PropertyName = "recent_transactions")]
        public List<RecentTransactionModel> RecentTransactionModels { get; set; }
    }

    public class RecentTransactionModel
    {
        [JsonProperty(PropertyName = "membership")]
        public long MembershipId { get; set; }
        [JsonProperty(PropertyName = "status")]
        public string Status { get; set; }
    }

    public class ActiveMembershipDataModel
    {
        [JsonProperty(PropertyName = "id")]
        public long MembershipId { get; set; }
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; } 
    }

    public class SubscriptionDataModel
    {
        [JsonProperty(PropertyName = "subscription")]
        public string SubscriptionId { get; set; }
        [JsonProperty(PropertyName = "trans_num")] 
        public string SubscriptionKey { get; set; }
    }

    public class FailedTransactionModel
    {
        [JsonProperty(PropertyName = "event")]
        public string Event { get; set; }
        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }
        [JsonProperty(PropertyName = "data")]
        public FailedDataModel Data { get; set; }
    }

    public class FailedDataModel
    {
        [JsonProperty(PropertyName = "membership")]
        public FailedMembershipDataModel FailedMembershipModel { get; set; }
        [JsonProperty(PropertyName = "member")]
        public FailedMemberDataModel FailedMemberModel { get; set; }
    }

    public class FailedMembershipDataModel
    {
        [JsonProperty(PropertyName = "id")]
        public long MembershipId { get; set; }
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; }
    }
    
    public class FailedMemberDataModel
    {
        [JsonProperty(PropertyName = "id")]
        public long MemberId { get; set; }
        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }
    }

    public class AddMembershipResponseModel
    {
        [JsonProperty(PropertyName = "membership")]
        public ActiveMembershipDataModel ActiveMembershipModel { get; set; }
    }

    public class AddMembershipRequestModel
    {
        [JsonProperty(PropertyName = "member")]
        public long MemberId { get; set; }
        [JsonProperty(PropertyName = "membership")]
        public long MembershipId { get; set; }
        [JsonProperty(PropertyName = "status")]
        public string Status { get; set; } = "complete";
    }
}
