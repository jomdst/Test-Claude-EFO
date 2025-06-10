using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.ReprocessLeads;
using EFO.LD.Core.Settings;
using EFO.LD.Repositories.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ConvertrPublisher
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM7VJY2NBC");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "LmZoyz5t2cEpT01Chy2Moz1dMS4gNGS6ublL3bDm");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEOj//////////wEaCXVzLWVhc3QtMiJIMEYCIQCtKxUKyt8Xzm25pqpDAO7P10OmJ3a429pF0CkI3bub1gIhAIiJeyrwdqXgRRKpPUl/zZ0xejQLTZrwH/A7bSRNLEPFKqIDCMH//////////wEQABoMMjA0MTE4ODUwOTA1Igy4u/dkkQ+zjh1yPOAq9gKV0FOQfKuhf+CXmRjxZ3R2DQBfRWNWlZGo3qK3a+C0/0tuH7csmXlWD1Sy8Sta31L9Z4t054iQfsHS2nJM4Wyia7wXoxfAEEkvxe/wiXpd4BewcpGvTooVtwLfwVNYPBd4rKMA/RRDrj18rRZ0QX6CMcqG5AvwjZ+77APVvddzR3bBPext8QKdfT78pS4opNhd7AQbmRasqy4/GuWc2GUXqu5FCRQOsrrfQBjZvVb/yCrwY5nvpaGw6To6om8TQtvlrmOdsCjkklyVKxoGmGplLBx7K1zr4GAXF1Y6QZOPbCB2yaUYSnVx7CpoEPFk0lplNxM1MvOp16WQdQSEpcBEf3KV3aDpjUVqqT8TQyX7UC7e2Sz58aPye6WkMDw5gZOrEnJjt8Jq0QGqyyYFCK2Rg+NeaQssHDCketflV1SaB4TpVHVJh1sWr7/+SaugZ8d33iPB+mpEI6SZT+tQx7GW5dyyIoYVm6TurYViYdbh1jL82Sn36DD7oqHCBjqlAVVZPk2M8JNW/vYUl6wLK6SsxppFxy9q7wB8UIHsZuDcmaI/pX7EPVxKHgBsb8xlWbBF65CV8953D6f2kKUOmD265yHSvC6XLt5SwOq4xL2zXvw1Qrm5oovjafQhrfoNcIYbN+UQpUIat1vhJ3a8O/t1WvzGBkQB+sZkKkZzb0x30Z1IFPIu0pqU7QbTK6JzwguGskzWrB+MU4NnqLFeg2Aidz76CQ==");

                var convertrSettings = new ConvertrSettings()
                { 
                    BaseApiUrl = "https://dev.cvtr.io",
                    Username = "develop-jerome.corpuz@demandscience.com",
                    Password = "Jac-84cvtr",
                    PublisherUsername = "publisher@demandscience.com",
                    PublisherPassword = "2#aiE8sA,)39Afs@"
                };

                var secret = JsonConvert.SerializeObject(convertrSettings);

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":71203,\"FormId\":14182,\"UploadedToConvertr\":\"false\",\"FileName\":\"71203_14182_20250101-20250605_06042025_3.csv\",\"DateFrom\":null,\"DateTo\":null}"
                });

                func.FunctionHandler(evnt, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
