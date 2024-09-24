using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class PreTokenGenerationRequest : AbstractTriggerRequest
    {
        [JsonPropertyName("groupConfiguration")]
        public GroupConfigurationModel GroupConfiguration { get; set; }
    }

    public class GroupConfigurationModel
    {
        [JsonPropertyName("groupsToOverride")]
        public IEnumerable<string> GroupsToOverride { get; set; }

        [JsonPropertyName("iamRolesToOverride")]
        public IEnumerable<string> IAMRolesToOverride { get; set; }

        [JsonPropertyName("preferredRole")]
        public string PreferredRole { get; set; }

        [JsonPropertyName("clientMetadata")]
        public Dictionary<string, string> ClientMetadata { get; set; }
    }

    public class PreTokenGenerationResponse : AbstractTriggerResponse
    {
        [JsonPropertyName("claimsOverrideDetails")]
        public ClaimsOverrideDetailsModel ClaimsOverrideDetails { get; set; }

        [JsonPropertyName("claimsToSuppress")]
        public IEnumerable<string> ClaimsToSuppress { get; set; }

        [JsonPropertyName("groupOverrideDetails")]
        public GroupOverrideDetailsModel GroupOverrideDetails { get; set; }
    }

    public class ClaimsOverrideDetailsModel
    {
        [JsonPropertyName("claimsToAddOrOverride")]
        public Dictionary<string, string> ClaimsToAddOrOverride { get; set; }
    }

    public class GroupOverrideDetailsModel
    {
        [JsonPropertyName("groupsToOverride")]
        public IEnumerable<string> GroupsToOverride { get; set; }

        [JsonPropertyName("iamRolesToOverride")]
        public IEnumerable<string> IAMRolesToOverride { get; set; }

        [JsonPropertyName("preferredRole")]
        public string PreferredRole { get; set; }
    }
    public class PreTokenGenerationRequestResponseModel : AbstractTriggerBase<PreTokenGenerationRequest, PreTokenGenerationResponse>
    {
    }
}
