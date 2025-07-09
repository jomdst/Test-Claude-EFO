using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using EFO.LD.Core.Models;
using Newtonsoft.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.SaveLead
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4U2SQWT4");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "hIBY/TC7X0bxjBz8Iukz5J3UsAKSDkXgBjwausC3");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEGEaCXVzLWVhc3QtMiJGMEQCIBdrPWuKmHoNMqZMxSrz3i0p5cdi/gNpm/7KqvUNoqGNAiATc8o2CFE1ezi2vqmroAHcTTHB5SoZdvqRtbStRW/fYyqZAwg7EAAaDDIwNDExODg1MDkwNSIM+MyEdYCmo5yMatpuKvYC+oVMADYa7pdt/rzh+fXiDq2RefnrCKIfmT8Lmz1Qamr8MpjZFgBDOHQoCInDo2NESCjqxIUS9ZPUHObKuPBSJfcg98Y8s049uy6nwmbfqoLO5n3Y2VvXZArgtGTFz1yrw58X/hwkiGRx4F2JsXhmpR79LXtsrjHNuqfWhdqAq+Ljip0y80veupWHeNbsHy2QpeneVEPDA9fzQeWdevp25OGtl2orlvck/SHl0bh/y2O2XCEp2wMqVNjyDVJAMtDVu3w8gHS9uqPEJru8gq80J+7utHESlvul8jSUYHt2EfvsyzKOIJKJ4Jb5gVXRqruK1Fy+HCozu0LodrAdZjsoUECR+EEwuRxzNymRoEJnuyd262DdvfCHADH8y73QbgnUVnqE4et2xwptZnrVkpRb8le47EvLqx8qScWCqIjbmgv076DYbU+rPMCfqTbJyv9OR9juv65q9Y2Jdgc1bBQN3rRJ8R7H85lxiPEqyCS+obwZ6eB6NmowluWDwgY6pwFAQDzN1M51bBNfimAWvb+BVULj/e6LzpLb1B72zJqi+FUk6KOCWytunVoqx2SU+sGjQvxoO6v45n5XTCEd2E9hsk9zqgW0lb3dbFOx6IaY0By+h3B7ATnpb2I5WlnFpK7uLctX8KYAO96+agAeICEGNE/zyx3j27iyj3DawVXVgcLqYO2A+ss2qjmK7gz8wGBCTq4jTAqpXKi0HTBJodLkxSu7Gcs7dA==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();

                var cQs = new Dictionary<string, string>()
                {
                    { "cq_response1__c", "Yes" },
                    { "cq_response3__c", "Dev Test" }
                };

                var payload = new EntryResultModel()
                {
                    CampaignId = 72561,
                    Cq1Response = "Yes",
                    Cq2Response = "",
                    Email = "brian.sayre@jpmorgan.com",
                    PublisherCreatedDate = DateTime.Now,
                    FormId = 14718,
                    WorkspaceId = 25,
                    LinkUrl = "https://theenterpriseguide.com/whitepaper/hris-buyers-guide-6/?ddg=3790ab8030de4788a79dbf9b65360487&frm=14032&utm_source=adestra&utm_medium=email&utm_id=72561&em=$AMF_FIELD_email$&cq2=HRIS_Software",
                    SecondTouchTimestamp = DateTime.Now,
                    SecondTouchAsset = "",
                    JsonResult = "{\"WorkspaceId\":25,\"CampaignId\":72370,\"email\":\"brian.sayre@jpmorgan.com\",\"form_id\":14718,\"publisher_created_date__c\":\"2025-07-09T16:34:34.6251995+08:00\",\"asset_downloaded__c\":\"\",\"link_url\":\"https://softwaretrends.com/whitepaper/a-boom-model-for-cyber-resilience/?ddg=8a6b95e84c6347d7a25d1057ada378ba&frm=14718&utm_source=adestra&utm_medium=email&utm_id=72370&em=$AMF_FIELD_email$&cq1=Yes\",\"cq_response1__c\":\"Yes\",\"cq_response2__c\":\"\",\"second_touch_asset__c\":\"\",\"second_touch_timestamp__c\":null,\"CustomQuestionReponses\":{\"cq_response1__c\":\"Yes\",\"cq_response3__c\":\"Dev Test\"},\"JsonResult\":null,\"IsReprocessedLead\":null}",
                    CustomQuestionReponses = cQs
                    
                };

                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = JsonConvert.SerializeObject(payload)
                    //Body = "{\"WorkspaceId\":25,\"CampaignId\":72024,\"email\":\"nickmoran@omnimed.ai\",\"form_id\":14032,\"publisher_created_date__c\":\"2025-05-29T18:41:30.9930933+00:00\",\"asset_downloaded__c\":\"\",\"link_url\":\"https://softwaretrends.com/whitepaper/hris-buyers-guide-4/?ddg=c4fdbbc6d2494c159af8cf5c32b15610&frm=14032&utm_source=adestra&utm_medium=email&utm_id=72024&em=$AMF_FIELD_email$&cq2=Payroll_Software\",\"cq_response1__c\":\"\",\"cq_response2__c\":\"Payroll_Software\",\"JsonResult\":\"{\\\"WorkspaceId\\\":25,\\\"CampaignId\\\":72024,\\\"email\\\":\\\"nickmoran@omnimed.ai\\\",\\\"form_id\\\":14032,\\\"publisher_created_date__c\\\":\\\"2025-05-29T18:41:30.9930933+00:00\\\",\\\"asset_downloaded__c\\\":\\\"\\\",\\\"link_url\\\":\\\"https://softwaretrends.com/whitepaper/hris-buyers-guide-4/?ddg=c4fdbbc6d2494c159af8cf5c32b15610&frm=14032&utm_source=adestra&utm_medium=email&utm_id=72024&em=$AMF_FIELD_email$&cq2=Payroll_Software\\\",\\\"cq_response1__c\\\":\\\"\\\",\\\"cq_response2__c\\\":\\\"Payroll_Software\\\",\\\"JsonResult\\\":null,\\\"IsReprocessedLead\\\":null}\",\"IsReprocessedLead\":null}"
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
