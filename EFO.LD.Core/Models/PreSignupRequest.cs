using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public abstract class AbstractTriggerRequest
    {
        [JsonPropertyName("userAttributes")]
        public Dictionary<string, string> UserAttributes { get; set; }
    }

    public abstract class AbstractTriggerResponse
    {
    }

    public class TriggerCallerContext
    {
        [JsonPropertyName("awsSdkVersion")]
        public string AwsSdkVersion { get; set; }
        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }
    }

    public abstract class AbstractTriggerBase<TRequest, TResponse>
        where TRequest : AbstractTriggerRequest
        where TResponse : AbstractTriggerResponse
    {
        [JsonPropertyName("version")]
        public string Version { get; set; }
        [JsonPropertyName("triggerSource")]
        public string TriggerSource { get; set; }
        [JsonPropertyName("region")]
        public string Region { get; set; }
        [JsonPropertyName("userPoolId")]
        public string UserPoolId { get; set; }
        [JsonPropertyName("callerContext")]
        public TriggerCallerContext CallerContext { get; set; }
        [JsonPropertyName("request")]
        public TRequest Request { get; set; }
        [JsonPropertyName("response")]
        public TResponse Response { get; set; }
        [JsonPropertyName("userName")]
        public string UserName { get; set; }
    }

    public class PreSignupRequest : AbstractTriggerRequest
    {
        [JsonPropertyName("validationData")]
        public Dictionary<string, string> ValidationData { get; set; }
    }

    public class PreSignupResponse : AbstractTriggerResponse
    {
        [JsonPropertyName("autoConfirmUser")]
        public bool AutoConfirmUser { get; set; }
        [JsonPropertyName("autoVerifyEmail")]
        public bool AutoVerifyEmail { get; set; }
        [JsonPropertyName("autoVerifyPhone")]
        public bool AutoVerifyPhone { get; set; }
    }
    public class PreSignupRequestResponseModel : AbstractTriggerBase<PreSignupRequest, PreSignupResponse>
    {
    }
}
