using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ProcessLead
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM3NANNP62");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "lg8u61CIaFXaOLK0wukE7xZdGN0HcJOmKpqqRkW3");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEJj//////////wEaCXVzLWVhc3QtMiJHMEUCIARDWts5xRNx5KwM4abQ/T5Eu3gMuZ4bIzM/R041PArKAiEA2/iSAtv5dXGpDAcHCq2HN6CPwdJqsRoPewDQFS/45RMqogMIov//////////ARAAGgwyMDQxMTg4NTA5MDUiDBHgsnsMVdf7R/sDCSr2AiO18SWr5nxLL2Baqw8ZiChGmjFgTrNNULa15vIEG4iV3qiiI7BtAV6PFvH6J5urT421UIKdwM+02WZwV/uwMUfPuJRcxqCrdyfiB/TcsO0XcTCGCj8JpPHI2jS68wpy2vwGZ4Y16zmUhSW6PoWW5x7HIhEqQ8Owey/cCBse0U0WDqzZD5Gjhz0WOghbiWKrbMadhKhqHRH9AKgav1B7hm1lwaHdFJRgxS6kg7qi18bfT20iBCU+szvx+VEGbdxiIvcvKnfSeojGpXVgKcRGhqpqyiwnac5S8tHMPq30cC3AHoFXpnBArKNmoS/cP6Sl6oB2JKFlzg/AG8hLl6hN0r++AjDY1l4u9laX+6wUqd2iXfBKWxZ0Y3KlI6Q8233Dw5Z/pgsBj/SPA1UyeadoVFXiXShSQH78hnbWGHTgib4UBDrnKYu2eXeI9xTF3Q0UyPqRkmyIrOlPmPWSmfUYTmZWSDDeGUkDygm8X96P9U9Kg6V5GPY+MMXOuMMGOqYBbearNWACc2ujenYf4hMCm/QXWyugOQ32bXX17g3nfTmSYWZdaHk2bGHwltjBUHZgq9T2VYesnevGUoBlslXS9jH8z1/JUqWsv21WwxDa7vIGGsMEE9TCMgdfSbo7yMacIgMpj8lWHTIQaxbpC3SpaQbOEHZTziVx9Fhp9JP1iEapkV0rA9nfXNLSHfGQbTXCVmU7Kws3/zzyV8YaA+QBSIpbkHg+qg==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":72370,\"WorkspaceId\":25,\"FormId\":14718,\"Email\":\"brian.sayre@jpmorgan.com\"}"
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
