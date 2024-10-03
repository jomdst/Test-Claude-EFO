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

            Environment.SetEnvironmentVariable("ContentHubSettings__AccessKey", "ASIAS7BTOPVM7I7EVG5N");
            Environment.SetEnvironmentVariable("ContentHubSettings__SecretKey", "yuGeW5szWXassgFBSuIcFSelUXahDpASyORD56YJ");
            Environment.SetEnvironmentVariable("ContentHubSettings__SessionToken", "IQoJb3JpZ2luX2VjEG4aCXVzLWVhc3QtMiJHMEUCIQDyovB7+ij4mLGzLSKem6wGfXQfyhMMT6YqnVYqlwhp8wIgG72FalnpM3nradYdxmsMfYptGo+32DdRgaX0xI1zK1UqogMIt///////////ARAAGgwyMDQxMTg4NTA5MDUiDAoxwldVedwjk5GLECr2Aixm9Lmq0FXIX4Iei2GE27hHGB8mFXDw/s9zJb+2W7oXcZc4AWRetSYIfqNOB7zIjwZSn7LF0J4l2xHqReSixJen4qq1RzdWIElOLWTB6BWeB8lmKS5P+nMCTeUDh5PWv9fW9j67X7wnqBEm1DB4k3RSqyvanOLHVfydxr3Yhwmw972vT7cB8+65lZNHDLSuuoygleLCOQwCXv2seRcZurPlKRDtWd4omFUGTDlmBP56C6FxBUWa/CcM0hmTIsuIntTlt31vx4hJgN/1hud6bA3GZlGuuCnd6pFA4ZwN7+UsGB7Beod5bIScJxs+/b1Iy4gJGQcvtZopo+L/hW2/QxAVnj/T2wAtzh0ztNbIlVjlZ1t7C4fNjRiH8Ggl2Ud6wV5wp6521qFP7YW7AGXZ2OZXTBc80NIdUDF9j6vPkjsi5yurGHzw6QBihmbu3dqsZld4NO1FywTtj3EWVY+Gr2zXYDpxo3nfXEryjTQT/5D1hixnti+4MKvs+LcGOqYBbV/3cDH/7BDDNT3OhQwgBACaTmjuVHpgd1XyRRLhgWCx+uwghjvvCDupgi56opkqYZS/iX7x9IXGRg86f7sIqB4yw5jkVGpQe0PeTHBV3s2LZnSXwDygcaR7a8o7rgcYFxEXiHDxrezKPkVUWRi0/LXTEzsZBa0Cm08k0ONBqadXfyQTvAGni/+46DDg/aW3b1AV9/mhkDBaCvVHB1zHqcg9V2VVPQ==");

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
