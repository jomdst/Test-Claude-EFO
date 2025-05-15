using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Repositories.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraLeadsListItems
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadsListQueueUrl", "");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4R7WWSYI");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "32XIBUCpq40+ZFV6fKyPU68Feto3O/QiI1+J5XgW");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEGoaCXVzLWVhc3QtMiJHMEUCICCQdbfLwER8K2nzqSGxyAtrSogCzSVdRYKRuhazsaJFAiEAwrecwUlYEnh/o3MgKDSgCRKIDAl0teIUgaQ71CM/+ewqmQMIIxAAGgwyMDQxMTg4NTA5MDUiDADWm8/XTnSZ03jlpCr2AtfJMp0Ww6MTsbTYurQvpdHy0gqofIZr93nhVeb1HBB6Red3h6tN1TPzZvLLc0yLzNDoBK/BrreaQQvO7BF/fbkKKntiuZEgs/5AASUQSAgOFFN1+0O+yMmw9DEvgq0wMN2JrBdl6IHEGArwB29e906NMQWKFrwJiB1/G3dh5VKQuokROhMr0zvJt6IPWPTjBQIMBzrQOVf2a7/ZjNvMoxNuJr2lQcz+4nZW9gRqbW8JOUrfVf13Zbsaeyi+EubY4khIAGHRO2+IsV3C2zafzKYfA3vwc7/NLQ444lcMyybwS+DiGUK+IG5saNZ2otZH3X2BpZk4xv4qHcaP9qdbc2wFus+lQl+D2WLoQl87mlYn94asDxrm1dzTZ88jpyUKVUjdY+pH5GQJIWuPneXN2+LWn61I5uPOl9MhwveG75zwjFeaJntXBlfdCVu4I6DhotQeCgMV4/sZuHQpN/jh9+TxN01xru2sa4zDDDGe5YZztzECCdnyMJKWlcEGOqYB+cvOWLjiJNHtpWiVMHlgO5uFi2L9xnKGPQs0V3j7AEPQNm5rfqfwK9ZVeVYWqX00+LLIKclPNBXwUOayTEwZYpe5oFRwgotdoPiRpQfqjTYi9DzLW2Vg1NBIsosfZoZYAJ7/gL8MHDeQJEIyuyA/dKjg/IVOjIt0wuwZqWU+Ceyd056dtXWXEmJ80OuwqI9fXfqDAR3CVf+QCrZgfwDZtnZWNhoaBA==");

                Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__WorkspaceId", "26");
                Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__ProcessLeadsListQueueUrl", "EG");
                Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__ProcessLeadsListDLQQueueUrl", "EG DLQ");

                //Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__WorkspaceId", "27");
                //Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__ProcessLeadsListQueueUrl", "TTI");
                //Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__ProcessLeadsListDLQQueueUrl", "TTI DLQ");

                var func = new Function();
                var evnt = new SQSEvent();

                var payload = new ProcessLeadsListModel()
                {
                    LeadsListHeaderId = 39,
                    TableId = 1,
                    ListId = 26822,
                    CampaignId = 70193,
                    WorkspaceId = 26,
                    ListName = "70193 Leads List",
                    ListCount = 2005,
                    IsReprocessed = false
                };

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = JsonConvert.SerializeObject(payload),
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
