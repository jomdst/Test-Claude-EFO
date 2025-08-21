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
                string accessKey = "ASIAS7BTOPVMWWJGOZDM";
                string secretKey = "CMrxfe8jKxursxbzPLxy10xCOuDAdmNSP1skqElF";
                string sessionKey = "IQoJb3JpZ2luX2VjEKT//////////wEaCXVzLWVhc3QtMiJHMEUCIQCm7J8yaJXxq6QlZmpAWGYCoAwmi/AUzmXF6nr0csUL1AIgD3VPY9X2dKXr0JgZxAjcaO9pokLMNBUqvVylO+FBm14qogMI7f//////////ARAAGgwyMDQxMTg4NTA5MDUiDJjDMha8V95S6RglUCr2An0aYxSBj5gFdgH7qTcXY+so1/CgCEVl9Jb9gR8sMc/tPpe2wZ8LQC/hooBa1yAuqu+s+mQlhS0P6wHnGcryGiknAB3DnN9yxM2k+R7txEc6DDbT2X+apOF+7ZSjZrpnSu/OKo12j3/lGyHPigFjJ6oOsJqa4mZfYTc1vxCCFCaWh8ZO8K1pX/TdgMF42NOcGLMXwc2GYwzkY+rmwBXlhsdTGMVnx85rZ/vLMKz9I4xU66SQh6EXvU6qcOg650TKxGwiGXyyirzgqoMy6dhaeHlmPCf8UXKrbYIlo735iTkrHYYBxDtv9r2W0FM7NswzANIKnYqjr+0dxxK5HftkdIBBIqheyYvtIw1MeFI+5H6PWamJo9JEkDETEIPpF02uO0ZpN7isG73nOYEhzknTdWPFfTZ7zL8+yx/FBy84Rg8K6/6F43IsYQIicuRgYeLctw2qHfDysGhHNWAzJ9yqFKbHtRc6KgV/MMudbSNZGEOr6RfSyZRbMLybnMUGOqYBlqYWLVBZ0WuW95i71iXWn35Uk8dgZv5hQBYJ2AfU7QElx+/DlzOZtRCYFzVsFnfkyUlzOCnR1BLkOLwzmeLvCOUD78Nw6zTKCx5iGy2056KY/l4a2ThLiG3liwYzIkUQhJlFltN5Hi932efCtHDm9xQs5KoL/OewqFhw/PcHS6fA1ewFVXv0R14LGFgGh5VFymYlxT0oB7w7kryiIkamtJPgmCrM+w==";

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
                    Body = "{\"UploadedFileId\":28,\"RecordStatus\":2}"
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
