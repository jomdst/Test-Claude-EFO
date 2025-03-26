using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface IS3Settings
    {
        string AWSAccessKey { get; set; }
        string AWSSecretKey { get; set; }
        string AWSRegion { get; set; }
        string BucketName { get; set; }        
        string BucketBaseUrl { get; set; }
        string LeadFilesDirectory { get; set; }
        string TALSuppressionDirectory { get; set; }
    }
}
