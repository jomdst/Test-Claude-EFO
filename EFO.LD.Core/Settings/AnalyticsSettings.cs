using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Settings
{
    public class AnalyticsSettings : IAnalyticsSettings
    {
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string AccountId { get; set; }
        public string ReportId { get; set; }
        public string ConnectionStringReader { get; set; }
        public string ConnectionStringWriter { get; set; }
        public string AWSRegion { get; set; }
        public string AuditLogTableName { get; set; }
        public string AWSAccessKey { get; set; }
        public string AWSSecretKey { get; set; }
        public string ProspectoAuthToken { get; set; }
        public string ProspectoBaseURL { get; set; }
        public bool UseRealCID { get; set; }
        public string VaultAPI { get; set; }
        public string VaultLambdaRoleArn { get; set; }
    }
}
