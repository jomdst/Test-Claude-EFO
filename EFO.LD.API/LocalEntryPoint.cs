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
            string accessKey = "ASIAS7BTOPVM7S2VZ4J7";
            string secretKey = "X0qokxzgO1bABtHTZoDcq4rEJGKoKxoVwZmboTn4";
            string sessionKey = "IQoJb3JpZ2luX2VjEPP//////////wEaCXVzLWVhc3QtMiJGMEQCIBbdD65nAtZHfJhX0pUf/YWDX5qXI5nfLZMhjjM5BBNeAiAS2cSwWLtTeRMTKchPlQ7uwTcLTZUH2ilJD3UZ3j1AgiqZAwg8EAAaDDIwNDExODg1MDkwNSIM5o125e25pCjWqdtDKvYCh8G1f8ysHylLVZ8yTd8VDfmiR0PR2RwoycmlessvfxV4auiYJIuHqsXZBT2RfQgA8m6J4nvIJ0hgEbwGwWXE4u7cImk3ZTrBLKLyyc8qpkAjSR5DjSl5jht5Zx/AFTzXn4a6+TvY5KRdRO/AF0+l9oZIwJQgEJzz4JFlyQTwdjQpU60XYqZVKZ4wJvZ1MIjdQFkZvwUeJcG8llezD4iKs8wBoBKeLo2ZyVg56MdwqefLRHJcNGNhMrXoI6/4f3w27vxZRFv62MJam5xdCfL+bnO6aJNqIXXDutmpQo4Z2G8wiREDQMMXw8Y05MEjz2dd2lMHcXZzggDeKve/ZXqJoy/fp5I9gXu+Gx8lsdRS6JSH4VTE0nR6BM4+bjdCipxvMHRSqLQQtLlnjqTfeeABDF56G46WjkMWSUUsbkGh0ApxAiVAGZ7X67WRMFLVC4pE7m9J0vc9z7wkqneg88tLHRyk0EsAa366gmfJ/auB+JBpw1G16pEw5pv1xAY6pwH7oZIO54i+JNzwlRFo8xKdV1xrd/uhjq/phMuWfTrSk7EiuhTPKeSGJsadTsrEF7MvtDkfdFqOolG3eXlIbj1VnTwzha6bNlqvmUxPrb6C8XST/+o+kY6sjXMV1+Fw7JC8tIHqZBzZFTUb7antfSYJ4IayrYfQ6GYJ0mTmhjGHghiJBOWlNvcbQ19oV2uqzarQp7sGJDyIIq7uLTdQ+U5mQn0+a5AbTQ==";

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
