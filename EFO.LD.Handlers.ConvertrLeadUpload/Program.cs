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
                string accessKey = "ASIAS7BTOPVMYKRB7MKF";
                string secretKey = "zYvtN4N5FqqZ6MwPawF0NKeX6V1uBWJ+844A2TIl";
                string sessionKey = "IQoJb3JpZ2luX2VjEOz//////////wEaCXVzLWVhc3QtMiJIMEYCIQD1PKkgCgE1lJllOTONu+CetWhxRYAl9+PArJjxmR1TrAIhAM0cNRue7683PRaPe1tPunbazsfmlF73DQ9Ce92dv+bRKpkDCDUQABoMMjA0MTE4ODUwOTA1IgyOF3SfFBCicbIF34oq9gJxH2YWxsqHty9eoj0hxkzkjgt5cmCHt/5Xj09HrGb8ptT/wAWHuIDA6rOE838uMMDrzHHKwHS9G2sX4s9oKKDTJ6+xzvHdP6Vb1432Ghu+szhDvAxeP612ULAJJw99z1tCfltr3SFlzKxS9EkScswkVnBkphbGIyL5DMHE01f7y1Y7dvQlqlNoFhYxMnhajNMDcqU3d7J02kVz1MgbUNm7OBj0yKR8FdHPrXLLpUw44o6WpmufladUGdsRi7ck3z4qCn9WqMHH3PyMMaDol4KytPkSv4vMTxTasPTzIgYye9egPoMEvUfstPojZK5lTF8vFDJPxEdGTRfAWNCicnAB6pd/r2w/qBzZ182oFIW1LH2DKh7Up4+VzowkimqkB0V/TNSkztLrVQTkRMpNEYzbebUARlh3W41zNB0TG89NRt2ntQzh7HGPiSPeYQJwfApdJjpWDN0c+z55rkwgm/hLIHM8hIQHUfd1lD9GvAfCMop8xKxlwTCZ2vPEBjqlAXvh1nyhN1yZRiFwWi/YvRbVD9ikuf8JIMuyo+z+22q2HrMCUI+YOgBzvJmv3InDmvM1yO1LnbWGDlKjwzl7NQWEqMAgxf7ASOK6e2J2CLn6/Fp8NqRuY8dL8UauosSi2L87lsJW1JUseCblQ9IDNE92kk0VuK/HYAGfbBRnMSgXcOCJxgeuElwkYNWLfCKphUe9dvgl6LITQYUaQogSEpHedSexIA==";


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
                    Username = "jerome.corpuz@demandscience.com",
                    Password = "Jac-84cvtr",
                    PublisherUsername = "publisher@demandscience.com",
                    PublisherPassword = "2#aiE8sA,)39Afs@",
                    PublisherId = 11074
                };

                var secret = JsonConvert.SerializeObject(convertrSettings);

                var payload = new ConvertrLeadUploadModel()
                {
                    Tag = 1,
                    CreatedByUserId = 87,
                    CampaignId = 71203,
                    FormId = 14182,
                    Email = "test@gmail.gov",
                    UploadedConvertrFileId = 3,
                    UploadedByEmail = "ryan.juanir@demandscience.com",
                    //ExtractedLead = new EFOSubmissionModel()
                    //{
                    //    CampaignId = 71203,
                    //    FormId = 14182,
                    //    Email = "test@gmail.gov",
                    //    MergedDetailsJson = "{\"email\":\"test@gmail.gov\",\"firstName\":\"Christina\",\"lastName\":\"Ingle\",\"address\":\"789 Orchard Ln\",\"city\":\"\",\"country\":\"US\",\"state\":\"OH\",\"province\":\"\",\"postcode\":\"44101\",\"telephone\":\"+13172723600\",\"companyname\":\"Beavercreek Police Dept\",\"companysize\":\"51-200\",\"companyrevenue\":\"50M\",\"industry\":\"Legal Solutions\",\"jobtitle\":\"Human Resources Director\",\"job_level__c\":\"Director Level\",\"asset_downloaded__c\":\"HRIS Buyer’s Guide\",\"publisher_created_date__c\":\"2025-05-12 08:40:31\",\"second_touch_asset__c\":null,\"second_touch_timestamp__c\":null,\"cq_response1__c\":\"Employee_engagement_and_retention\",\"cq_response2__c\":\"None\",\"cq_response3__c\":null,\"whitepaper\":\"test\",\"linkedinurl__c\":\"linkedin.com/in/christinaingle\",\"promotion_type__c\":\"\",\"title_validation__c\":\"HUMAN RESOURCES DIRECTOR\",\"job_function__c\":\"Human Resources\",\"gdpr1__c\":\"test\"}"
                    //}
                    CustomLead = "{\"email\":\"gsery@werner.com\",\"firstName\":\"Georges\",\"lastName\":\"Sery\",\"address\":\"14507 Frontier Rd\",\"city\":\"Omaha\",\"country\":\"US\",\"state\":\"NE\",\"province\":\"\",\"postcode\":\"68138\",\"telephone\":\"14028956640\",\"companyname\":\"Werner Enterprises\",\"companysize\":\"10,001+\",\"companyrevenue\":\">1B\",\"industry\":\"Transport, Logistics & Warehousing\",\"jobtitle\":\"Developer Ii\",\"job_level__c\":\"Individual Contributor\",\"asset_downloaded__c\":\"Advance your business with AI/ML\",\"publisher_created_date__c\":\"2025-08-12 10:12\",\"cq_response1__c\":\"IT - Applications / Development\",\"cq_response2__c\":\"Developer\",\"cq_response3__c\":\"TRUE\",\"whitepaper\":\"\",\"linkedinurl__c\":\"https://www.linkedin.com/in/georges-sery-459888121\",\"promotion_type__c\":\"email\",\"title_validation__c\":\"Developer\",\"installed_tech__c\":\"Databricks\"}"
                };

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = JsonConvert.SerializeObject(payload)
                    // = "{\"Email\":\"ryan.juanir@gmail.com\",\"Tag\":1,\"CreatedByUserId\":80,\"UploadedConvertrFileId\":6,\"CampaignId\":71203,\"FormId\":14182,\"ExtractedLead\":null,\"CustomLead\":\"{\\\"email\\\":\\\"ryan.juanir@gmail.com\\\",\\\"firstName\\\":\\\"Christina\\\",\\\"lastName\\\":\\\"Ingle\\\",\\\"address\\\":\\\"789 Orchard Ln\\\",\\\"city\\\":\\\"\\\",\\\"country\\\":\\\"AU\\\",\\\"state\\\":\\\"RBZ\\\",\\\"province\\\":\\\"\\\",\\\"postcode\\\":\\\"44101\\\",\\\"telephone\\\":\\\"13172723600\\\",\\\"companyname\\\":\\\"Beavercreek Police Dept\\\",\\\"companysize\\\":\\\"51-200\\\",\\\"companyrevenue\\\":\\\"50M\\\",\\\"industry\\\":\\\"Legal Solutions\\\",\\\"jobtitle\\\":\\\"Human Resources Director\\\",\\\"job_level__c\\\":\\\"Director Level\\\",\\\"asset_downloaded__c\\\":\\\"HRIS Buyer’s Guide\\\",\\\"publisher_created_date__c\\\":\\\"12/05/2025 8:40\\\",\\\"second_touch_asset__c\\\":\\\"\\\",\\\"second_touch_timestamp__c\\\":\\\"\\\",\\\"cq_response1__c\\\":\\\"Lets Go\\\",\\\"cq_response2__c\\\":\\\"None\\\",\\\"cq_response3__c\\\":\\\"\\\",\\\"whitepaper\\\":\\\"test\\\",\\\"linkedinurl__c\\\":\\\"linkedin.com/in/christinaingle\\\",\\\"promotion_type__c\\\":\\\"\\\",\\\"title_validation__c\\\":\\\"HUMAN RESOURCES DIRECTOR\\\",\\\"job_function__c\\\":\\\"Human Resources\\\",\\\"gdpr1__c\\\":\\\"test\\\"}\"}"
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
