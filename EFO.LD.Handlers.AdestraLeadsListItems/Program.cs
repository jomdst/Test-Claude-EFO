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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMUEZIMXQY");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "Df6rIdz84ZXwjH+29COKk2dKIVUGkVJ5hCgfUonT");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEIL//////////wEaCXVzLWVhc3QtMiJHMEUCICCfWQg7L5ajIpDDhpUiLFuAdxFCLE5uDpbsWXkjBSkVAiEAnpsjuOjO3fZO5xS6Xy32DjPnYHhYZbakJY0G1i9SGHEqmQMIOxAAGgwyMDQxMTg4NTA5MDUiDJOk1IZReRDRUV0hCir2AmfKkxLQO3Ayo62pAV8NDV/SCh+a2ca1SejbDn7vS+pQijE9ZBAAnx+kS19BBhOw0Xeb+3yywAKqdf84DIKbBjVTYZtPJgtSWtpRhDOrZfvKdJFTNxzAIM5Y9kfXqRo8ApPl/xJ/hMKhToXYUumqWa2a19GxzyVHseFYvsB7ShBJNsvPDcCBu7reqVRd/x5lB1qvMutJSL2bzx9RuId/gMkBp+fr0maXZ9z7V+niqoMnxK2yHEGOtOzQ5JDAZgncPry93bBzJ47PyEiCa+cnNAdMP2wGotCHvqs1OF/s89tTYxeiwBF+RG7BY9OZX5YE6o1WeDt7YnLR9q+LCMx0MPtWnqwQhsbQzSdfZ6j/dkrBXrn2NMBzPw954xwCKyFsALaAm+W4GXKHD+INNgCIt4DJL5cRR5PDMIY+nqmsRrbVMVWZJ54JzWCADG2iKWY6eGishaHthtdICk8eoL2iFFl4CXGTFGS0Ojl6L8sxZhiDsBq9sqTUMPWzmsEGOqYBGVICXyAnPxfEF/JoLiS1UBcOEZQXTKBA3QYuQjeocoOpI32V8M8z40KAtmrN10DO/YKDOxsJZlyGizWzZykQMX9N4hRNQ+6KUIiqVdGBjDl9pNeHYqU/zEvw2cGdgY/eq2qo29zKDJWkN6P6z6mZxSzbeLbKcFiz68mVwwmioPpT20XjdriLHM8bMY6bRWj3iOR5xKB1YG1dpqLFxaPabQjuQT399g==");

                //Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__WorkspaceId", "26");
                //Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__ProcessLeadsListQueueUrl", "EG");
                //Environment.SetEnvironmentVariable("CmsSiteListSettings__Sites__Sites__ProcessLeadsListDLQQueueUrl", "EG DLQ");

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
                    IsReprocessed = true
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
