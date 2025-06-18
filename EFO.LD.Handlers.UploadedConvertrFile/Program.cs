using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.UploadedConvertrFile
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string accessKey = "ASIAS7BTOPVMZHL4NWXC";
                string secretKey = "J8ZkJk8UgIMP8F2e6hkAcf8caGLDdXGQ7/AtiHkA";
                string sessionKey = "IQoJb3JpZ2luX2VjEKb//////////wEaCXVzLWVhc3QtMiJGMEQCIFf7hdoMDOuX7oZm4XusJwl+K6k7zMiIHIS+C9eia//EAiAkaVVMDgz6HCWDLrI2aXJrvAA/T2iFQpiTx1SVIfnrDCqiAwiP//////////8BEAAaDDIwNDExODg1MDkwNSIMx4lLsH/9Js1Zxs/fKvYC0HiaW2bDVMV9PrhB6AFIMofJNcTLkSXpcq62B2H+1Y+SjoRvoZgiuV/Q+dAEwQ1SqYlxGoqgIZijM3TC5ggION7OZCdmrlrfjBE1qoCG+DtiOR7ZYdS50iPLC+rYaHOA8pxTZZYFYsxz5EFtS8CYwJLQrI0fG9MGoykrCV/7T1+SX5Mys1kr3K/GOX3g1LoEl94Wcn9bn3NtmCIElDOxIaKI2msGZNyEIeNQC0tXXHPnI1VXgh6ZP9BROgYiNZtfj+2o/nOJprpDoDnFJOXXirI3Bj/DP+dSGROlWUvOZXwg63w6AgC6cILA7Z0N5a67bUgl+p2RJUpyXs1cBPxPHBhGr7yXoWJJMUHu0UQjEEA60+mCSKF0SfgPKK7Qwx30gb3EGAslFISRXjgkAY2uN16J7QJMI0F5p0PBQ7S15y1r7f5j2AicIUOTh+bfDtbu8ovjGzyy+BDe0ds7Zjk4/ZqiVJ0VB7pm3PWFz4q8vgjlQz8ZfE4w5pDLwgY6pwHOeo9DSJsyKsP52mRiQhRABCKeKpyAC2OhyP5BZCaClYFoJk9y8bF2zexWsQSIFTJTIzRZglj7HZRfhYMhyQco6JPYwghLB4QACu4TIWQa2ipe+s4+HnPK895fLv9ruym//j1bTPfeIgrR98vbdbYumXuW6jh+m6DJyBIq+vZVUfZTuBrPxuv7xeFe03DB9ucDaZslPiKhbwFx3FFDRBcQsqfea0OVtw==";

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


                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "976fad69-3c2a-4733-8f31-173fa23cd35b",
                    Body = "{\"UploadedFileId\":8,\"RecordStatus\":1}"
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
