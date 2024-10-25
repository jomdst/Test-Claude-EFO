using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Settings
{
    public class EfoSettings
    {
        public string EfoSubmissionTable { get; set; }
        public string STWordpressUrl { get; set; }
        public string EGWordpressUrl { get; set; }
        public string AWSRegion { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string SessionToken { get; set; }
        public string EmailSender { get; set; }
        public string EmailTag { get; set; }
        public string EntryPayloadInSeconds { get; set; }
        public string ProcessLeadQueueUrl { get; set; }
        public string ContactCredentialsSecretName { get; set; }
        public string ConvertrCredentialsSecretName { get; set; }
        public string ConvertrTokenSecretName { get; set; }
    }
}
