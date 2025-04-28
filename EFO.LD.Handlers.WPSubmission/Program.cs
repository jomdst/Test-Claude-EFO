using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.WPSubmission
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ProcessLeadQueue-jf49qggUCG03");
                Environment.SetEnvironmentVariable("EfoSettings__WPQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-WPSubmissionQueue-FWdPIFA756UY");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "900");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();

                var payload = new EntryResultModel()
                {
                    Email = "rleonard@ltcr.com",
                    PublisherCreatedDate = DateTime.Now,
                    CampaignId = 72024,
                    FormId = 14032,
                    LinkUrl = "https://softwaretrends.com/whitepaper/hris-buyers-guide-4",
                    JsonResult = "{\"CampaignId\":72024,\"email\":\"rleonard@ltcr.com\",\"form_id\":14032,\"publisher_created_date__c\":\"2025-04-16T08:52:11.2360212Z\",\"asset_downloaded__c\":null,\"link_url\":\"https://softwaretrends.com/whitepaper/hris-buyers-guide-4\",\"JsonResult\":null}"

                };

                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = JsonConvert.SerializeObject(payload)
                    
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
