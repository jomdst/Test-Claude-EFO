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

namespace EFO.LD.Handlers.ConvertrPublisher
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("ContentHubSettings__AccessKey", "ASIAS7BTOPVMQVP7RNQK");
                Environment.SetEnvironmentVariable("ContentHubSettings__SecretKey", "AsGfpYBCw1Volyqtfmg0WE3K+IDR4amFixpZSMMb");
                Environment.SetEnvironmentVariable("ContentHubSettings__SessionToken", "IQoJb3JpZ2luX2VjEFkaCXVzLWVhc3QtMiJGMEQCIGgdx4KufxHSn7Q9t/RZL5GZNmxpaVeqTd9gVui7asbQAiAd29Kc7f8WTrxdmWQeZ0w3LT6Gb1aHlKGrBO2RFi4lZyqZAwgyEAAaDDIwNDExODg1MDkwNSIMUgr563gqurvgc5hvKvYCqbxH2/EMUiWTyt2fQmMnsRrvbvHAx7TexQ3Fmgj/GCPFeP/jKZnAGiRN6jTp+SSSwZwjqnzFfWBJeekseCpcHVm96axMEg/kKblCC9019PCmJXj+E775UwgAVKxARO2puGuZRJvf0B5FUQRJc+5Hp1YJNEer+oecW7hoeOuRX5/yHPMZ/DZhVJ2Q1ZeUgCAE7UiRkZ647tOOxTAW4mdrBipGM/cZy5+XXNiNfCQXxvlJErIpXIEfE64yJWw9g8Zk+ozn/p9AQgDvLwXeISbVMOqjVdEN2NplP7tq7TTzfnCvx6xAQl1JNc1F9BqesNklAniBkCF0JAphzLIvVyIRpys3XHY1rhHKFvuPY5fDMnMVjdxlC8umUnFQxzDom/XTaWT+uwxdqVqH5wp/3jcwPABiQZPufyIHutkGoUbMWEwdiZfgDQB/9w+JZUwX61sP+0laEd1ly9Jfds3GTKRGuj0zQpPkmnejhSZBc8C1rGBy/nwECzow2f2BwgY6pwF+nepTgz30etadwx8tyA+uDqyHzM53OBBOjh58UF9NNVfxxraaZ8vZ5otgy+GizFjSdMwdnUdao10UDH9MfhYkZufcgyPe5sXW8+X9vInsYyDcnN++8gkd/BNYpJp3LGRsz7uNq2gb0G2wl/HgyPRE7bw7vnU97ebWrPxQjGGTWCrjcgcMUJQs1/M3/PJ25YdWoQvkTTkCbq/k/EpIEhCse1PQpaofwQ==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":72024,\"WorkspaceId\":25,\"FormId\":14032,\"UploadedToConvertr\":\"false\", \"DateFrom\": \"\", \"DateTo\": \"\"}"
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
