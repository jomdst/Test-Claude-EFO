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
            Environment.SetEnvironmentVariable("AWS_DEFAULT_REGION", "us-east-2");
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
            //Environment.SetEnvironmentVariable("AuthServiceSettings__AWSRegion", "us-east-2");
            //Environment.SetEnvironmentVariable("AuthServiceSettings__UserPoolId", "us-east-2_N62Uhtu3Z");
            //Environment.SetEnvironmentVariable("AuthServiceSettings__UserPoolClientId", "4cjhtd8ro1qt6n681sp97sdaja");
            //Environment.SetEnvironmentVariable("AuthServiceSettings__UserPoolClientSecret", "12oes7s4spd6camirfnub80km3sedlsftqn8tsvuq90fn3u22b7d");
            Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");

            Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMWHXGZJJE");
            Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "YdH7nKrr/2vIYV5yVs8sJ7xloQRY+97EUcOCe6oh");
            Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEHYaCXVzLWVhc3QtMiJHMEUCIBVpvOAUzSdipCaT/HYusb2PP8LQufRyU++8CMWREVHlAiEAzJczxGJRhT7rlWrB1oNF5FtJ1N1RP2Cwf5MdwFIJTwcqogMIv///////////ARAAGgwyMDQxMTg4NTA5MDUiDPjfEVuXfL7yjJCSvCr2AiitOYodI8n/3DRdZaJ33ZCrJRaul0rxxokL2/vNTlB6WfiHeT9WF7D3cSEA+D2xaq2n4wyvPh7LqwHeSRTtM7tQfUcQxKq8grd/5lCbuFsXr+5t5ykirrTECE5Y0BYFBBNIRYmHrU60ADyBhtYlkKmdxp9/CmEHenkJjyQX6qMQ/tukeCv5QLQcUghhE2m6SSGbM8uFUIJK2Q3ARuL8uqDP52qE3H3DK9FLFxMcryFMaKCIl96fgYaD4tgPU10vLJJVfotqi9Rj2NJvHtmofv3254IxeT5e9CEj9FS3mLO0YBMchvtm8tcjaL4OkAeVYq7hxFAwNXERFu6+RVc1A4qxUZ0O8KMh/c4eWEJvoNZ2Wrt+6N8gBSyoMBLsOtz2Ctmh676D+ixO329t/lAXynseCpOqlVw6aJVoCucUXAuAg/OJa8ZSYDjQILxUkqlqjMZJ2MTz0a1v3ueQxotoLvSVfOZgRMGe5XfPPg/YQ5Fp8jV1rlBQMKa8+rcGOqYBk6Cmh5k97V4VRvTTfWF6NeR2vuxarAlDMUPV04bw4T8DGcEwDqOig7yB5TbCsqFhS3L3RDqOaZ/Ke1Z7kFCCVQ9NjFdP6vhKi3zFuOYiGyenDiWO7VRYnR9eHWJODNiIx5Ft7jnzXUQvBfgawAkCLNlO+ReGUcPi/8LxWpOil8XX9Q/3md/J8gby3hFV73y9TD8dwP8sf8A4FbjQOToR9+PSVepPqg==");

            //Environment.SetEnvironmentVariable("DXSettings__ConnectionString", "digUUtPciPKmeWTvce1zJs0ZbcbLT87z29lph/Q6GaMp8fEMZJEdQgZOJUBIDLNRjFisPfpvtQ472Mku1XgrmjhK8hXkfcjIlQPKH1JqluD1ysiEuYNYc2/i0p4jKhrruQ9vCoc0ErhIaL94hhQksUsq8dakOH7FxX3WwYxq+frNtjTvFsAu+xDE7DGSLx5xAzBo5F9Zq+6SsXAHjRiJdll2bKkqMzAvVi7fbrGQxS7ejSFr47Lk46Y2cYexYb0Nsl9RxyK4WI2ftwdgCyYBz4ujbu+RzIedifeZyy1QL91lqBCYcq4Ds6QfxPdg9RqFPLtQlsHkvclXjzkzPCIyVw==");
            //Environment.SetEnvironmentVariable("DXSettings__DatabaseMajorVersion", "5");
            //Environment.SetEnvironmentVariable("DXSettings__DatabaseMinorVersion", "6");
            //Environment.SetEnvironmentVariable("DXSettings__DatabaseBuild", "37");
            //Environment.SetEnvironmentVariable("DXSettings__DatabaseMaxRetryCount", "10");
            //Environment.SetEnvironmentVariable("DXSettings__DatabaseMaxRetryDelayInSeconds", "30");
            //Environment.SetEnvironmentVariable("DXSettings__WriteThresholdInSeconds", "3");
            //Environment.SetEnvironmentVariable("DXSettings__ReadThresholdInSeconds", "3");

            //Environment.SetEnvironmentVariable("EventBridgeSettings__AccessKeyID", "ASIAS7BTOPVMRBVGEDEO");
            //Environment.SetEnvironmentVariable("EventBridgeSettings__SecretAccessKey", "FhojzksoGV4x63KA0LYByjhDdb0cY5bXgnCKZ3HN");
            //Environment.SetEnvironmentVariable("EventBridgeSettings__SessionToken", "IQoJb3JpZ2luX2VjENf//////////wEaCXVzLWVhc3QtMiJIMEYCIQCtfHQSn+60o5QePBMid+AYfcT0vnKKXojQtkI4Gk04vQIhAMeDhmytqghA1sPDRddTAK4gF3JhUdwosm8nC7IKoOFYKqIDCJD//////////wEQABoMMjA0MTE4ODUwOTA1IgyXjrSJLkRRZsSg9Swq9gIRb1iAVO+sWs58QDy/EjQAdKuuDQ/dAaFtVf2HcQIBXPRKNvKmom15z3aEyAAk9yE8B+K4HcFjaaU0/dxaQuT971OF/ZdrwKgMcDC6/0dEgOrUOEFrV0yYOp6PMLlnDvBeZ6HYltexs5h5NCrq8xlqQDuK7uI/s2LR4ciz7dcVhZECtsbNRN6HN8V43neApaJCuRQBFByUrRoxtjMgmOhl5lT8XlLtIXoJmognIUqRSCEZBtpyUvxzkCKE3eEiAnVIAYZz8pm8rKvR2wOEPGNycEnbrtoIJuYtmCtw4QLaDNK2ad1EadeOTnCUQAX4YzOBbLRqj8kRNlhjrefdFELrEYuF6s1wRiFq6JrI9e7cTeu2fnEO3KoyYHPN3uiUcjNkFV6EvAvyJLWMvKkzfQkkPgdJyEhffhhnHACNZsIVCVR1cUT6zVWiIJcpewU59Zm2cxIgJ0UuFQ9y2BtkOlorLnabeGE1MkISLIMyp4yqrto07mY59jCI05W0BjqlAcnBosOWrUH/WN/yLPK21J1bvnRC/wfzlo2vwgweJVSmcqb6ajpFKwWBRSCZ7WIzdG9paCu5xMcasFvguN78IQvTlPm+yeqMrl9IWnQITH5P8jDWgGerKFtZcJdgBCpjpPoL+hUIBAuYlMoK1N/VaZJF0PRFL7ZGibdUGBoFZ5k8qPY1axbZKN/HDvVF0Mhtht5AO8Cu6L4KBMnQsfaodXSEiByY9w==");
            //Environment.SetEnvironmentVariable("EventBridgeSettings__Region", "us-east-2");
            //Environment.SetEnvironmentVariable("EventBridgeSettings__EventBusName", "EmailEventBus-PROD");
            //Environment.SetEnvironmentVariable("EventBridgeSettings__DetailType", "email-published");
            //Environment.SetEnvironmentVariable("EventBridgeSettings__Source", "content-hub");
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
