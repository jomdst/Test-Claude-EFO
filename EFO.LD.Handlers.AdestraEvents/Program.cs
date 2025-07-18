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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM25FEHMTO");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "PCE8lxVeNbgOz5C/2HZPIdWxgdf8t6vVKylNj8cp");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEF4aCXVzLWVhc3QtMiJHMEUCIQDjAjUq+LeA9YCmgKYvfZUB+o6N/THWZwYnbO+kbzyY4AIgQm0lVnALLf9jUZ54FG6HVTTbdwzT/vL1iSqcH5p353IqmQMIdxAAGgwyMDQxMTg4NTA5MDUiDDpDPgIsE681dQ+3fCr2AhaKE9rvV9Ze23UT7fbBwLJbz0WAFs2jzlVzDeyV7rvuFOGDCqZjGdZS6PSDqXEh3sV1E9m9WtAKmsXpmgE3a4uKDU+R9FJB2nHP9k+DdLJKYkBwB2M41O0bQuqkgpZ6xXABZevGC+dvMz9b+8UtvW0lLdG+kbBfhqVH3cnjJr4DMheWTX+ijq2y5Gu8PDt8lQEadA2C5sVUXzjXWweL2D8qZuiCbBuqbUBV4mP/QDfjtt7szkf5v3GJgVbKc6+2eFv2SAyS9dWgu3FaKS1Vz+6DIxrbggWz3Bu2sxYSqll5OILYoYVkPiABgE0PbKc7MPpb8cX/bpcgmgaEpkXXquJYDrw/NRSJXsCF+LhSbh3CJPAEYw0OjRIIRwUN9x/zg148YAw3yzz1VkgxR79Ni3RM5PqckdeZukBkMWYRP97y0KUcb68nxM+qYkLXquaV+SiFznz4f8S+R0N/omTVlvG0Id+wewJaHbcG4tWPbR2YpCPfRiT6MJj+48MGOqYBW2WShYDp3QfYtyZ6UpE5CUqKO3hiMiDie6F9txXX+Tw1iVJeocwBkUZfPEa5KX/1NbOkTFSfuSMDtV+4JHl/gT95LSZAesZvDVOxiWusfDNJzdVGjjO1UmLVHpTf6IGzxWs7MzRPKkrfby6pE9SHI5DEyFtygAlZy0zGkl+cNQS2VkkMNok3fclgN/0altyYeshNOPEXghTqTrc//guWz7qlXfdiOw==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"LeadsListItemId\":78389,\"ContactId\":21668154,\"Email\":\"ajenkins@netflix.com\",\"WorkspaceId\":26,\"CampaignId\":73240,\"LaunchId\":0}"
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
