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

            Environment.SetEnvironmentVariable("ContentHubSettings__AccessKey", "ASIAS7BTOPVM2WAV2Q5H");
            Environment.SetEnvironmentVariable("ContentHubSettings__SecretKey", "1KqGqJP3ct41mMlGj7EeUiQidpacXyu8KRXmo/sQ");
            Environment.SetEnvironmentVariable("ContentHubSettings__SessionToken", "IQoJb3JpZ2luX2VjEEcaCXVzLWVhc3QtMiJHMEUCIQC014twgNW46pFSUGJjtf3jEuQvekEzUBAKekgCOQhyMQIgGUC+XuolUovfTEaRHbsMxkxVsswf9i14JeJVc4phCM8qogMIkP//////////ARAAGgwyMDQxMTg4NTA5MDUiDB+HTVnsPdLRC7G7Pyr2Aj9oTRdX/vUs4KZeg72JLYPm6be7X3ko1EDoXiDn+Lm1wkT7xvqTm3rpSinglFFWmzU6K37Af6J+B2HUOHARKHbiTn2rcSQ5xsP9aDJP1IrbO/r0c50oAhaMbQpWtKfb01K/qjNETa37H8jLhNoqAjmu4n/EI8mmdgvKp5Cmy1YEchC9C2l0VdxkX9t+DFFZCwBjtQYRlhb/K8RpIedOt7K2b9QZcYmYMzMncZv68EnaC+iSmji0CnrXk2M2OneJXYxXyBw0bWdE5emsliiJ+PRFZApY9vOg+/iBfYf5jlaN7mln10niLf9F3TGe8iXZ7R0w/kdYthwH9/lddQWE2D1A6VuXBvRJ5CCE3J1ojVXY4Ao4pFZm0KnwzA2kCANGLCMvEyu7TxGYMcKqWB5T2R5B22LmRdsctcLpn/tBl7qjLyrsvdqTA6RQlXarTD1EvnsKOiE/dxuBs7TSYJK7Y/axuwuh1Il45NRnnZE5jPNuREMMVVwpMMaY8LcGOqYBmdtwsgnYZHYMtLjRKyfiwv9l00ZVkhCI+tKxLbpGY1zrY80v74/fAADSNbx79YDBNZxQiKUGX9Vuizpl3mpNsjXxS6MPVzdBCf01dd6qRpOXKZwyN77EJNoagPgDvfBbPdWsc5kNFyW8uLYDis1fq3vilfK0wqj4d2nECsh5M5oAhaIoeYIJbeymtBaWZA+iyYkwTnMjIbK3RzapXE6h0CzsZNi+sA==");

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
