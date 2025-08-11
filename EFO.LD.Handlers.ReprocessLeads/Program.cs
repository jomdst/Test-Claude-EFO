using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.ReprocessLeads;
using EFO.LD.Repositories.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ReprocessLeads
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMWF6ZUV5R");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "gB9ACM498A2iieG/nZeFRXOEjLafrJbkPW6emOv0");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjELP//////////wEaCXVzLWVhc3QtMiJIMEYCIQDyWZ0FgQ4vdy0inH1u+whD04J1V5OapxSyxI6unR6JvgIhAPV7fdU4wZGFizvXZPjVuaXPtOA7vyKWgr0oFvG3UXgUKqIDCOz//////////wEQABoMMjA0MTE4ODUwOTA1Igy0BXIcpsVrEDBWviUq9gK0ZGrv9sfLF7XzSYZvyVO62/xuMUdYVnKVHAJl0bYiqgtc+k3S3Zn6/g1JnpUtAFQ764N+YUWGnNO7tv3VBS8P2aKMzmeLt5EHo9/3dt7Bxbif27aDieg8z3eHPyMm6jUsR0OjmsZ2fnm6TIxZilE5doUUDNMSgrYJOOL0qMXfwsaVKhExMz1OmOS9+vvMcJBetE/pDD3kvklGmhY8PaH5EwKFpGiY5+TZ51tLDIMp3jE+mSFWYSXpG7pTDtjHSqyxlpsp0+KGWNexs4t7US9juVSrb5DZ7mC5TL12u/7BI12qPgrKc5xkxTVEa3i8hFgE9XLLdEkra4HzYeG8mQ6zNpcMC36Iglcbh7xpJek2JWmTt+FEh2Dqr+AbpzSmyh8xWkY2orvIRx3rGT9caWsNuo441H92ZgH/wHK1D3ugP/zthJstyCe2nw4XFCzTDgZryKVL5aUSjCeTHVH+A3gwabzNOV+yHWsfiOuWvNH+y/iEQW4Y8zDujefEBjqlAf0lnPv60Jfn/mgt3neh77kv8tgnFjjuo7X3091OfhVw/c33hciL7hT+HYW0VRQ1LukgHgmD1skjOk86BdtTeJ7N6MBuRrXxj5jRKqUdLSaPv4l/abNOAFjEZX33GZ4/zE5T0ph564JGbxJzLzb7AjTkXV4XGEN7ltyL/51Wj4s3cDm1njOx7VWEO5iyadJwpfU4OiNUEIBC++5B1bZjzdyjMR4oqw==");

                var func = new Function();
                var req = new APIGatewayProxyRequest();

                var payload = new ReprocessLeadsRequestModel
                {
                    ListId = 54303,
                    WorkspaceId = 25,
                    CampaignId = 72804,
                    ListName = "72804 Leads List NP"

                };

                req.RequestContext = new APIGatewayProxyRequest.ProxyRequestContext()
                {
                    RouteKey = "POST/api/reprocessLeads",
                    Identity = new APIGatewayProxyRequest.RequestIdentity()
                    {
                        SourceIp = "18.188.8.123"
                    }
                };

                req.IsBase64Encoded = false;

                var headers = new Dictionary<string, string>();

                headers.Add("user-agent", "RestSharp/106.11.4.0");
                headers.Add("x-forwarded-for", "18.188.8.148");
                
                req.Headers = headers;

                req.Body = JsonConvert.SerializeObject(payload);

                func.FunctionHandler(req, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
