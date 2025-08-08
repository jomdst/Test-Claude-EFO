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
                string accessKey = "ASIAS7BTOPVMR4QEEFFR";
                string secretKey = "PmeLebU9OYxOIb1pkLKmi1/ULFZbhwLjYqrwU7yg";
                string sessionKey = "IQoJb3JpZ2luX2VjEBcaCXVzLWVhc3QtMiJHMEUCIQDLx6htakq0p8VjdCUAi3cjauW4udJDRvPeRtxqU3TbfwIgSYmKS0MiYQgJ/tHUqzpdSpiv3dB4Cu2B3uiT1kGgQTgqmQMIEBAAGgwyMDQxMTg4NTA5MDUiDJMzQedpI01j2JaQRir2AhdDGVOC7wSoQENyUaivnhuf9LJb2+YFkeuKIqN3LMeCDIGWmPQiAPVg4oE+SONhX7UB/zCUJLuouzaCzQ+hSWvJM5JEIcBYcbyJ3MKe1iHeypSDZySOxSbPlRMyEN7ZhqhnG/E/ZVFn0SEpyPtB7Hru/D01jR+BLTdHbnJ6DZhUDG7aod18oUv+rOYtYHHdfWm2s8yqL8uT2slEg1uIecRabTVB2k+0O8T44nuPupii+8W1sx11nYqbELTiZAqHCNxHw3dxJ2NChZaW1o2BtLTC3WraYrjPfxmNEr2jrYEGj7hjwkGIrkJ6pTNYAVIxb9FNjBGLbq4+ZkfPtTzZLAR6HZvCLBGiMMHvAkn4nAznqjh37NCJo/M5RvRpvjAAs7pG9tW+xdJga3r6hSfE9avEcBOoogvy5Sxkxp1xvVpxSv99eySRCKUyvivmqz8337wISzuclikJVxxkx3YQfWdF4hHyu1BiQSJePlwedLVroY9VlqfwMMH348IGOqYB3fFlBog+VPxYNYkJtQVdkKwFMgLwClVgIfAeo0Wl/nYMXNucWQl2peQySVWzI/CiGHQkdzbk+nyx5om8UKZKU/Eq/kng6cQfxZr0piglR31qTKRlpsZVNxUwPtVfTheB6ehN0nyi1NsROuf1qWnh0SJeYRatdH+tpHdU2oLFY/nJoYcrkzUZ8cUaCxY6w1t3w0kRzFAldpwWNysjA623jlsobY2O7A==";


                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", accessKey);
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", secretKey);
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", sessionKey);

                Environment.SetEnvironmentVariable("LeadFileSettings__AccessKey", accessKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__SecretKey", secretKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__SessionToken", sessionKey);

                Environment.SetEnvironmentVariable("S3Settings__AWSAccessKey", accessKey);
                Environment.SetEnvironmentVariable("S3Settings__AWSSecretKey", secretKey);
                Environment.SetEnvironmentVariable("S3Settings__AWSSessionToken", sessionKey);
                var convertrSettings = new ConvertrSettings()
                { 
                    BaseApiUrl = "https://dev.cvtr.io",
                    Username = "develop-jerome.corpuz@demandscience.com",
                    Password = "Jac-84cvtr",
                    PublisherUsername = "publisher@demandscience.com",
                    PublisherPassword = "2#aiE8sA,)39Afs@",
                    PublisherId = 11074
                };

                var secret = JsonConvert.SerializeObject(convertrSettings);

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":71203,\"FormId\":14182,\"UploadedToConvertr\":\"false\",\"FileName\":\"Test.csv\",\"Tag\":1}"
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
