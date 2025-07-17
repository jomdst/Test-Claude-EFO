using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadFile
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string accessKey = "ASIAS7BTOPVM7QCP7SR2";
                string secretKey = "7UGmCvaUJKzVVB2BDLMZOs/xG2vkJUTWk516oQML";
                string sessionKey = "IQoJb3JpZ2luX2VjEEYaCXVzLWVhc3QtMiJGMEQCIFxiUF+kbBo6keG5A64NoGJhOZm7fiqJ9rcwvFpPNn1UAiAeKAvD64J2lwKKA9pOL8gVb51VRx/AiR0RcEXAkGSGMCqZAwhfEAAaDDIwNDExODg1MDkwNSIMsG7AI3BC8qPDqWUDKvYCw95KIO90raalkCm1brOubkURx2ECuj/OW7KLOGgiaHtaLMRQaIHLDsOeSLExSbVim0Y2+0oYW/jZ63CtZmXDkwgBblCVNGSEWbdtWBU8eJhUp5qFNkPEkiPnZY4EBD5adXmvrktyBb8VNKnUpyHumVnYnecNE6sF2DvGUL4f2dsNUy4iaUxA2zq/iM0bOlNYcAHNoeX+bm1goduLbXbAR9LwrnMZYZKfv4OfhZL7k+YBAtCqmD2P/z08QkLhrjJzOJqfvmJUOiq8yZ56++3mwplbiYrzCbaaKeF5Rp7BF30/vITjVmpo+2eUFRM7ekPqsx8FIv6aBV6eK3Vv7Hl+Xkx5WM9+ys7XmBlWEiA69Gj+b82MlYQSyTZTV/LT/GvoVavUS3IbMfK1TeKB3yUmJc+3adNN5Xtz6krsZpM8HEvExWq1aRi7/Y6RQjtz/7Yh2PkQ68Zns1josWDQQJYbzfAUwP6yxm5vhnlAGlla8xHhOQzNWbgwhd/ewwY6pwG62QPpZZWUiqfpeJ1uGe4UoSPM2L/geN/sttvcrics4rI2pHtYNT81mURGLfZFg1DwlZ2bSHa3ybnVCyYW0HOzyl04YB3f6N493UJS7MLSuiW4ppz0GhuuLagkqeHynn9lVhrpvu1nub8KMlqbHcGO0tu2DJN5EHDVe0q2qWI9znMn50zuOBy9rl3/OJ4NPzi8a/gvj+OJCZi9DS9NYoQr1qC5XJjSbw==";

                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraDLQUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionDLQ-I2SNfYtER5e4");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", accessKey);
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", secretKey);
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", sessionKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__AccessKey", accessKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__SecretKey", secretKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__SessionToken", sessionKey);
                Environment.SetEnvironmentVariable("S3Settings__AWSAccessKey", accessKey);
                Environment.SetEnvironmentVariable("S3Settings__AWSSecretKey", secretKey);
                Environment.SetEnvironmentVariable("S3Settings__AWSSessionToken", sessionKey);


                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "f12ae1da-7cb6-4dc3-8d62-113aa2a91675",
                    Body = "{\"Id\":\"aab5aa9c9c3b438790e6dc913a5bd7df\",\"CampaignId\":71203,\"FormId\":14182,\"Filename\":\"71203_14182_20250401-20250715_07162025_1\",\"DateStart\":\"2025-04-01T00:00:00\",\"DateEnd\":\"2025-07-15T23:59:59\",\"Username\":\"ryan.juanir@demandscience.com\",\"FilterCriteria\":[],\"Pagination\":{\"IncludeTotal\":true,\"Skip\":0,\"Take\":25,\"LastPaginationToken\":null},\"Sort\":[]}"
                });

                func.FunctionHandler(evnt, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
