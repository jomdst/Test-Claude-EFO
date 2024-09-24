using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IContentHubSettings
    {
        string ConnectionStringWriter { get; set; }
        string ConnectionStringReader { get; set; }
        int DatabaseMajorVersion { get; set; }
        int DatabaseMinorVersion { get; set; }
        int DatabaseBuild { get; set; }
        int DatabaseMaxRetryCount { get; set; }
        int DatabaseMaxRetryDelayInSeconds { get; set; }
        int WriteThresholdInSeconds { get; set; }
        int ReadThresholdInSeconds { get; set; }
        string AWSRegion { get; set; }
        string AccessKey { get; set; }
        string SecretKey { get; set; }
        string SessionToken { get; set; }
        string ContentHubTableName { get; set; }
        string ContentHubLogTableName { get; set; }
        string ContentHubFormsTableName { get; set; }
        string AlarmNameDistributor { get; set; }
        string AlarmNameIndividual { get; set; }
        string EmailSender { get; set; }
        string EmailTag { get; set; }
        string CredentialsSecretName { get; set; }
        string ConvertrTokenSecretName { get; set; }
        string ContentHubUrl { get; set; }
    }
}
