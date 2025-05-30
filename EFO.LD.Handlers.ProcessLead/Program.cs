using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ProcessLead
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMVVKHAD77");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "XfFlK3D5l+a1yCJWhBiEHG/fUBqJhi7TnK/S+woh");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEN3//////////wEaCXVzLWVhc3QtMiJIMEYCIQCHPdqA9DfLAFmLrW+h2TdB39xAOTrNSfLaWS8EOIfVVQIhAKsxpO8+9N76olW97c52pTR1Gf/L8uyz0EEAF6eqNVZyKqIDCKb//////////wEQABoMMjA0MTE4ODUwOTA1Igy+Cxp1J1FY4+HARNgq9gKuei1KwK/D6LDIkk52RuUOlSsnBs87o0AgheJhZaxzf38y6Yqtr7sWmNrzeNZrC5gLMu8dsonT1v+sRj0/8rNlYEwVOzn3RdytYDlV2WXkfKJ7xvBB8qBdDSNTrcOKpnKBxCS5IgiQ8mb4oevrF1sANm4UP2S0HTdqsHaCfNvLlTQ4n4ggYhuQzOJo9MrylyouX78jLPpzIDl8Ks5GPz+dMeZXPX4JBbfHUXi8zPhe8UkpMGipj5Qam7YnNe59uVJ+tIUy7vy4Z4HhKWtG+e+FrPngle9Ba70cdRLpsvMHZUzjR+jD0wOA6FayGxJ9s6U/4Yo4rh/fM03/CFyf1yb8DW70TmCcRBfjO/UGeisJC82A7l+igZujag7zUF/LRQ2Kq/44hvmdoOrq4yCsVwRWaCZqQq6q00opb3MzFeF8XgaY+ispTeUEQRwM8Nz6z8KU2yAnKJLVigPuaq1ZP3yHc/IaoVPk2ZCIAvG9DlsQ4AoqZ23FoDC30ubBBjqlAX+J9ETTtbegYWQUQA84kgnS8XmHyoYxjwxfHcXrFLpKFSr9i1dilst8JemIiaWGdCpT/8i48wVtcob0fDhwcXR50ogNTW8Dj9Gi6wuxJu9CFcM7XWIaazz4XYJTWq6Dh72BXdFM3BAYPUw/iKu9R5EHAfrk/KGOT++8zwG0bxMYZDHYDoYjAabJhd+qyxjA7KmEs6aFHPMRs2ah78HQE4jXoskfvw==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":72024,\"WorkspaceId\":25,\"FormId\":14032,\"Email\":\"tczubak@madisonlogic.com\"}"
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
