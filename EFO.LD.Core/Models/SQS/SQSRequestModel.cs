using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.SQS
{
    public class SQSVisibilityTimeoutRequestModel
    {
        public string QueueUrl { get; set; }
        public int VisibilityTimeoutInSeconds { get; set; }
    }

    public class SQSPurgeQueueRequestModel
    {
        public string QueueUrl { get; set; }
    }

    public class SQSReadQueueMessageRequestModel
    {
        public string QueueUrl { get; set; }
        public int MaxNumberOfMessages { get; set; }
        public int WaitTimeSeconds { get; set; }
    }
}
