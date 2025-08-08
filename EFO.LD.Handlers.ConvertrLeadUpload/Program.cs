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
                string accessKey = "ASIAS7BTOPVMS335XYAF";
                string secretKey = "SYfcqV37JQ/cqRWvWMOT/12iusF1KxA9lb7p1dwh";
                string sessionKey = "IQoJb3JpZ2luX2VjEGEaCXVzLWVhc3QtMiJHMEUCIB2sjxIz+dcaBVYcjoeZXJVK/fmmgbIVtMXT5r4c3pXNAiEA4BJGDQTPwJjlku/50D66RuhQYfF8Dwu6KVzqPWPVdCoqogMImv//////////ARAAGgwyMDQxMTg4NTA5MDUiDP1L9CalWOUE8bO0XCr2AqKVH2OXQpk3QSzeBfiVP79e3r41NGun4cvgAYMI0ubXXEbiSuzS9mkoJD3y3Mb5BzrnsDO9YQ9rDIDAN3LAVHbU+gduMMTezyeoEJiQ0EewtXDFrk3T3H2H5+GcEy+idIwVIFLg7/gNtWLiL3JeWEsq4enjrzqjSG660t8JGebOLlCfEpL4CihpXMQ5ndwhMgRl+JrEUytmtGMfVHDhM9Q6sJijxvZD9lASOXyPDJ/URxPZ7goqm5TMJrC2Cb2y3wr/w2enOn/Gt+8Oc6OSNqYEzqmV66bDVBgrQkyKOPgxwHQCTmoveXK6ze6wIfZL5STVp05Jq/mfkU/ZibNVt6UuTfUkYOtknV2AKelY7rfbyxmnx9RLUIH+ofWcVWrddtxCbKyW/EYdLnfWzPZgWQ13VHVtqJO1OsLtI7TD/rGgDmQ6vOxkw8j4gsQ/dDz684E4h4XMkf91R0nsX/G4ZL6u4JteO2R2zOjghUJXc3P6wTKCL2lvMKCM1cQGOqYBstaeSFdCPl6jQVf65n6f7roNz5Q7ZcOOhWlW2FMjaiKxTHgASbpF2+D6AsTZB16Ls51dKGupMFhmi9kzBiSsUzQYZI+HCsfzulvvr1YVPcawAOMMXgYsmtMz7JD5UsOukOZpGSC9A+gxdD2C99hgBxosG1m3A6hViXIrg0oFyuokwgVVAZWzQr2xp2DsMdLJabFFwClVjdTPxWFEuHrl7rV+o6dsEQ==";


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
                    //Body = JsonConvert.SerializeObject(payload)
                    Body = "{\"Email\":\"ryan.juanir@gmail.com\",\"Tag\":1,\"CreatedByUserId\":80,\"UploadedConvertrFileId\":6,\"CampaignId\":71203,\"FormId\":14182,\"ExtractedLead\":null,\"CustomLead\":\"{\\\"email\\\":\\\"ryan.juanir@gmail.com\\\",\\\"firstName\\\":\\\"Christina\\\",\\\"lastName\\\":\\\"Ingle\\\",\\\"address\\\":\\\"789 Orchard Ln\\\",\\\"city\\\":\\\"\\\",\\\"country\\\":\\\"AU\\\",\\\"state\\\":\\\"RBZ\\\",\\\"province\\\":\\\"\\\",\\\"postcode\\\":\\\"44101\\\",\\\"telephone\\\":\\\"13172723600\\\",\\\"companyname\\\":\\\"Beavercreek Police Dept\\\",\\\"companysize\\\":\\\"51-200\\\",\\\"companyrevenue\\\":\\\"50M\\\",\\\"industry\\\":\\\"Legal Solutions\\\",\\\"jobtitle\\\":\\\"Human Resources Director\\\",\\\"job_level__c\\\":\\\"Director Level\\\",\\\"asset_downloaded__c\\\":\\\"HRIS Buyer’s Guide\\\",\\\"publisher_created_date__c\\\":\\\"12/05/2025 8:40\\\",\\\"second_touch_asset__c\\\":\\\"\\\",\\\"second_touch_timestamp__c\\\":\\\"\\\",\\\"cq_response1__c\\\":\\\"Lets Go\\\",\\\"cq_response2__c\\\":\\\"None\\\",\\\"cq_response3__c\\\":\\\"\\\",\\\"whitepaper\\\":\\\"test\\\",\\\"linkedinurl__c\\\":\\\"linkedin.com/in/christinaingle\\\",\\\"promotion_type__c\\\":\\\"\\\",\\\"title_validation__c\\\":\\\"HUMAN RESOURCES DIRECTOR\\\",\\\"job_function__c\\\":\\\"Human Resources\\\",\\\"gdpr1__c\\\":\\\"test\\\"}\"}"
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
