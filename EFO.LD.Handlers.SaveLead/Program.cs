using Amazon.Lambda.SQSEvents;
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMSZRLBJGU");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "sosmUQFlQsBGwp6oG8CKojXyMjXU9Ls/JlM9Nb3U");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEND//////////wEaCXVzLWVhc3QtMiJIMEYCIQC8hVmpyxBXfxfxAM4DS6Wd46YDMQ6QgZPIDiEIctdH1gIhAJNsC5FQNK9nTg5xOX1SCRaqrXgr8G5YmCKx0TDu0jAwKqIDCJr//////////wEQABoMMjA0MTE4ODUwOTA1Igxo5uxlb7qqrAfWD7sq9gKjRALQgS/kMpmLXBKQJvCyUaptaMb3d+KdZNY5Jpvt6ffTXsd+MUATkcjEv5CIRVKTOCPb1ulSI4Dxr89aw0YrF0M1DweFtQm8YfqogW82bqd4dv60h//6wybhv6awxi73z083HjDFjTqzZGK9pVG5760I8hqumG9gWw3I1z7EJerMBK+OyGw3U6TQ/5iBMhJql9I35SRLuf8WzZSHzmzzT77pRjhD+GOVZ6b6u9K/WxsVSnZc51+XmmicTuBuPDXKH9bp09dX9oEQfECiMNC+UOVdX9j713gPlJ5lWnIbQeaatpuwcFIL+0QkbinOWv3B9Jlx0R8/eRTnaQhKBEzJpO3iENdN/xNggj4TrU017pJ4OtjgJifd+1xhizDwXcxyRcEdQhUROTWqo7QGWcq+g2Ei/inlR64zTAWM9/C1P2Fen8QtxYtAdLoo4xycmG0PXgt9UnBK+Q+TyvKiuUeRhywBoW4wgxuSRp8vOtSLWAdAJc7x+jDg9ePBBjqlAVGKqiVJ5YyRFGq86KG0UMoq+WIPTCP1T0gYbBdhFSSDIicDOOn3pUGadl2grqqyAT2DgQtJ0Ylz6wvYl6T6rSbGAL7D6Xu3e64la8O5szmEmCv3MpIGAYg1uXIi9YShuX06Php+NlocE4rAz7VUIyCHmSy4o/RX4Z9+wQ17IFbB8C+fWpOdiq8x+I9EPWAehaNe9xPkfFxSxEBewBpYZfyiwu+RXg==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "900");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();

                var payload = new EntryResultModel()
                {
                    CampaignId = 72024,
                    Cq1Response = "Time_consuming_manual_processes",
                    Cq2Response = "HRIS_Software",
                    Email = "tczubak@madisonlogic.com",
                    PublisherCreatedDate = DateTime.Now,
                    FormId = 14032,
                    WorkspaceId = 25,
                    //LinkUrl = "https://softwaretrends.com/whitepaper/hris-buyers-guide-4",
                    JsonResult = "{\"WorkspaceId\":25,\"CampaignId\":72024,\"email\":\"tczubak@madisonlogic.com\",\"form_id\":14032,\"publisher_created_date__c\":\"2025-05-30T10:22:22.5208006+08:00\",\"asset_downloaded__c\":\"\",\"link_url\":null,\"cq_response1__c\":\"Time_consuming_manual_processes\",\"cq_response2__c\":\"HRIS_Software\",\"JsonResult\":null,\"IsReprocessedLead\":null}"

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
