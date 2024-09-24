using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class AuthorizationRequestModel
    {
        [JsonProperty("authorizationToken")]
        [JsonPropertyName("authorizationToken")]
        public string AuthorizationToken { get; set; }

        [JsonProperty("requestContext")]
        [JsonPropertyName("requestContext")]
        public RequestContextModel RequestContext { get; set; }
    }

    public class AuthorizationResponseModel
    {
        [JsonProperty("isAuthorized")]
        [JsonPropertyName("isAuthorized")]
        public bool IsAuthorized { get; set; }

        [JsonProperty("resolverContext")]
        [JsonPropertyName("resolverContext")]
        public ResolverContextModel ResolverContext { get; set; }
    }

    public class ResolverContextModel
    {
        [JsonProperty("authorizationToken")]
        [JsonPropertyName("authorizationToken")]
        public string AuthorizationToken { get; set; }
    }

    public class RequestContextModel
    {
        [JsonProperty("authorizationToken")]
        [JsonPropertyName("authorizationToken")]
        public string AuthorizationToken { get; set; }

        [JsonProperty("apiId")]
        [JsonPropertyName("apiId")]
        public string APIId { get; set; }

        [JsonProperty("accountId")]
        [JsonPropertyName("accountId")]
        public string AccountId { get; set; }

        [JsonPropertyName("isAuthorized")]
        [JsonProperty("isAuthorized")]
        public string RequestId { get; set; }

        [JsonProperty("queryString")]
        [JsonPropertyName("queryString")]
        public string QueryString { get; set; }

        [JsonProperty("operationName")]
        [JsonPropertyName("operationName")]
        public string OperationName { get; set; }

        [JsonProperty("variables")]
        [JsonPropertyName("variables")]
        public VariableModel Variables { get; set; }
    }

    public class VariableModel
    {
        [JsonProperty("authorizationToken")]
        [JsonPropertyName("authorizationToken")]
        public string AuthorizationToken { get; set; }
    }
}
