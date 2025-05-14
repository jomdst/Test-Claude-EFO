using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Repositories.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadsListItems
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadsListQueueUrl", "");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM3BIYBCTY");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "sjbG48AdFkiRhvNPRjSfAk47F6XLuBhyj/rf+T5i");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEFgaCXVzLWVhc3QtMiJHMEUCIQDLXYVitmIzf491cYbfYFKcUXuxiLtB/RqMf2WhVMKQJgIgHgR4E0FSQYWZENu49DnoWrJIlmocd5I+G4Y/3g66eAQqmQMIERAAGgwyMDQxMTg4NTA5MDUiDC50S/4xJLxLQpESYCr2AqRKswkGDx04+lRpymVxyJljeIPpF0DvQ0+nmIStIKYEEIoIEpIGFtkwVpo0bKZedz5iE8elqFAZTq64JPMclP5tnahxyqf68hq96sl+Yn5XdMT4KBWWA4ORoyqL2JzaVgOaN3+SQaSJmWDn0PDiNfBSKON8Q8U+myo0/pvQV4IBHqF35kGX3SQQm+dRS2sCndHK3lcQpSYubv4gvjZE9vMcfmeqCmw5my8SHd/apD+8zrADQSV5dEwhoetcAEK21YaNrEx2Sbom0rYjy2wz8zHKKZCSMaWzREPXaEy2OHtGyj6Jn+HKpZD4qAV13rc7A2D4tS+U8+Varq1p/xJH1gJjLg3V/vHU3bmQWXbe51QIMpXFluci4VyVfEku1NY06VyqhJfAdAyTcY4p2LZEUeiBoFh6AUvRrsXwSRMZ/4OKbphxZrkIpXrRt5PC5yAl4CL53ua3utOTXdv+9cBp1mv/T9JW48PGg4BLdre4URIwstxBxhrDMPOYkcEGOqYBlSL7Z2AYoH2kz6EKjKmCzV4NNRXpmtsL6a1XNIhTtDncP5RRihpy+CCFj2uJHtrHniGSP5TcLiYjuX1w3rq9uq2kWWkrQ5CrIo1jqi7ulGsPjFT1CwUxRA3HX7pBcgGLM+2tFsR5ad0/QA1K6A6+ggIZXnjePprX3fjkHjjsKIEDcoD1e+cqGaHMMR28DLO7oksKeQnwK7NRPk0hxbcgCB0pefy57A==");
                
                var func = new Function();
                var evnt = new SQSEvent();

                var payload = new AdestraLeadsListHeader()
                {
                    Id = 1,
                    TableId = 1,
                    ListId = 38228,
                    ListName = "72514 Leads List",
                    ListDescription = "72514 Leads List",
                    ListType = "Regular",
                    ListCount = 530,
                    CampaignId = 72514,
                    WorkspaceId = 27,
                    OwnerUserId = 24,
                    ExpiryPeriod = null,
                    IsDeleted = false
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
