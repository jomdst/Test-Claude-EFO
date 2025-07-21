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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4G7TYGSL");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "hXd9X+TyAXQeTzeokyS5gzqtU9Fe7TmInyvMUlQy");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEL3//////////wEaCXVzLWVhc3QtMiJIMEYCIQDLtSH8/hcjT7dvkY1Hm5v23MZ8Y1B+jjhYoqIUI6gv2AIhAPASDO01ENMQkk0j+v/fD44OSK0pxbSoDMGAWLSdVrKnKqIDCNb//////////wEQABoMMjA0MTE4ODUwOTA1IgzaAEuj3/laMwyFk7oq9gLHwruShM9J/Uwg5135H6fnm+Q9PGAp0qb5vjOs4VYndXDG0fBhxee/dMhgz5BKoJHgHdfmg6P9teJYMgpGvq2fRI6bEPPtN785O/FBBtHxPU9WtIA2He4Yr+haMb5QDNhE3zUA6gdfCGeFCZn4YV4U5Qfc0Y5974YmdmqTyyUHOOOU1HkiRUACIo04h1PMlvGDqlD0R9yoLnrRK7N3eLrFHr8oZ4crYV2OfoiOHU1KYLiTZbAMLYWZZ9LYJinrPBNPanV64W2NQjlKEJm5QoyPu2KC0gJ/SQrjWurXpMrB4z7w03TRzxJjF/UdmQOOBRyOyecJtm/oipxLb3RBaLx4y5dK1l7i6/CgnZALEllEPS6XNj7TRmkbrNMEgA3kSp2ePkBS+mtqXrR/5qzK0kZPVsrzrvdmEVkDKtqeno9odR74uYizYl6V5vOkyN9KYZPOXd513/+za5fW+CCovY72BfPKSeTkJygCxRu+Ps/EtH/a0uwgQzDw+/jDBjqlARYszqwLeivpHalFuB27dtBv8bvwN1LXHds0DgS4sGybBOCvby46r0bkhhz72kbFPzGAl4AQBHDfCzHP8/L2rta06+gPiloVAB+OP23kDlmx9028mlCjSx5vNSlkUmQF/ah0K7VRKnt5N1/oQNPQOpJu9okKU2YF+zeYdmRWfh8UC4coPdiNruZqG9hNGwNPMRdpTd6FGzy+trQguFRQukaD7WNkcQ==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();

                var cQs = new Dictionary<string, string>()
                {
                    { "cq_response1__c", "yes existing design" },
                    //{ "cq_response3__c", "Dev Test" }
                };

                var payload = new EntryResultModel()
                {
                    CampaignId = 73289,
                    Cq1Response = "yes existing design",
                    Cq2Response = "",
                    Email = "manoj.rajagopalan@martinrea.com",
                    PublisherCreatedDate = DateTime.Now,
                    FormId = 15299,
                    WorkspaceId = 25,
                    LinkUrl = "https://softwaretrends.com/whitepaper/revolutionize-your-factory-unlock-intelligent-robotics-with-adaptive-computing/?ddg=751304b8be9c47b98ac2c3f20b558447&frm=15299&utm_source=adestra&utm_medium=email&utm_id=73289&em=$AMF_FIELD_email$&cq1=yes_existing%20design",
                    SecondTouchTimestamp = DateTime.Now,
                    SecondTouchAsset = "",
                    JsonResult = "{\"WorkspaceId\":25,\"CampaignId\":73289,\"email\":\"manoj.rajagopalan@martinrea.com\",\"form_id\":15299,\"publisher_created_date__c\":\"2025-07-21T21:32:41.1893319+08:00\",\"asset_downloaded__c\":\"\",\"link_url\":\"https://softwaretrends.com/whitepaper/revolutionize-your-factory-unlock-intelligent-robotics-with-adaptive-computing/?ddg=751304b8be9c47b98ac2c3f20b558447&frm=15299&utm_source=adestra&utm_medium=email&utm_id=73289&em=$AMF_FIELD_email$&cq1=yes_existing%20design\",\"cq_response1__c\":\"yes_existing design\",\"cq_response2__c\":\"\",\"second_touch_asset__c\":\"\",\"second_touch_timestamp__c\":null,\"CustomQuestionReponses\":{\"cq_response1__c\":\"yes existing design\"},\"JsonResult\":null,\"IsReprocessedLead\":null}",
                    CustomQuestionReponses = cQs
                    
                };

                //JsonNode root = JsonNode.Parse(payload.JsonResult);

                //if (root is JsonObject obj && obj["CustomQuestionReponses"] is JsonObject customResponses)
                //{
                //    foreach (var kvp in customResponses)
                //    {
                //        obj[kvp.Key] = kvp.Value?.DeepClone();
                //    }

                //    obj.Remove("CustomQuestionReponses");
                //}

                //string updatedJson = root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });

                //payload.JsonResult = updatedJson.Trim();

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
