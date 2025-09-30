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
            string accessKey = "ASIAS7BTOPVM4RS7RQ76";
            string secretKey = "LeJ17N8MeFnMW5MRViGhkCRdgfrX2ix/NFDzDChh";
            string sessionKey = "IQoJb3JpZ2luX2VjEAEaCXVzLWVhc3QtMiJHMEUCIDjwdB/qJyl0/6v8fNE/1Qb+6Fuhc3zpkxzXW/l+4UfvAiEAgEe7BdYzVzQ0OYwS5iUjMl5lEsAdCLNDRxr08h5qslcqogMIiv//////////ARAAGgwyMDQxMTg4NTA5MDUiDOMI/hrl+/m28He0bCr2AqkIyFyOVT4xXiEhStC4BBBuRVZkfkQ+DGx3Tf1thP8DtihuMx5+n4Ezk55QJsUv2ZAY5+EGJqW8eBunuCXEG7eH5cWs10fm6dHirY6Tkk/aopV53iWUQD7kAjjel8xWJTp5ylqgWaxnNEYx16zgydH9RlAHainwPvnKXOuVBC1XYuVvrnnNrK+jmE9Nv9IXtkUyIzfO2f4UtftFASo+T0pwJ9+NXgqaL1KPSILkr0bx5BE0NihOMmyIPL1UJ2ZHH3M+3qxYKb4ThfTPwqhUKuU+inKJydryNdkpn5p8kEHz91gY3RbOWfyIiDwi+bJyP/GwenQH2smgEmDd4E/QBByjupZKQ0dSSp27Wpv8wB7PlGoCNC3SMCsCsDjEQ77eQ/ywZXKJxqCvgYFXxmVMGBMxz8WCuKIKwssTqezVeAXAp+G7xrfoZKBP0iYpesZ5YpGCC2SnX5ub5DRD9kjRTRcTktUkv7HPFTok5vranPLNFCJzy7OnMMeq2cYGOqYBgIZR79fExhiPRaVdgFa5AFLhhnV9u8kbbLpOpFjFv+lvQ2A3VCEWo8ln+wQhzSSPSwaV4TYh1/BoB8rSIgkiENhaBWfkP/Yj7ncwHciWuifCiPCshyIVJsMoTZbDDDnwxGR76qngsS6/110wKNl8NtLp0UeBshchSwUCuLDjzj3ASH88Eoay3wrCjrB0u67rSlWQ2rXW90lWC9Z3/I1ML/ctXEt0HQ==";

            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
            Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
            Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
            Environment.SetEnvironmentVariable("EfoSettings__AdestraDLQUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionDLQ-I2SNfYtER5e4");

            Environment.SetEnvironmentVariable("LeadFileSettings__UploadedConvertFileQueue", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-UploadedConvertFileQueue-rCJL8YwRwZSf");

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
