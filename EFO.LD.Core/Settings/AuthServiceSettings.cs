using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Settings
{
    public class AuthServiceSettings
    {
        public string UserPoolId { get; set; }
        public string UserPoolClientId { get; set; }
        public string UserPoolClientSecret { get; set; }
        public string CognitoEndpoint { get; set; }
        public string JumpcloudUserPoolClientId { get; set; }
        public string JumpcloudUserPoolClientSecret { get; set; }
        public string JumpcloudCallbackUrl { get; set; }
        public string AWSRegion { get; set; }
        public string AWSAccessKey { get; set; }
        public string AWSSecretKey { get; set; }
        public string AWSSessionToken { get; set; }

        public bool ValidateIssuerSigningKey { get; set; }
        public bool ValidateIssuer { get; set; }
        public bool ValidateLifetime { get; set; }
        public bool ValidateAudience { get; set; }        
    }
}
