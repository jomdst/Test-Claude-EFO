using Amazon.Lambda.SQSEvents;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraEvents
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMS6A7IOZC");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "zqB4OHEpFyPOP97Skxf2wyYq/p5rXr3KRQuq1nnl");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjENn//////////wEaCXVzLWVhc3QtMiJHMEUCIQDmMKgjA0MXu9kZIwlfMo/LEVlC/jiE8gWB+Ow56rFnwgIgPAHmaBjI6GnYyzgaVMIbF/5UbDEsC873B4eTpvFJN+4qogMIov//////////ARAAGgwyMDQxMTg4NTA5MDUiDLqb3IdBQeVIqXqm5Sr2AlevUW1jO7rOAnQcR12GhB1yTrcIP6BVDrQdIIUPG16GiIfqwO0Y43ADx7z88GZzCL3qrZb2WPdvOqlPb9EEvc7uDsVmT5DBUWCU9++xXSiLWvPelkNn61746hablzRiVbWwo4Av0p8Y3Th9se5BmwGG2C24vc4ONJ7djeHiMJV74xgBKb3QNVzV0qoOWpDqor7wJfzaBYPOkP21wwiTOZfb4LIv6nN4L3j7nT+JgniiMuND9lEhPwyLBo2Z5O8+3iY2NbMFNMi/JhV5QWTnvgujPz8zcbkDaAVT9Zwix90fpgcz1phLWC/UXqKGI9dzuP9oCpFdMp47td26Wj89DNQf72rq38f1QyN1Hu5o5bKLUxF+uw3yZ7T+pIq53eL8CZ8twn6zVI21aQD2N1BHIvrh8BUJQ/mbZlUK1k3NPQzAgJjDMWHxS4THf7wu0YoC63MlKb7rh5AG7gNPlthBExX2kofwNWWkZIsLwBV3kVeswCFfAUQiMJ3h5cEGOqYByP/lTJnm8EN8C9037anOfSE/6/Dd21U4MDk1sY5ckyTWJERA552XsVwmRsHsOufEXFu0BrNs8/taORpW9BfL3daxDHGrrIBUQwWqKyr0ll7phsDGbRjqGXmIkiEClP8C73NItHfihenAJn9UObwq/x7LSlh5wewHFNV9q3dr6ZpJpeTuqV7328n5bk4+BxOCo+eiK2DF72C5h1k+HoKUJ2fSJ7fwcw==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"LeadsListItemId\":38802,\"ContactId\":18533227,\"Email\":\"tczubak@madisonlogic.com\",\"WorkspaceId\":25,\"CampaignId\":72024,\"LaunchId\":0}"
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
