using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface IAnalyticsSettings
    {
        string AccessKey { get; set; }
        string SecretKey { get; set; }
        string AccountId { get; set; }
        string ReportId { get; set; }
        string ConnectionStringWriter { get; set; }
        string ConnectionStringReader { get; set; }
        string AWSRegion { get; set; }
        string AuditLogTableName { get; set; }
        string AWSAccessKey { get; set; }
        string AWSSecretKey { get; set; }
        string ProspectoAuthToken { get; set; }
        string ProspectoBaseURL { get; set; }
        bool UseRealCID { get; set; }
        string VaultAPI { get; set; }
        string VaultLambdaRoleArn { get; set; }
    }
}
