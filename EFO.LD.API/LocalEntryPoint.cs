using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.API
{
    public class LocalEntryPoint
    {
        public static void Main(string[] args)
        {
            /* Local Config
             */
            string accessKey = "ASIAS7BTOPVMVXEIVHGZ";
            string secretKey = "RPszW7B39DpqN165vZKqLaSkvKbNFH3yo3QZm+At";
            string sessionKey = "IQoJb3JpZ2luX2VjEH0aCXVzLWVhc3QtMiJFMEMCIG2f38Gtjs3LqUpJ/09yRacLvdeEwPYFHfMGozNtxENXAh8/GC5IBjqPTaTNGu2p8fLg+2psybMwHS0CtwABjmD7KqIDCKb//////////wEQABoMMjA0MTE4ODUwOTA1IgzFdXVtnVDhLWuyIiAq9gJKVa0yjz3+klpEC/uMf+3zjS0t6bQ/L9JUggWuzqc03eSg0wTcj0W6Xla8zUXNIre2cVMzVk21fXZa36CwLMg+lTxoLs8w3qolBLjt5Zf/x9tLcxy5ERDTXKMjx90lGh9aWryViVvbDhHaV2X9bvUZTP0C7raA4ckBokThRr+r8JgNh/52luMa3Wq0g4V2yTeWeYpHN9SKDgnZXIv0/7Mr32pu+P9dlBiCFz148N/snDV34d5iR7yBvIMW9qS46YzYy9Td2RZkuRzfqXzXeBxdYL1J6yB8JFgq5LUXuaKOIgxAcf58UeqzOXbtbs1PWKCwR50DwKyNhRZUCZ6AYWD4Ykuk7vAnlC52j1k2Nkrpg3MNNYQWc3ArV/wS/paDb+qCAKbMYhhAnsiAHCPGfX5WoQ48Axmz50S8/gaLwn4qjZKCwoepPDFAHi+ke+tBPW3+nszPAJ95r2IuXor+LW2Y+sBuTwCVOWC6w+GosCzsawROlrOEhDCIgaPEBjqoAQDcS7U7XoLZhoP6NhpGVo+LYBNf8Z1dyi+NrB0M+sS42pK0K9fHG0HxJYBJIaq2OpvzTB2Q47OlSCZR/3iaIpvAWsfixepDCiI4ouTdKPA8Kae4MzH1GzvWmIk0J8vfdIU0sXBuvH9NEg28qwXyS/7TE7Dt8w344HvszwIqg9+GeBE0/j5zxftm9f8s9yOeq84a78GFCzq7V2jtDhTT7aZhgar1A/s1hg==";

            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
            Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
            Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
            Environment.SetEnvironmentVariable("EfoSettings__AdestraDLQUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionDLQ-I2SNfYtER5e4");
            Environment.SetEnvironmentVariable("EfoSettings__AccessKey", accessKey);
            Environment.SetEnvironmentVariable("EfoSettings__SecretKey", secretKey);
            Environment.SetEnvironmentVariable("EfoSettings__SessionToken", sessionKey);

            Environment.SetEnvironmentVariable("LeadFileSettings__AccessKey", accessKey);
            Environment.SetEnvironmentVariable("LeadFileSettings__SecretKey", secretKey);
            Environment.SetEnvironmentVariable("LeadFileSettings__SessionToken", sessionKey);

            Environment.SetEnvironmentVariable("S3Settings__AWSAccessKey", accessKey);
            Environment.SetEnvironmentVariable("S3Settings__AWSSecretKey", secretKey);
            Environment.SetEnvironmentVariable("S3Settings__AWSSessionToken", sessionKey);

            Environment.SetEnvironmentVariable("LeadFileSettings__UploadedConvertFileDLQ", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-UploadedConvertFileDLQ-uEb5MROuBbpd");
            Environment.SetEnvironmentVariable("LeadFileSettings__UploadedConvertFileQueue", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-UploadedConvertFileQueue-rCJL8YwRwZSf");
            Environment.SetEnvironmentVariable("EfoSettings__ConvertrPublisherDLQ", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ConvertrPublisherDLQ-9perg80y40TI");
            Environment.SetEnvironmentVariable("EfoSettings__ConvertrPublisherQueue", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ConvertrPublisherQueue-yRZqBrgYH4Ap");

            //*/

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
