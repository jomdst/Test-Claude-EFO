using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Settings
{
    public class ContentHubSettings : IContentHubSettings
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
        public string AWSRegion { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string SessionToken { get; set; }
        public string ContentHubTableName { get; set; }
        public string ContentHubLogTableName { get; set; }
        public string ContentHubFormsTableName { get; set; }
        public string AlarmNameDistributor { get; set; }
        public string AlarmNameIndividual { get; set; }
        public string EmailSender { get; set; }
        public string EmailTag { get; set; }
        public string CredentialsSecretName { get; set; }
        public string ConvertrTokenSecretName { get; set; }
        public string ContentHubUrl { get; set; }
    }
}
