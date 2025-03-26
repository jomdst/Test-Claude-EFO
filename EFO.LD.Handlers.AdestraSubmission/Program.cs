using Amazon.Lambda.SQSEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraSubmission
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ProcessLeadQueue-jf49qggUCG03");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMVY3HRUDX");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "Au3QWb3oWl19gNgoQ6BufuFMFsBRafzpkxXaOFBl");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEMH//////////wEaCXVzLWVhc3QtMiJGMEQCIHdc/j6hraJ1iDUKwNaDSFI/++yJmgEmsa8w17n4m6btAiBzS11qGlWLfNI1L59S7vWTs9Q9HXqtbYpm66msrRcN+iqZAwgqEAAaDDIwNDExODg1MDkwNSIMIbTZvuLVQvUoOx1vKvYCAzMbpLWUPpb4kt6qyjeaJMfizMJIQUtai7/rpd/rvnMYvEkTeZNvqXuwQQZLBMlfp6PZSCvnxBD834QcwVRG/kMUcdEHGp4gjfmni+UGDQSoGJ/f2c3X0Os9Cy1hso+Q/bAbXpLIwlFoBXoPb677kLrGGYR3cwdfP6CUXoHl6jkg63nVMPqenHfdbiu4MQLGCSKCus5V/U+XgiAk3F751WrDHKf+6itaYSxWCC0WO7cPdFbKNKaxl7rF005vcL2wMkMAsrfnRtDdEddEFR0biFjvJgU6Rp3OeS/v+ZJZ1rYFD7peDTzn/crr5kqL5Yyr4gR8mn4T0OTcKxVFnk5VlqvNVefXP2Rf/MyY/JM/okhwAxo5CnbX40Y7ptNXv4AVZnt94dzMCt1wEU4oqWZBCX2YlKLUdxUBCBxlcp7NxYTjkfBobqxafQez6zI7zbj845PNtC5B1mLxk81u8KhWW3UZeBxzTfu3BUBmETuSrsY4ToelAl4wg42PvwY6pwG0hm0VuCpWTIAvB2xXtzcfEaMWV03AGdxbm63tDaKaXf90wUgXixFz6ISua8c0UQYnZpMfabpsFYWTeDILY+G0ENCpA6SP3FSG8skTRB39lObYShn6pWYGbtGIV+wIung5AuaWLWnOGSbKuarr0g9116XOptew2W0upjm8p1plXgp1zUEMUyqSGYj9Vpx0PfKti85rm1f15rJble2zzdHllD11GlzINQ==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    Body = "{\"ContactId\":17870327,\"LaunchId\":28594,\"WorkspaceId\":26,\"LinkUrl\":\"https://sqa.theenterpriseguide.com/whitepaper/keeping-employee-records-everything-you-need-to-know-4/?ddg=70382dc9f27140beae2111c22619ab1d&frm=13832&utm_source=adestra&utm_medium=email&utm_id=71551&em=$AMF_FIELD_email$&cq1=Time_consuming_manual_processes\", \"WordpressEndpoint\":\"https://sqa.theenterpriseguide.com/wp-json/\"}"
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
