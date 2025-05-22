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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMTGCETMK4");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "mO/joEGwHw634ld7ncoKV+Pynya0I8VroxJn6T+o");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEB8aCXVzLWVhc3QtMiJHMEUCIQCoobnA3zE4Xw7SbHkMYZENel66GTLxZtpCVZHysmO3rQIgN/xinmBpyDwETBUNOOaARhCEDU64XgBsDyTSyrmNEXAqogMI2P//////////ARAAGgwyMDQxMTg4NTA5MDUiDDLAGMyuUxK/STzUoir2AtXyx5A74zFrI5B7w8l2fbboBA9L6Vom0beKJ6aWRJrjuIYq5wiaXW1cyr3EsKbTzivUNwKtqNrl7WK6pdmZsu6MQ4FwcYBNG3h6SL2zTbyf8PgUN34pydKh+gGZDBwSPZsV0ncd2CCgSMcERtIPkcgIkgBGcMu1UolHyT8dwMvkQn0mnRqdAEVKdWv4kIo4OHmffzPpNK/9bLmYalEHJHGcM5Lb/CXEDgF3/UrJG6APJBbdDIWvhTS/AzBGQ8T3gAjPjNbEwkQMsFN/Ky9fc8amoOtdqumlcWMbahjXeIXb33BCaayIXmpiULcbnjA3NydnTw26znt2sf3d+dTFRxChdv47EJMghHUrPsdsiYJFzgZbNXGjJkGo5V6K2wS9OMCYGCXy5y4tv685BzrbYJHtLr0EtHtfsfjctL5OLUskV++kAakpItdeNwDz4LFSa2X9gVvNhtZ7jv88yMnp53MeO9zVdkXrPt2sZ/B+Ws2I/XPavLBuMNTvvMEGOqYBtIUKOUAfCX2OQB9ZrFSBf7CLGXyQLje3w99KvWqlJaDIj3dDOo6KS0n18YbEgjOo+9ASA+30OmuRFxZoLJZMuYpXUGQTFaEUBZeaIYKa3riebiR6y7E3KJ82yJO9MLc8epxQE/u1Pvdw0d9EAefnx7QFk3KX1cAnnFx5YI9M5LpLN2Iwh2udDe/6+AOmHd4DSsZbvrLYcuOCP6YDJOXFNf+dSGhZHw==");

                var func = new Function();
                var req = new APIGatewayProxyRequest();

                var payload = new ReprocessLeadsRequestModel
                {
                    WorkspaceId = 26,
                    CampaignId = 70491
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
