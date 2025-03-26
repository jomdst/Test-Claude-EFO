using Amazon.Lambda.SQSEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraSubmission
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMYAJMZVU3");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "a7JKAcAnzwyCr8xc6I/nk4tyVYAck5MhEzqSIn4p");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEMX//////////wEaCXVzLWVhc3QtMiJIMEYCIQDUuH/Iqi4FO8ZbL42RD5ROXr4ssUCluElolhs7OS5/sAIhAMLl3AdpGu5WqW+TrSR3kiaK5u76gOnfeBENyLGw/YHUKpkDCC8QABoMMjA0MTE4ODUwOTA1IgxEirsuv6rl4fcgSB4q9gI4EaNqBSBVFN89BsB/ZNzEjFWmObYSX0QylPxHXK8ka7TjekHOxOCz6UmaqzSEQongNaw6yE97EtE0vS2nGXx8qwSgFDhbhtCeiSM2x3LcosmO7TuVjxqUt3equgjjFhNud5kKh6eRBOxlh1F4xKKXLNpcUZnAU2tvPJNLzWp7LFQqNY3t6fCUjQbQWlTCZFrxXG34W1iMMNMkPP4lPC5y5zSJVWU1LwZROM0X34iGAoCjW/LimqnmDGtO+NaBIyGjolQ6QUs+dMCGHb5KB4GAaRpARwcDKHLYsuMdi3d/jFBZ/3psFV+PAfnXG19CgByMDIYNEnZXOrd0yCRSDKesCH30D39DSoH+UUirYejqQ+WUPSr5rqnXuFakcTpOjkb+AReYNzbr1kMbVsntcF5y7zdWDt8l/p1OuH5n2EicC9NSdZC0Zwr1wCGOIcxobD8sSeKZ4+TKs8Wis9q3BDFzRMqAxGWovb4RcM0KpoLIM75XDIeH6zDegJC/BjqlAeQP9dWmThI1PMOHtyiruV8U6EIIeARuGqNqyYh2X/xDjJNXbSZO++m4ukMxGi3SxGmlWd56Yc9/uPwYzT2g6hJTKuRuAzzh4Xo1mkTBkYkPfOExLwCaN6gSpiuTth4kAbHKAs5MOn9GRFkOIWOpqsFtLXEU3pQ/qS7CqoPRqP/CwRLkC4aeX2UEWhrj1OeqE0yoiKsv+28CspEMIhe8di/Jg9ivFQ==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    Body = "{\"ContactId\":17870327,\"LaunchId\":28594,\"WorkspaceId\":26,\"LinkUrl\":\"https://sqa.theenterpriseguide.com/whitepaper/keeping-employee-records-everything-you-need-to-know-4/?ddg=70382dc9f27140beae2111c22619ab1d&frm=13832&utm_source=adestra&utm_medium=email&utm_id=71551&em=$AMF_FIELD_email$&cq1=Time_consuming_manual_processes\", \"WordpressEndpoint\":\"https://sqa.theenterpriseguide.com/wp-json/\"}"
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
