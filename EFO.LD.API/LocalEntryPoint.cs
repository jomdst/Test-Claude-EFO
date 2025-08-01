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
            string accessKey = "ASIAS7BTOPVM76557IPJ";
            string secretKey = "q97Prik7mpfn8jMAfSp45tDgnY9IXESU/XGPyFn2";
            string sessionKey = "IQoJb3JpZ2luX2VjEMH//////////wEaCXVzLWVhc3QtMiJGMEQCIAmJxlphF5+OOoISFW6WPoByXEyoq9a1aLkpsdg8KDBAAiAC8CdXpneW7kpOmnz1prhoHknXCbbba64AU1PjA/fVeSqiAwjq//////////8BEAAaDDIwNDExODg1MDkwNSIM3+UaSkuZbmrf9obiKvYCNe4ki4j2ALqGjYqm6bDJ0cRR27nGfmoO3SsmXKyEK0XzXJ0arAtv7TtByGwWX0FexM45NjyIiisIQH3i2EdizE3UtXEMG10nyp3V9OCbGxJL1QNZRI9BZR3cr9sqldXtFo3GG+KVG0Xirvz2ez4/CMW6WL2LX7iyx6vi3QNa1Ll30YccWSq+fhEh4MyIeBvPjQnoDvLseHFcHB1brZ+sdMxvA62Mif5/tbj9x8XSGNntfb6jg+JzAi7jR0IhThbNhLQCmAmHcjne6B/uECrKtEVuV41ta/oCBnNNSDMPhGtX48pXgBXZ/WKDflDCxHnW/dkAIJC5xyTu8CTCjV6OmU9i9aXZWCyg+r0fLUHss+slPCS+Lcf0q84XNEmrzP6/sbe5JqjURScO4gFfO2M6DW7wYwG+0H8RZaR6KhUEfvrh2ANw+5iBkvIvsBBRyu3iz3V9aSnxlLi3XFB5I83roPGxCnfMbeFqLOKfiAETRHonq7jMcTIwivmxxAY6pwG7ATV2E3HJUkJK25FamacdB5XMY7viLCyf39uxLLVFOQH0hCs1G/cjl3utIM2qJY/15aTD7PyCmFFOOCt8YW2HlTmMU43mbqpd+w+aTllPBII8tQxwYNwELOmVuP18f9C0omZc1LSZoiMSuKDA1Nzpvg3qavDOSQGAl5oobMxKwe8zQxOfI0fRHquRWA3F7omBsXSOjWjFn7WVRqDI++HdlUzrVEpE1g==";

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
