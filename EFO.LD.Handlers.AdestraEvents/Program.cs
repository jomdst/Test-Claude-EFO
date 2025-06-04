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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMUGSRZZG3");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "AqyRCtJmRaQ8x6lnOfXnFPtm1z3jD0s2UrwQcRkP");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEEgaCXVzLWVhc3QtMiJGMEQCIAwnVt9h+neGpGj0PhyJNtlckSuoVo/BfXw77oN3cKnaAiBacpeO545InR4BVPJmUDk8xoHcCqd3fteKuAQGuq7vByqZAwgiEAAaDDIwNDExODg1MDkwNSIMAWHjfD2phJsF/Va9KvYCQ+RRFmzREtfthUsMa4kZkgsygoc2Efh9oHInmfLVNuyUlORtu+JYQ4VaxeKDDjf/qM8efs8h9rz9H9gNPBlyujEbDm8u5lyZKgJc8gUOjLu5TSc9VoHjox7aCsiBd9BjrylOupUMkHnlX7SPJ4ClLrXrEmzynnUGHil1yv2w8QjPdWBksihLESEi6VeIp+5DMbAkzDEiiJhiNWvHrdCIiaKa8+acx4KZqU5QsZJ0R+hDDmiSA6kHCMgcpdjOM9Ca7vL5g8MOpMzeEclvCXBKZFLk99SI5vln5icBK5tcOHiGIEZTjIa4bpb2eK1+q3lIZT+YGrQMBaPNR305uBAri/e2n3f2xZhCGCv98GQI90ZGg70NEWOUzagecHF80ViMScilOIlgMKZOwmNxOHBtUIo5yUeWbJ9VjTBSOYnqqaTN3sBvauU0v/pCSyqDtBOOohuyCr3Et1hMFP4kBodrMH7m+xbbxWaCvzofz90YkSoMx1MMmNowu6P+wQY6pwHl6a+Y4wQ2zCr3RAAXMrVgdU6qHUiWgcChsv4Jv0EvStPdT0PztYdNB+HDypNIXNI2LdOQt6QLhjyEge7lrGqqoYXLwNCm0j9uq2/j/9qycq0DGpLPIH95OE1Jug0YWRBC3n262aX9yJy/xwM+sr7SyxhYHmOrtB/F7F5MBchMyfC7V5sjlOujalzt4CJhiP7FfaRapiJHH8kIRMideUkENaxwcDva+A==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"LeadsListItemId\":59493,\"ContactId\":17178428,\"Email\":\"kagee@terrabellaseniorliving.com\",\"WorkspaceId\":26,\"CampaignId\":72561,\"LaunchId\":0}"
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
