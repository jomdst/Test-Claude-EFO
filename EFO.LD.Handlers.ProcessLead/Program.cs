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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMSZRLBJGU");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "sosmUQFlQsBGwp6oG8CKojXyMjXU9Ls/JlM9Nb3U");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEND//////////wEaCXVzLWVhc3QtMiJIMEYCIQC8hVmpyxBXfxfxAM4DS6Wd46YDMQ6QgZPIDiEIctdH1gIhAJNsC5FQNK9nTg5xOX1SCRaqrXgr8G5YmCKx0TDu0jAwKqIDCJr//////////wEQABoMMjA0MTE4ODUwOTA1Igxo5uxlb7qqrAfWD7sq9gKjRALQgS/kMpmLXBKQJvCyUaptaMb3d+KdZNY5Jpvt6ffTXsd+MUATkcjEv5CIRVKTOCPb1ulSI4Dxr89aw0YrF0M1DweFtQm8YfqogW82bqd4dv60h//6wybhv6awxi73z083HjDFjTqzZGK9pVG5760I8hqumG9gWw3I1z7EJerMBK+OyGw3U6TQ/5iBMhJql9I35SRLuf8WzZSHzmzzT77pRjhD+GOVZ6b6u9K/WxsVSnZc51+XmmicTuBuPDXKH9bp09dX9oEQfECiMNC+UOVdX9j713gPlJ5lWnIbQeaatpuwcFIL+0QkbinOWv3B9Jlx0R8/eRTnaQhKBEzJpO3iENdN/xNggj4TrU017pJ4OtjgJifd+1xhizDwXcxyRcEdQhUROTWqo7QGWcq+g2Ei/inlR64zTAWM9/C1P2Fen8QtxYtAdLoo4xycmG0PXgt9UnBK+Q+TyvKiuUeRhywBoW4wgxuSRp8vOtSLWAdAJc7x+jDg9ePBBjqlAVGKqiVJ5YyRFGq86KG0UMoq+WIPTCP1T0gYbBdhFSSDIicDOOn3pUGadl2grqqyAT2DgQtJ0Ylz6wvYl6T6rSbGAL7D6Xu3e64la8O5szmEmCv3MpIGAYg1uXIi9YShuX06Php+NlocE4rAz7VUIyCHmSy4o/RX4Z9+wQ17IFbB8C+fWpOdiq8x+I9EPWAehaNe9xPkfFxSxEBewBpYZfyiwu+RXg==");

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
