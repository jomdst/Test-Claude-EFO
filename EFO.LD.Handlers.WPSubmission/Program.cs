using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.WPSubmission
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ProcessLeadQueue-jf49qggUCG03");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMUUMXXXDH");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "c4H2DVLnyvyugmFxg0dRWSwwXhP0Hclq1bEKJ72b");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEHoaCXVzLWVhc3QtMiJHMEUCIQDFTsuXPxaeWCUidlKdQsJOrIn/7DQZONGFTQbUWpMTiAIgfh4OI9lkaHWT/swQvSQJlgJ66uN96G0cEr0jAL5ZWpEqogMI4///////////ARAAGgwyMDQxMTg4NTA5MDUiDLgrV3MzKe47koEZryr2AlWvxNnd2tahMZXPKGUKMR4s8Uzx3z6yY4ANnUvTRFXheNCpwxzf/wrDgNqFHtSJPzVNurPY3aCMqeqi5EfLoLAGC2byDMMipeP2vwrK0rTcQx7RJCKkgBZyLeeuUxbluUSPle60S5gcMBZvQu5vJSGLiIAXTt0my8cy8Go+a+XHhtLNU2vM+Yv3ibrbWf++4wP2Ltv3Bybrk5cmEXgefcPu8L9oc+0/zwzS9PipXTMDedRsFS01ghoYNDrLHY9eloK2VmUp3rIdv5kiLJDVyWa0FZrkx40LNrqEb/peAkwXfxEM5+nZA2qqdtOt8BPnzu20cw1doWe9D3r0jrDKvRdSWohNip1/EsX4/m8pE59Ngnni6esURr2Mx9sCdPPLim91yA/RBdgU+JHhoX6G/n13Hl8sUtXP9Qxe39vRu/0MINeHSz/XWz35RWvTtL+KbM3jqV3s4v9Sa28cw82HjIC3RWGgbwH1948HUFnet32lNRo03NA+MKLq67gGOqYB07cTke+/wu6WX7QXojb7hyH43gBZcBbVPbXb2XWjKndsooESSfGHzV4hMAaBIEUXozuDMfHDtSY9GdG8eISHT0q70XFteMoiyD34fkX6/qQXm1qktnlEl2XRIC+3NwICBWjJLG+BmhBMhpCkr7o16+4GE0aSdWBIP4ysisNVBnKNuw6GOnCQwkx+0M555sFGOQsX0tX7AVQMVJzvSUbay1BfANJ9WQ==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "86400");

                var func = new Function();
                func.FunctionHandler(null, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
