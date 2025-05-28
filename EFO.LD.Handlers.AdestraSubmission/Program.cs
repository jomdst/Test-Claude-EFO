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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM3ZX3WGFP");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "OEXIEIEh6N/lVeyHRv5508UF/ysYL25zEqjhxrcU");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEFEaCXVzLWVhc3QtMiJIMEYCIQCgmxfH9aZ7lSoZJB6AN8VUxFmWXpn+IFtqWlcrVEtOpwIhAOfjazmBzGEirBWfBTTMf1MevLZ8qOkBub7RQt8aLibKKqIDCNr//////////wEQABoMMjA0MTE4ODUwOTA1Igx781akwBMnOZF58bQq9gJNmkme1IO/ptxfeIN8pkV14OBoHAwZ0I7ZkXZX0tSgVvKlEuXifvuuLxg5XD+deTo8axhzDxqnS3pPjczDPrqOXI3xnFgRmpTaq2VhTixIWWkcZ1vdgwQFIjuxPhibBDTBG5n1JVt2yqVS7b/JvoBSzSwX7H1xiGQ40AFJRP6yG0kbypRl7ofFGWUFsFW6zc6MffgDBeK6lxEAaebe5R5mfnEH0ARz7rcbrtT47GHwnvsOG6fv6Wg0KubWyqlLebvBMP8ttIQo86Qvptd+sroq52zEbWETNVFwkVWPq/2UZBFayUjNX0sCMHaK0LvlpwqZ3U61laAgbtZycXiIIPKaue4qYodQu+0HFLPIwHLik6R4DV9UJ5lEHN1RrWwKfpvDRr8RzCiTxWtd9AxtZgqQweEcjVeLabZl3YM7nRqUxDBp7of0pmGLWi/WTrQzpPxw0Jq1GCr5AzFS/J6aulCKvo31a30YQBz2FHmEa629YA186IZjPjCYkp/ABjqlAf7AfAEGtsX0Aci9r2zTEfdT6ys0wWHkbyOGC1OZcskVzgxYk9Tm2x/PEJiNm3/7hFyjaHt5GS7OsXAQqRVHt4dfUP7anNci5xWWChGimdzo3QDe2LGyBMYZNKjEZzEUZQljljy29y2T5xuXPp85lTm3KnU5Co/YcQfubqFZcyMeN9/HnfbMnvZaUM8f5CWyoscuYmxzSPsfxhl3p+0vNhpdR/SiEg==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"ContactId\":18345997,\"LaunchId\":34233,\"LinkUrl\":\"https://theenterpriseguide.com/whitepaper/the-definitive-guide-to-onboarding-8/?ddg=675fc1aea4434ce88fd0efecfa8a5885&frm=14032&utm_source=adestra&utm_medium=email&utm_id=72561&em=$AMF_FIELD_email$&cq1=Compliance_and_regulatory_issues\",\"WorkspaceId\":26,\"WordpressEndpoint\":\"https://sqa.theenterpriseguide.com/wp-json/\"}",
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
