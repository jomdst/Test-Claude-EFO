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

            Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMZEFVGW3S");
            Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "jGSdPKQHDMAbwtTS79Ku9OHDcL30Y+2zM+m+NNLU");
            Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEI7//////////wEaCXVzLWVhc3QtMiJHMEUCIEc7Vm+Y7SSE0CJG1QCSDjqFUKJd9HCsk2NcVUE7+z6OAiEAvG1u0pWW6D5bmS9x2Z55aCTHA/DCDW3Yb7q/lyS+TYMqogMI2P//////////ARAAGgwyMDQxMTg4NTA5MDUiDE28qFtGv8nZzDUDUir2Am7c99kcyoYccx/X+Dru8gGchUbb8a6Kz6KJJmNMz7VYGP5p8GcbYoKyJbwgkmWURxXfj1cqCNTd4XC5FubP143t33OlK+1eoiZtxS9Yp27PWGbqzdeBFgwUx5kE05gyFMLG93FM8aU/9QoXfpQ3aWwzeS2XuwGnGA1FMdn6Kbw5uqLe1E0yBs5HUHRRmGnZdhMJFzGKUeMF8FE0MHI38NsOeiEaOaJqJgV8lHPXjHqZ8H3eC5xBGThhViQ0CLCiv6pNPfvuSxarEsS/ZMLFindZPcTeL6QV/TFKiC0virHUn5cn/GRFaKjeR9WKq2hiDkwl13mru7xzMxdBq+XLpxU7X17wG1JkzSaOj0mzPLanCPicsfgKHiVBrKIbngPIf6J8Xh2J4xC/Y0CPUWd05rrTh0nq9xuopcE2AKyXnJskuJC25Zs/lLOyp4/oYwOIqbuuhUljYngYsMYoxPts5+uk4U0hQc0cebLzfkhmBiFhezbz8KZ2MMz1/7cGOqYBWfOsWef/YVqbka6xLueo0WyC7IpMfVi2ZSQMJ3OLu97VuhwBAwkciB6d41mPza1rQ0WS2nDW/nUttdexWtPdJBeOntcXbvN1lrwyiIyc85ezDE5Lq8XzK0GVFPQiupeZWrAZhlRnq6p6QW+KlVrmbIGWqoL81aj+Zuexm/m106UcsRFtzXCgKfTbryTv9+n2JHgABvWBi6lgynyKw6L6012IQqnlcg==");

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
