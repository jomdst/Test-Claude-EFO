using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Settings
{
    public class EfoSettings
    {
        public string ConnectionStringWriter { get; set; }
        public string ConnectionStringReader { get; set; }
        public int DatabaseMajorVersion { get; set; }
        public int DatabaseMinorVersion { get; set; }
        public int DatabaseBuild { get; set; }
        public int DatabaseMaxRetryCount { get; set; }
        public int DatabaseMaxRetryDelayInSeconds { get; set; }
        public int WriteThresholdInSeconds { get; set; }
        public int ReadThresholdInSeconds { get; set; }
        public string EfoSubmissionTable { get; set; }
        public string STWordpressUrl { get; set; }
        public string EGWordpressUrl { get; set; }
        public string TTIWordpressUrl { get; set; }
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
        public string SiteSettingsSecretName { get; set; }
        public string AdestraApiUrl { get; set; }
        public string AdestraApiToken { get; set; }
        public string AdestraConnectionStringWriter { get; set; }
        public string AdestraConnectionStringReader { get; set; }
        public string AdestraQueueUrl { get; set; }
        public string ContentHubApiUrl { get; set; }
        public string AdestraDLQUrl { get; set; }
        public string WPQueueUrl { get; set; }
        public string WPDLQueueUrl { get; set; }
        public string ProcessLeadsListQueueUrl { get; set; }
        public int PublisherId { get; set; }
        public string ConvertrPublisherTokenSecretName { get; set; }
        public string ConvertrPublisherQueue { get; set; }
        public string ConvertrPublisherDLQ { get; set; }
        public string ConvertrLeadUploadQueue { get; set; }
        public string ConvertrLeadUploadDLQ { get; set; }
        public string LeadAutoPublishQueue { get; set; }
        public string LeadAutoPublishDLQ{ get; set; }
        public string LeadAutoPublishCheckerQueue { get; set; }
        public string LeadAutoPublishCheckerDLQ { get; set; }
    }
}
