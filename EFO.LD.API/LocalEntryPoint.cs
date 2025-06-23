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
            string accessKey = "ASIAS7BTOPVM24BXNVVP";
            string secretKey = "Paaya+3nBzz1QqJXopEa9qbVk/o7pODcCnxRFkY/";
            string sessionKey = "IQoJb3JpZ2luX2VjEMj//////////wEaCXVzLWVhc3QtMiJHMEUCIQC4zDWXElb/onfF4LUq+DIvh6kHKzXoxwiCdXNiUwiB4QIgWHi5CGLjhI8S/xD3HrWhFg2Uh1KWEljgxTmYqnhymHoqogMIsf//////////ARAAGgwyMDQxMTg4NTA5MDUiDPXe+728CkAs865Oryr2ApUkcmNHe2rht0HMNVQhRk94ZNVYSlulGGta7ciH+/+EPgZh0KzoqiKOr9E3KYwcJg2qKtAbDe/godrhrkraxD2nsr1bEckgRJn6O3vRYvkU5/eCLJbrBBcptEl2unXV535j2ksiNkw9U+Z6DYoxJTPL27MlGRYaum/RIPRO6kDctnVzde0ENbzZJ0N0ryCodiTKqI3gKSH0Ua56rWs0lv6qB+v+4NuoXpHH9jJOqsAC7vUs8+UAfj2Q8nfBba++iZjW4EvfEHkQoBmaL/XhkeMoc9PkBKz8KhXq1+zxdjwGSNrijjQxCv1a84acruvF9yPgLY9GYOeeMaHhpPPthJ/qC9Qcx+x0l1a1YhrwC95dz2gFNsInwwabLvfIgkmNKxacpQoHvAVlduLO3iE5Kd0MoTTXKgq1Hsqofx+/ltOmTY/1Fk1shCEht3BZ7J9DNEJORCuYVyE5GQCWHCqZ0JpAK2cJ2eplJyTY5bdgHJ8Q1N0PHoKsMLfJ0sIGOqYBvzI6AUGGZkH8XnbVdg2b+S7aKm+FxBiDyEK8iyvraXniyuLMAMduUlMgSXJIYUdP5Odtq/swgdJ89yljviMPdA83O7DKzwmEGdKM9zJRzDoP/4huNszMDBawBR011KbeqIMubtcfs9UjPfcWf50ygh57bLZ5CkNgeTgTexy3e8PveqBIeAJsiD7aeigz1lJKLAl8ymLMlTXxJTUz76UMJy8tsqjRdg==";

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
