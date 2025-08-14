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

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":71203,\"FormId\":14182,\"UploadedToConvertr\":\"false\",\"FileName\":\"71203-Valid lead from 73775.csv\",\"Tag\":1}"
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
