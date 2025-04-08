using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraSubmission
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraDLQUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionDLQ-I2SNfYtER5e4");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"ContactId\":17559373,\"LaunchId\":31261,\"LinkUrl\":\"https://theenterpriseguide.com/whitepaper/2024-economist-report/?ddg=3370df51315945f6bb30052b531bb56e&frm=14139&utm_source=adestra&utm_medium=email&utm_id=71655&em=$AMF_FIELD_email$&cq1=burnout_and_retention\",\"WorkspaceId\":26,\"WordpressEndpoint\":\"https://sqa.theenterpriseguide.com/wp-json/\"}",
                    Attributes = new Dictionary<string, string>()
                    {
                        {
                            "ApproximateReceiveCount", "10" 
                        },
                        {
                            "AWSTraceHeader", "Root=1-67f5055f-5fbc43b26dd7ff7b4227a05d;Parent=d88021468869e5f8;Sampled=1;Lineage=1:ab8a1979:0"
                        },
                        {
                            "SentTimestamp", "1744110955833"
                        },
                        {
                            "SenderId", "AROAS7BTOPVMXTWVEHO4S:develop-efo-AdestraDistributorFunction-1Xmxo3wiwhVB"
                        },
                        {
                            "ApproximateFirstReceiveTimestamp", "1744111201935"
                        }
                    },
                    MessageAttributes = null,
                    Md5OfBody = "5b3b1b73f52152c9ec67eaefc6d1a704",
                    AwsRegion = "us-east-2",
                    EventSource = "aws:sqs",
                    EventSourceArn = "arn:aws:sqs:us-east-2:204118850905:develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy"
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
