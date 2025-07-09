using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using EFO.LD.Core.Models;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
using System.Text.Json;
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM3NANNP62");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "lg8u61CIaFXaOLK0wukE7xZdGN0HcJOmKpqqRkW3");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEJj//////////wEaCXVzLWVhc3QtMiJHMEUCIARDWts5xRNx5KwM4abQ/T5Eu3gMuZ4bIzM/R041PArKAiEA2/iSAtv5dXGpDAcHCq2HN6CPwdJqsRoPewDQFS/45RMqogMIov//////////ARAAGgwyMDQxMTg4NTA5MDUiDBHgsnsMVdf7R/sDCSr2AiO18SWr5nxLL2Baqw8ZiChGmjFgTrNNULa15vIEG4iV3qiiI7BtAV6PFvH6J5urT421UIKdwM+02WZwV/uwMUfPuJRcxqCrdyfiB/TcsO0XcTCGCj8JpPHI2jS68wpy2vwGZ4Y16zmUhSW6PoWW5x7HIhEqQ8Owey/cCBse0U0WDqzZD5Gjhz0WOghbiWKrbMadhKhqHRH9AKgav1B7hm1lwaHdFJRgxS6kg7qi18bfT20iBCU+szvx+VEGbdxiIvcvKnfSeojGpXVgKcRGhqpqyiwnac5S8tHMPq30cC3AHoFXpnBArKNmoS/cP6Sl6oB2JKFlzg/AG8hLl6hN0r++AjDY1l4u9laX+6wUqd2iXfBKWxZ0Y3KlI6Q8233Dw5Z/pgsBj/SPA1UyeadoVFXiXShSQH78hnbWGHTgib4UBDrnKYu2eXeI9xTF3Q0UyPqRkmyIrOlPmPWSmfUYTmZWSDDeGUkDygm8X96P9U9Kg6V5GPY+MMXOuMMGOqYBbearNWACc2ujenYf4hMCm/QXWyugOQ32bXX17g3nfTmSYWZdaHk2bGHwltjBUHZgq9T2VYesnevGUoBlslXS9jH8z1/JUqWsv21WwxDa7vIGGsMEE9TCMgdfSbo7yMacIgMpj8lWHTIQaxbpC3SpaQbOEHZTziVx9Fhp9JP1iEapkV0rA9nfXNLSHfGQbTXCVmU7Kws3/zzyV8YaA+QBSIpbkHg+qg==");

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
                    CampaignId = 72370,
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

                var json = JsonConvert.SerializeObject(payload);

                JsonNode root = JsonNode.Parse(json);

                if (root is JsonObject obj && obj["CustomQuestionReponses"] is JsonObject customResponses)
                {
                    foreach (var kvp in customResponses)
                    {
                        obj[kvp.Key] = kvp.Value?.DeepClone();
                    }

                    obj.Remove("CustomQuestionReponses");
                }

                string updatedJson = root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });

                payload.JsonResult = updatedJson.Trim();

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
