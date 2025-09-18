using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrLeadUpload;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using EFO.LD.Service;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EFO.LD.Tests
{
    public class GeneralPurposeTests
    {
        private EfoSettings _settings;
        private ConvertrSettings _convertrSettings;
        private AuthModel _authModel;

        private IEfoSubmissionRepository _efoSubmissionRepository;

        private IConvertrGateway _convertrGateway;

        private ILeadAutoUploadService _leadAutoUploadService;
        private ILeadAutoUploadRepository _repo;
        private ISQSPublisher _sqsPublisher;


        [SetUp]
        public void Setup()
        {
            _convertrSettings = new ConvertrSettings
            {
                BaseApiUrl = "https://demandsciencegroup.cvtr.io",
                PublisherId = 11074,
                Username = "jerome.corpuz@demandscience.com",
                Password = "Jac-84cvtr",
            };
            var route = "api/login";

            var loginParams = new Dictionary<string, string>
            {
                { "username", "contenthubsupport@demandscience.com" },
                { "password", "Contenthubsupport-2" }
            };

            _authModel = WebApiHelper.PostRestUrlEncoded<AuthModel>(_convertrSettings.BaseApiUrl, route, loginParams, null);

            _settings = new EfoSettings
            {
                //staging
                AdestraConnectionStringWriter = "PWXrJXeC8XZ9KxZJCtl1x2MRuyNKnGtZasqTQGwQKaJkcVN/Dpu9iS7SLdiMzBMa8XbUVri73QG2Wc78PaK5Tgv1NH2DE77dSeMyz9uAY2u4iLM4zldoCIbx3DZTIkpBCZY8Ypqg8kWCFAuPg+Gjd5AqRyoQbKcYNxja6arAANqgFy8ccjTWosci6hdtV2wKsIZXGP2bV4bymY1K4U9koqeB/RVDqaqy/QvdeATFaS7I62PYrBUBGIE3lNrdRzH9JpeRCA7xKLRikqojzMYwheqj4GUwnaFrbcPqbkR2QtOA7tgLeV7vEfzkoS2ir9d8kHPoq25mRH0nO+67fnGuxEOvYfA6A78ZHLa2jsWy13E=",
                AdestraConnectionStringReader = "PWXrJXeC8XZ9KxZJCtl1x2MRuyNKnGtZasqTQGwQKaJkcVN/Dpu9iS7SLdiMzBMa8XbUVri73QG2Wc78PaK5Tgv1NH2DE77dSeMyz9uAY2u4iLM4zldoCIbx3DZTIkpBCZY8Ypqg8kWCFAuPg+Gjd5AqRyoQbKcYNxja6arAANqgFy8ccjTWosci6hdtV2wKsIZXGP2bV4bymY1K4U9koqeB/RVDqaqy/QvdeATFaS7I62PYrBUBGIE3lNrdRzH9JpeRCA7xKLRikqojzMYwheqj4GUwnaFrbcPqbkR2QtOA7tgLeV7vEfzkoS2ir9d8kHPoq25mRH0nO+67fnGuxEOvYfA6A78ZHLa2jsWy13E=",

                //dev
                //AdestraConnectionStringReader = "t6/wskLY0ucUtmwxDAp3vg/ivJ0+rJxpVucBK1Igb6C3E0dzX0ROyxYkjO0Tal5tIv5naJsTVkXserH3NJuJNx96UQNgu3m2gXRArkuWOjNFMurcof8Ocegq+cVNJVPcIca+AiaMl5m/6nt1WxJPJnLJn4RpDKZgkhr/wsfsalwLXjil0FEVOb0RiuQAyyC+f+nhXZEowz1KKOIGa+yuUIbbdL5Q+suUTLUSz2ZKOEwVBv3fpY7SPEqNRe3sZBIHhhk2YQV+05jCeRv+At/fjWVeBaOg6jsJ9aau00xkRNj0wmY+Pa1e46/1ssg15Jp86L1wKisjyPkB40YOa8NkrrAZY8uVUY2+S6OHfQxx05o=",
                //AdestraConnectionStringWriter = "t6/wskLY0ucUtmwxDAp3vg/ivJ0+rJxpVucBK1Igb6C3E0dzX0ROyxYkjO0Tal5tIv5naJsTVkXserH3NJuJNx96UQNgu3m2gXRArkuWOjNFMurcof8Ocegq+cVNJVPcIca+AiaMl5m/6nt1WxJPJnLJn4RpDKZgkhr/wsfsalwLXjil0FEVOb0RiuQAyyC+f+nhXZEowz1KKOIGa+yuUIbbdL5Q+suUTLUSz2ZKOEwVBv3fpY7SPEqNRe3sZBIHhhk2YQV+05jCeRv+At/fjWVeBaOg6jsJ9aau00xkRNj0wmY+Pa1e46/1ssg15Jp86L1wKisjyPkB40YOa8NkrrAZY8uVUY2+S6OHfQxx05o=",


                DatabaseMajorVersion = 8,
                DatabaseMinorVersion = 0,
                DatabaseBuild = 39,
                DatabaseMaxRetryCount = 5,
                DatabaseMaxRetryDelayInSeconds = 30,
                AWSRegion = "us-east-2",
                AccessKey = "AKIAS7BTOPVM4UXOY5WN",
                SecretKey = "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",
                ConvertrTokenSecretName = "efo-convertr-accesstoken",
                ConvertrPublisherTokenSecretName = "efo-convertr-publisher-access-token",
                EfoSubmissionTable = "develop-efo-EfoSubmissionTable-89KUH4J0IUB2",
                
            };

            _sqsPublisher = new SQSPublisher(_settings);

            _convertrGateway = new ConvertrGateway(_settings, _convertrSettings);

            _efoSubmissionRepository = new EfoSubmissionRepository(_settings);

            _repo = new LeadAutoUploadRepository(_settings);

            _leadAutoUploadService = new LeadAutoUploadService(_convertrGateway, _repo, _efoSubmissionRepository, _sqsPublisher, _settings);
        }

        [Test]
        public void RepoSampleTest()
        {

            ILeadAutoUploadRepository repo = new LeadAutoUploadRepository(_settings);


            repo.UpsertUploadHeader(new LeadAutoUploadDto
            {

                Active = true,
                CampaignId = 12345,
                FormId = 1231,
                CronSchedule = "* * * *",
                CampaignStartDate = DateTime.Parse("08/10/2025"),
                CampaignEndDate = DateTime.Parse("08/15/2025"),
                PublishedBy = "test-user",
                TotalOrder = 130

            });




            repo.AddUploadRecord(new LeadAutoUploadRecordsDto
            {
                LeadAutoUploadId = 1,
                Action = 1,
                LeadsInQueue = 100,
                LeadAutoUploadDto = new LeadAutoUploadDto { Id = 1 },
                Remarks = "Unit test run",
                Result = true,
                TotalOrder = 130,
                TotalPublished = 100,
                UpdatedByUser = "test-user",
                Valid = 90,
                InValid = 10

            });

            var a = 1;

        }

        [Test]
        public void getUploadsRepo()
        {
            ILeadAutoUploadRepository repo = new LeadAutoUploadRepository(_settings);


            //var result = repo.GetUploadRecords(x => x.LeadAutoUploadId == 1);

            var result = repo.GetUploadHeaderRecords(x => x.CampaignId == 71551);

            var a = 1;
        }

        [Test]
        public void getConvertrLeads()
        {
            var baseapiUrl = "https://demandsciencegroup.cvtr.io";
            var route = "api/v4/leads?campaign.id[]=71203&leadStatus.id[]=1";
            var _authHeaders = new Dictionary<string, string>
            {
                { "Authorization", $"Bearer {_authModel.AccessToken}" },
                { "Accept", "*/*" }
            };

            var result = WebApiHelper.GetRestDataContent<HydraResponse<Lead>>(baseapiUrl, route, _authHeaders, true);

            //var mainFormResult = result.Member

            var a = 1;
        }

        [Test]
        public void getCampaignInfo()
        {
            var baseapiUrl = "https://demandsciencegroup.cvtr.io";
            var route = "api/v4/campaigns?campaignPublishers.publisher.id[]=11074&status[]=active";
            var _authHeaders = new Dictionary<string, string>
            {
               { "Authorization", $"Bearer {_authModel.AccessToken}" },
                { "Accept", "*/*" }
            };


            var result = WebApiHelper.GetRestDataContent<HydraResponse<Campaign>>(baseapiUrl, route, _authHeaders, true);

            //var estDate = result.Member.First().StartDate.ConvertToEasternTime();

            var a = 1;
        }

        [Test]
        public void GetLeadsAutoUploadGateway()
        {
            var result = _convertrGateway.GetLeadsAutoUpload(12345);
            var a = 1;
        }

        [Test]
        public void GetLeadSubmissionRepo()
        {


            var result = _efoSubmissionRepository.GetLeadsInQueue(new Core.Models.EfoRecordsByCampaignAndFormIdRequestModel
            {
                CampaignId = 71203,

            }).Result;


            var a = 1;
        }

        [Test]
        public void GetUploadsService()
        {
            var result = _leadAutoUploadService.GetAutoUploads(new LeadAutoUploadRequestModel
            {
                LeadAutoUploadInfo = new LeadAutoUploadDto
                {
                    CampaignId = 0
                }
            }).GetAwaiter().GetResult();


            var a = 1;
        }

        [Test]
        public void CreateAutoLeadUpload()
        {
            //var result = _leadAutoUploadService.CreateAutoLeadUpload(new LeadAutoUploadRequestModel
            //{
            //    Action = "Init",
            //    LeadAutoUploadInfo = new LeadAutoUploadDto
            //    {
            //        CampaignId = 71551,
            //        CronSchedule = "*/5 * * * *"
            //    }
            //}).GetAwaiter().GetResult();


            var updateResult = _leadAutoUploadService.CreateAutoLeadUpload(new LeadAutoUploadRequestModel
            {
                Action = Core.Enums.LeadAutoUploadActions.Init,
                LeadAutoUploadInfo = new LeadAutoUploadDto
                {
                    CampaignId = 77777,
                    PublishedBy = "unit-test",

                }
            }).GetAwaiter().GetResult();


            var a = 1;
        }

        [Test]
        public void UPdateUpdateAutoLeadUpload()
        {
            //var result = _leadAutoUploadService.UpdateAutoLeadUpload(new LeadAutoUploadRequestModel
            //{
            //    Action = Core.Enums.LeadAutoUploadActions.Deactivate,
            //    LeadAutoUploadInfo = new LeadAutoUploadDto
            //    {
            //        Id = 1,
            //        CampaignId = 77777,
            //        Active = false,  
            //        PublishedBy = "unit-test-update",
            //    }
            //}).GetAwaiter().GetResult();

            var result = _leadAutoUploadService.UpdateAutoLeadUpload(new LeadAutoUploadRequestModel
            {
                Action = Core.Enums.LeadAutoUploadActions.Update,
                LeadAutoUploadInfo = new LeadAutoUploadDto
                {
                    Id = 1,
                    CampaignDomainLimit = 5,
                    CampaignStartDate = DateTime.Parse("08/20/2025"),
                    CampaignEndDate = DateTime.Parse("08/30/2025"),
                    PublisheStart = DateTime.Parse("08/20/2025"),
                    PublisheEnd = DateTime.Parse("08/22/2025"),

                    PublishedBy = "unit-test-update",
                }
            }).GetAwaiter().GetResult();

            var a = 1;
        }

        [Test]
        public void PublishTest()
        {

            _leadAutoUploadService.PublishAutoLeadUpload(new LeadAutoUploadRequestModel
            {
                Action = LeadAutoUploadActions.Publish,
                ConvertrLeadUpload = new ConvertrLeadUploadModel
                {
                    Email = "jerome.corpuz@gmail.com",
                    CampaignId = 71203
                },
                LeadAutoUploadInfo = new LeadAutoUploadDto
                {
                    PublishedBy = "unit-test-user"
                }
            }).GetAwaiter().GetResult();

            var a = 1;
        }
    }

    public class Lead
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int LeadStatusId { get; set; }

        [JsonProperty(PropertyName = "globalForm.id")]
        public int formId { get; set; }

        [JsonProperty(PropertyName = "globalForm")]
        public Form GlobalForm { get; set; }
    }

}
