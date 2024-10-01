using EFO.LD.Core.Dto;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Models
{
    public class AuthModel
    {
        [JsonProperty(PropertyName = "user_id")]
        public int UserId { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty(PropertyName = "expires_ts")]
        public long ExpiresIn { get; set; }

        [JsonProperty(PropertyName = "refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty(PropertyName = "client_id")]
        public string ClientId { get; set; }

        [JsonProperty(PropertyName = "client_secret")]
        public string ClientSecret { get; set; }

        [JsonProperty("id_token")]
        public string IDToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("user_guid")]
        public string UserGuid { get; set; }

        [JsonProperty("message")]
        public string ErrorMessage { get; set; }

        [JsonProperty("Success")]
        public bool Success { get; set; } = true;

        public bool IsPasswordResetRequired { get; set; }

        // For Groups with Roles
        public IEnumerable<GroupRolesModel> GroupRoles { get; set; }

        public string Email { get; set; }
    }

    public class GroupRolesModel
    {
        public Int64 GroupId { get; set; }
        public string GroupName { get; set; }
        public Int64 UserGroupId { get; set; }
        [JsonIgnore]
        public IEnumerable<Int64> RoleIds { get; set; }
        //public IEnumerable<RoleDto> Roles { get; set; }
    }

    public class AuthModelLite
    {
        public string AccessToken { get; set; }
        public long ExpiresIn { get; set; }
    }
}
