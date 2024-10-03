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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMWHXGZJJE");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "YdH7nKrr/2vIYV5yVs8sJ7xloQRY+97EUcOCe6oh");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEHYaCXVzLWVhc3QtMiJHMEUCIBVpvOAUzSdipCaT/HYusb2PP8LQufRyU++8CMWREVHlAiEAzJczxGJRhT7rlWrB1oNF5FtJ1N1RP2Cwf5MdwFIJTwcqogMIv///////////ARAAGgwyMDQxMTg4NTA5MDUiDPjfEVuXfL7yjJCSvCr2AiitOYodI8n/3DRdZaJ33ZCrJRaul0rxxokL2/vNTlB6WfiHeT9WF7D3cSEA+D2xaq2n4wyvPh7LqwHeSRTtM7tQfUcQxKq8grd/5lCbuFsXr+5t5ykirrTECE5Y0BYFBBNIRYmHrU60ADyBhtYlkKmdxp9/CmEHenkJjyQX6qMQ/tukeCv5QLQcUghhE2m6SSGbM8uFUIJK2Q3ARuL8uqDP52qE3H3DK9FLFxMcryFMaKCIl96fgYaD4tgPU10vLJJVfotqi9Rj2NJvHtmofv3254IxeT5e9CEj9FS3mLO0YBMchvtm8tcjaL4OkAeVYq7hxFAwNXERFu6+RVc1A4qxUZ0O8KMh/c4eWEJvoNZ2Wrt+6N8gBSyoMBLsOtz2Ctmh676D+ixO329t/lAXynseCpOqlVw6aJVoCucUXAuAg/OJa8ZSYDjQILxUkqlqjMZJ2MTz0a1v3ueQxotoLvSVfOZgRMGe5XfPPg/YQ5Fp8jV1rlBQMKa8+rcGOqYBk6Cmh5k97V4VRvTTfWF6NeR2vuxarAlDMUPV04bw4T8DGcEwDqOig7yB5TbCsqFhS3L3RDqOaZ/Ke1Z7kFCCVQ9NjFdP6vhKi3zFuOYiGyenDiWO7VRYnR9eHWJODNiIx5Ft7jnzXUQvBfgawAkCLNlO+ReGUcPi/8LxWpOil8XX9Q/3md/J8gby3hFV73y9TD8dwP8sf8A4FbjQOToR9+PSVepPqg==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "");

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
