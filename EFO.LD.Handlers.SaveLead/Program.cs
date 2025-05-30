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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMVVKHAD77");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "XfFlK3D5l+a1yCJWhBiEHG/fUBqJhi7TnK/S+woh");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEN3//////////wEaCXVzLWVhc3QtMiJIMEYCIQCHPdqA9DfLAFmLrW+h2TdB39xAOTrNSfLaWS8EOIfVVQIhAKsxpO8+9N76olW97c52pTR1Gf/L8uyz0EEAF6eqNVZyKqIDCKb//////////wEQABoMMjA0MTE4ODUwOTA1Igy+Cxp1J1FY4+HARNgq9gKuei1KwK/D6LDIkk52RuUOlSsnBs87o0AgheJhZaxzf38y6Yqtr7sWmNrzeNZrC5gLMu8dsonT1v+sRj0/8rNlYEwVOzn3RdytYDlV2WXkfKJ7xvBB8qBdDSNTrcOKpnKBxCS5IgiQ8mb4oevrF1sANm4UP2S0HTdqsHaCfNvLlTQ4n4ggYhuQzOJo9MrylyouX78jLPpzIDl8Ks5GPz+dMeZXPX4JBbfHUXi8zPhe8UkpMGipj5Qam7YnNe59uVJ+tIUy7vy4Z4HhKWtG+e+FrPngle9Ba70cdRLpsvMHZUzjR+jD0wOA6FayGxJ9s6U/4Yo4rh/fM03/CFyf1yb8DW70TmCcRBfjO/UGeisJC82A7l+igZujag7zUF/LRQ2Kq/44hvmdoOrq4yCsVwRWaCZqQq6q00opb3MzFeF8XgaY+ispTeUEQRwM8Nz6z8KU2yAnKJLVigPuaq1ZP3yHc/IaoVPk2ZCIAvG9DlsQ4AoqZ23FoDC30ubBBjqlAX+J9ETTtbegYWQUQA84kgnS8XmHyoYxjwxfHcXrFLpKFSr9i1dilst8JemIiaWGdCpT/8i48wVtcob0fDhwcXR50ogNTW8Dj9Gi6wuxJu9CFcM7XWIaazz4XYJTWq6Dh72BXdFM3BAYPUw/iKu9R5EHAfrk/KGOT++8zwG0bxMYZDHYDoYjAabJhd+qyxjA7KmEs6aFHPMRs2ah78HQE4jXoskfvw==");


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
                    LinkUrl = "https://softwaretrends.com/whitepaper/hris-buyers-guide-4/?ddg=c4fdbbc6d2494c159af8cf5c32b15610&frm=14032&utm_source=adestra&utm_medium=email&utm_id=72024&em=$AMF_FIELD_email$&cq2=HRIS_Software",
                    SecondTouchTimestamp = DateTime.Now,
                    SecondTouchAsset = "hris buyers guide",
                    JsonResult = "{\"WorkspaceId\":25,\"CampaignId\":72024,\"email\":\"tczubak@madisonlogic.com\",\"form_id\":14032,\"publisher_created_date__c\":\"2025-05-30T21:22:54.5412448+08:00\",\"asset_downloaded__c\":\"\",\"link_url\":null,\"cq_response1__c\":\"Time_consuming_manual_processes\",\"cq_response2__c\":\"HRIS_Software\",\"second_touch_asset__c\":\"hris buyers guide\",\"second_touch_timestamp__c\":\"2025-04-09T20:37:07\",\"JsonResult\":null,\"IsReprocessedLead\":null}"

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
