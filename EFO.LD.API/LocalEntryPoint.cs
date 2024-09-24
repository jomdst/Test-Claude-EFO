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
            Environment.SetEnvironmentVariable("AuthServiceSettings__AWSAccessKey", "ASIAS7BTOPVMQSICNBWV");
            Environment.SetEnvironmentVariable("AuthServiceSettings__AWSSecretKey", "6OVXy6Cc78XdQzprG+7c6YLkeG5HKRqAo9P1k668");
            Environment.SetEnvironmentVariable("AuthServiceSettings__AWSSessionToken", "IQoJb3JpZ2luX2VjEJL//////////wEaCXVzLWVhc3QtMiJHMEUCIQCrV0i23gsfVEnH7+bb//QGv0UicXHjpDYbmzcbhY4sJAIgPoWRmOef0K6u70O9w4kwfJoA5lYRB2V7aaUCIZomXGEqmQMIWxAAGgwyMDQxMTg4NTA5MDUiDAMcKapyp5EFmw4bECr2AiXLNo2KacC/RY7CsrM4w8xr0PBU4+z9YjJpbQxyGHbKAIQKYiM0XnTi3woM4R2UbxTnhfpKUuVmZvRVHEjNmCSAAwP3J9MQAlJ7kduXcOT+YitHMC+TdDeNT/1Z2X1dQ6kzHrmx03dCgUh2hzUINH9hAtambnZ+yKGCnlArhrL2aV9N6OeTJNVl/XxWkaNp6TtQdqJzIE6xvMB29jx+HcLwZFPNyB3mQAsobVEkf/s1sc3ZqQ+noKmW7FeWaf7PBXJWntrlY7gjyJ7SEoSxhkZfxoTslQ2WlQFVi1EONuxfojxvUz03VUXt4DkhB1f87YfmtxIuTunY7pEqop7ltdNCbhkfDgxJOaI6Ak2weBCtKt6ngP2CnkUn2dhzNoc4l5I9iZFjZD6r86cJzgBlWHMpwsDNTBM98NRwQ2Ck8v/UmsZ2jRI0rf5R3qS6H5dYGizhXiyI1X0/RyEu1YHW+xyFFB8BY86ssDz1daN0AXhvSAYxyd7DMIXhvrQGOqYBppKtJdP0laWvHl0DgsMcosR311jrBna1S6fBRpFVxU7A8VJR8ml4k9Cg/DPt2QUR9et+uWLtAP1br+fo32dYYp1uL+AwpJ7RQRrI4OPHqkk60BJr8P9wkDAFSFCCE1sAdo98WrVkAC4K2aZ8UZRA55V9VnLfWhEyRN4Sj7a4UH8AoboOq7PuTHpfdzTehX/gxumZlo+ZZAdI4SdAHyRMrtbEi0p2Cg==");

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
