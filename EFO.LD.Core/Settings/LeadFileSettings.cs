using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Settings
{
    public class LeadFileSettings
    {
        public string LeadFileTable { get; set; }
        public string AWSRegion { get; set; }
        public string LeadFileQueueUrl { get; set; }
        public string LeadFileDlqUrl { get; set; }
        public string UploadedConvertFileQueue { get; set; }
        public string UploadedConvertFileDLQ { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string SessionToken { get; set; }
    }
}
