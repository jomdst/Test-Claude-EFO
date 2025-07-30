using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.ConvertrLeadUpload;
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

namespace EFO.LD.Handlers.ConvertrLeadUpload
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string accessKey = "ASIAS7BTOPVMVHJCMU3L";
                string secretKey = "TMU7FPEkCpG54ej5qiRPO1nwH/+sCTq1T/V+5RVH";
                string sessionKey = "IQoJb3JpZ2luX2VjEJD//////////wEaCXVzLWVhc3QtMiJHMEUCIQDXuK+cS7VPq8BSKXTxK97/5nCe3iVZ8804Q+m54jMPTwIgXY+RCCaB4rEKrDqQZSxk5oHKhF5s9rw/3RR56T2b+zQqogMIuf//////////ARAAGgwyMDQxMTg4NTA5MDUiDE2mRd3R5+u1vO3TvCr2AkduerbyaRYZ5zZPnsnKWKeWWKsc78uUGOEKg1HFcgam6RSghU1iOBPKmutOxHdWc9yj7ZbY74j1ehbjOMJp5RqaLQ7V7kvemTK8NnFhx2ECLnDn0Q5EK1FnwK8/G/FqRDqucdg2TNJEKtGtKCiJlE0MqK0jgn7bHXKnLbitlwuHqws1Qj0mDPzWrDZEBMBjROoVKknOus/hUtofcgRlSwFGM9rml209OoBhZ9+UlgkGWh0hhEUb0sfvQmPI1t1B6cNCbuo3//6UOVKmrjTKveRisC+33p9Za0IxYVhB8ZfQ+TTW+9slgAMDu/3c0aRnuGirG0LXy99eUmktNIAE/GUGmih+Uh6l9V4N3AYgSi0ZWYg7zcIwrYjcYfxypbSJTd8ranPIWO/twVDyMYMs6PSM50jF/HFIqLGjFFgg9E2Xk5FrrgoG490ORgqYgGIdRSu6DoP+hTJ1SDW8DFF3YidlpJqdgHTn1BfZHp0COstQt5riWZTBMLKqp8QGOqYB8UQdlJdllzb1sLJT/sUEKz6KLj0NXTpsdezXf/iW8EASkHHYtgelXQ5taiuckADwFtdbYaE9cRrljipFbW64ZEb7pYSwjNLtwN7yw9PqQBAqYrceQAcXARHZcHQS6EoLxKHA0Krm3YBD5sSKcDWZKXzWiRttVzt3eaEM8xL18Y4gX+5RZCJsquoY8vpONMfjLLc0BdG4bp3c+C65myZ4vkeMow5Y9g==";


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
                    PublisherPassword = "2#aiE8sA,)39Afs@"
                };

                var secret = JsonConvert.SerializeObject(convertrSettings);

                var payload = new ConvertrLeadUploadModel()
                {
                    Tag = 0,
                    CreatedByUserId = 80,
                    CampaignId = 71203,
                    FormId = 14182,
                    Email = "test@gmail.gov",
                    UploadedConvertrFileId = 14,
                    ExtractedLead = new EFOSubmissionModel()
                    {
                        CampaignId = 71203,
                        FormId = 14182,
                        Email = "test@gmail.gov",
                        MergedDetailsJson = "{\"email\":\"test@gmail.gov\",\"firstName\":\"Christina\",\"lastName\":\"Ingle\",\"address\":\"789 Orchard Ln\",\"city\":\"\",\"country\":\"US\",\"state\":\"OH\",\"province\":\"\",\"postcode\":\"44101\",\"telephone\":\"+13172723600\",\"companyname\":\"Beavercreek Police Dept\",\"companysize\":\"51-200\",\"companyrevenue\":\"50M\",\"industry\":\"Legal Solutions\",\"jobtitle\":\"Human Resources Director\",\"job_level__c\":\"Director Level\",\"asset_downloaded__c\":\"HRIS Buyer’s Guide\",\"publisher_created_date__c\":\"2025-05-12 08:40:31\",\"second_touch_asset__c\":null,\"second_touch_timestamp__c\":null,\"cq_response1__c\":\"Employee_engagement_and_retention\",\"cq_response2__c\":\"None\",\"cq_response3__c\":null,\"whitepaper\":\"test\",\"linkedinurl__c\":\"linkedin.com/in/christinaingle\",\"promotion_type__c\":\"\",\"title_validation__c\":\"HUMAN RESOURCES DIRECTOR\",\"job_function__c\":\"Human Resources\",\"gdpr1__c\":\"test\"}"
                    }

                };

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = JsonConvert.SerializeObject(payload)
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
