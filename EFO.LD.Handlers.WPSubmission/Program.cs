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
                Environment.SetEnvironmentVariable("ContentHubSettings__AccessKey", "ASIAS7BTOPVMQ3NQYN34");
                Environment.SetEnvironmentVariable("ContentHubSettings__SecretKey", "tD/XkYjc8/ztQ2QbRTHzvbIMKVybuh2chQG+69Jf");
                Environment.SetEnvironmentVariable("ContentHubSettings__SessionToken", "IQoJb3JpZ2luX2VjEF4aCXVzLWVhc3QtMiJHMEUCIBBKOq5uJevcyHFbqrOvL60rNIaEB7JKd3l2WhddNbdwAiEAp2vJ4bINUo512L2uhvSrmi4R7SioQk7QzC+WfEWdFMsqogMIp///////////ARAAGgwyMDQxMTg4NTA5MDUiDKOcHP8by+9j8I/zdyr2ApspzgDvfdSCts8HQPj6Pz4Jo83LmwtUMCC7yhGwbqt5ll4x0IFiUDd3SXQSlkS2+jjkVk2Goiq9kB0ZmMNO3PFOg0c5LFFs8cjpOU4M2zJ5/mQF7YG7b1VF/5gYT8mU1djs8Aw8cl0SldjCETWR9FdQ6r7tTnhiPcXxnjY6nN/QGP9ev0mukdOVo+ssOOoxAq7h5LbrSQdxvT+7Q/Bno11gK9PmeiEUOrA/qAceCiW89I0pFMwb0323vuAm7AhFUghsCEhjBtQUz7RP0TzBf4T8Lt9IvycDfwVYYsu5KTVHz7NcILmQN2HR+re9A9+Sj8oe18FjnwkxRqxiEs0KAdq6L2Ei15RYECV+Caf1ry5BBekfdMr77aGBAJjJbOiOTKVJwHpRxzhgC7mJQER6q8xJUbcN5ofQxdlwbopHd11+7iJVem7MCIUvce07FdqoaAkmoJt/vxJ26UHBq6YxCsMCxOZsWwLvatByDsHAJ/GKrwwEUcvNMJCs9bcGOqYBhI7SZADaTihN2mr7GYCQ7GLdC6+u4oAhs+nk24k8dsqrc/xKTSzXtkKN96c+j+1vsyDzbi3jvtHpXe4FvQsU26xfnTKTBDP5wIxLvz82UwaX69P7iBMqG18tvVwlsFBePmhKWvr45bpMayQ7VvPd4P3L5OX6dRaWfCAv7hn+ZfcmEJRUW0pIE1bsCMQoih+YgsaefVzWTfWx9bF2xHAANnkf464lLw==");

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
