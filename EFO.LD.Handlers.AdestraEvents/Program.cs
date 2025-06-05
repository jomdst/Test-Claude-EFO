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
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "STAGING");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraDLQUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionDLQ-I2SNfYtER5e4");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4U2SQWT4");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "hIBY/TC7X0bxjBz8Iukz5J3UsAKSDkXgBjwausC3");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEGEaCXVzLWVhc3QtMiJGMEQCIBdrPWuKmHoNMqZMxSrz3i0p5cdi/gNpm/7KqvUNoqGNAiATc8o2CFE1ezi2vqmroAHcTTHB5SoZdvqRtbStRW/fYyqZAwg7EAAaDDIwNDExODg1MDkwNSIM+MyEdYCmo5yMatpuKvYC+oVMADYa7pdt/rzh+fXiDq2RefnrCKIfmT8Lmz1Qamr8MpjZFgBDOHQoCInDo2NESCjqxIUS9ZPUHObKuPBSJfcg98Y8s049uy6nwmbfqoLO5n3Y2VvXZArgtGTFz1yrw58X/hwkiGRx4F2JsXhmpR79LXtsrjHNuqfWhdqAq+Ljip0y80veupWHeNbsHy2QpeneVEPDA9fzQeWdevp25OGtl2orlvck/SHl0bh/y2O2XCEp2wMqVNjyDVJAMtDVu3w8gHS9uqPEJru8gq80J+7utHESlvul8jSUYHt2EfvsyzKOIJKJ4Jb5gVXRqruK1Fy+HCozu0LodrAdZjsoUECR+EEwuRxzNymRoEJnuyd262DdvfCHADH8y73QbgnUVnqE4et2xwptZnrVkpRb8le47EvLqx8qScWCqIjbmgv076DYbU+rPMCfqTbJyv9OR9juv65q9Y2Jdgc1bBQN3rRJ8R7H85lxiPEqyCS+obwZ6eB6NmowluWDwgY6pwFAQDzN1M51bBNfimAWvb+BVULj/e6LzpLb1B72zJqi+FUk6KOCWytunVoqx2SU+sGjQvxoO6v45n5XTCEd2E9hsk9zqgW0lb3dbFOx6IaY0By+h3B7ATnpb2I5WlnFpK7uLctX8KYAO96+agAeICEGNE/zyx3j27iyj3DawVXVgcLqYO2A+ss2qjmK7gz8wGBCTq4jTAqpXKi0HTBJodLkxSu7Gcs7dA==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"LeadsListItemId\":59493,\"ContactId\":17178428,\"Email\":\"cpinaroc@basaresources.com\",\"WorkspaceId\":26,\"CampaignId\":72561,\"LaunchId\":0}"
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
