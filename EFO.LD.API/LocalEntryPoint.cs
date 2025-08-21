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
            string accessKey = "ASIAS7BTOPVM6BC5JNRS";
            string secretKey = "YmUDL9H65OGh6zl+aSv30UFQvEXoBuy91VAmRL8O";
            string sessionKey = "IQoJb3JpZ2luX2VjEKf//////////wEaCXVzLWVhc3QtMiJIMEYCIQD9gxvz0WJ4acb259IXpFLgwOwiiDCyN4oBPs7TrIqX0gIhALtarzv1TScLBy/d4RE5NoxfewAZa+gdh8mHmjvaYbZhKqIDCPD//////////wEQABoMMjA0MTE4ODUwOTA1IgzNWFQLhuVqod8g/SMq9gKjDrAnqrgVNNKyZZepWrUtN9jI+DCiJosH5suONw8oKZUh+6CT3g6FRkOD8pIHGKTzda8uJEby3iFvIm+l0wezhPPMDjBQQMv5h+IVFRTvHjRyWp2athGiVrKOSjao0u/ztzgF7gzi6xU22J78tcvbxCB/IENlv8sx+QUwbNBR4E/HhBepGQEshiQnTscCKdhLPL1NkN+lvyZbDCZToGtboz2c3kTI3qjw6c9BljNRr/ZkxUsPaFKFoB/E9EHzZcHThDHeI0J+UXycRQ+9iaQC4gHw1hZ/xG7algdDoA87Mc8Z3EMUr4kVLTEAYLn8hLF4d8s0IQB7LYFibwJkqckg1eaV8jZfqvRnurV+OF0fKAY0LNiw3KXusDClEh0DOIv6P/rW4pMVtDcz1LJzE96YeqBI7PAIqSaUpFSh0WP6wTyjyOEDIhzLGbdYvniWmP0Di96KPMAFbMtWIn2yyij2Z45Is/4lhjKJ9HHhjEtqGCtQioSBSDDC3JzFBjqlAck/XiVRpS3FRrZSTP1Ypi/Lrd/DkfQfQQdS2/VezfNg7a9SbOgLyiFGFko6/WKg5XBOC8aKjSzNKWqUs0AJ8WcbWDVECfbYL6dwsYuvLamIe9aZ7wdp6B+rrngjOaHW6p6kLtAoWDj+z2VJZNddefxKLGIuxlk2holK6L+IiuvLbsQQrJKONcH4NmDgGUgric6WK1q6k3Y8nCeF6zGO6WPWICSj/w==";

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
