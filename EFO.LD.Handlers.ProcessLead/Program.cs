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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4OSAEYZV");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "uzzJKk2b/Jhcnc+khVOYQZgv7El7qDkBDj8Kuy8p");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEGMaCXVzLWVhc3QtMiJGMEQCIF3Gj/OyZzke+EkvVr7onS1T1ja9WQAiYEev/aGZy6IrAiAfmHKfWHVKQagoStEYw5/G6lO2kY3p5+2JklmZsCyKOiqiAwjt//////////8BEAAaDDIwNDExODg1MDkwNSIMyApPQrd3mEB5DBr+KvYCvqbuVwQ8ZcvTiS8iHrZTOn60/lZC0Cn9OWvQU+rPL/wwyVgaEWeUMMLBEeqOzhMqXl7GrICaEO2A60z5TwVAEpMmSKHRAc4Xgzf8QMzxBNrZsKnJOCLEUZ76oOj16LgWVObxsO0rbpj0etG4m17ybsf5lPgmq9YFlDH3BJhwxRtf0fjkbhRKD2SDlhPljR+buSJOPfpVNGPSlDIteG8voYOy2p83bQi1a0pbL/wgJ1pwOABVhSkJbxvpJ4EK4weGeSznglMBFvO6riIF6LTKyJT8G8fEcCBp3HkMLyXOkBuaHtWhvmVVnIgbOEPh5OJCBJrZtmN0CWtOw2M7HpBPGVQzEbMUhqVuyH9TFa/hUei45hJSWIeeAJ4ucXTufeZ1QUgEH5UZSRgctLv7zwGfcKdNzRUQ6aPNEUYnlW0NQqyqcLE2Xg9BqjNdu9L/dl7ecJc0D2hSftYsBNrspYI2+74c8cmPAnORkK8ftMfHQgmBOze56GswhJujwAY6pwHxCBLIlfnqgPD6B+f+U6WaACpgDmAD6MVgJw4+e4JqW0JUVW+lyqum62QyW1csAaI96VeJhQnCe63wBsn/NbeVVGDM59fLTtMld5O/ZKsLs7TWWTC6np63ZO+PeOhWytDyVoKxmKV9JIemn0PC1xhv6Nkr8GRC8Xu0yowUxQGJqWqKtdHIttuRmaiebSOkIQfQJe+s+IfOezEYGcr/zLmr3kr6Tm0ydA==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":72023,\"FormId\":13832,\"Email\":\"daviddicarlo@residentessentials.com\"}"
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
