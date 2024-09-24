using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Settings
{
    public class S3Settings : IS3Settings
    {
        public string AWSAccessKey { get; set; }
        public string AWSSecretKey { get; set; }
        public string AWSRegion { get; set; }
        public string BucketName { get; set; }
        public string LandingPageAssetsDirectory { get; set; }
        public string WhitepaperDirectory { get; set; }
        public string BucketBaseUrl { get; set; }
        public string LandingPageBackupDirectory { get; set; }
    }
}
