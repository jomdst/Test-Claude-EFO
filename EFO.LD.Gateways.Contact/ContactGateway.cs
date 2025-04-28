using EFO.LD.Core.Extensions;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Models.ContentHub;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Polly;
using ContactRequestModel = EFO.LD.Core.Models.Contact.ContactRequestModel;

namespace EFO.LD.Gateways.Contact
{
    public class ContactGateway : IContactGateway
    {
        private Dictionary<string, string> _authHeaders = new();
        private readonly ContactSettings _contactSettings;
        private readonly EfoSettings _efoSettings;

        public ContactGateway(ContactSettings contactSettings, EfoSettings efoSettings)
        {
            _contactSettings = contactSettings;
            _efoSettings = efoSettings;
        }

        public Dictionary<string, string> ContactHeaders()
        {
            var cmsHeaders = new Dictionary<string, string>
            {
                { "Authorization", $"Bearer {_contactSettings.ContactToken}" }
            };

            _authHeaders = cmsHeaders;
            return cmsHeaders;
        }

        public ContactResponseModel GetContactByCidAndEmail(ContactRequestModel request)
        {
            Console.WriteLine($"Contactn URL: {_contactSettings.ContactUrl}, {_contactSettings.ContactToken}");

            ContactResponseModel response = null;

            this.ContactHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<ContactResponseModel>(() =>
                       {
                            return WebApiHelper.GetRestData<ContactResponseModel>(
                            _contactSettings.ContactUrl,
                            $"/contact?cid={request.CampaignId}&email={request.Email}",
                            _authHeaders);
                       });

            if(response != null && response.Contact != null)
            {
                Console.WriteLine($"Successfully retrieved contact API. CampaignId: {request.CampaignId} Email: {request.Email}");
            }

            return response;
        }

        public GetWhitePapersResponseModel GetWhitePapers(ContentHubListRequestModel request)
        {
            var response = new GetWhitePapersResponseModel();

            response = Policy
                      .Handle<RestTimeoutException>()
                      .WithRetryPolicy()
                      .InvokeResiliently<GetWhitePapersResponseModel>(() =>
                      {
                          return WebApiHelper.PostRestJson<GetWhitePapersResponseModel>(
                           _efoSettings.ContentHubApiUrl,
                           $"/api/leads/getWhitePapers",
                           request,
                           _authHeaders);
                      });

            return response;
        }

        public GetWhitePapersResponseModel GetWhitePaperTitleByCampaignId(ContentHubListRequestModel request)
        {
            var response = new GetWhitePapersResponseModel();

            response = Policy
                      .Handle<RestTimeoutException>()
                      .WithRetryPolicy()
                      .InvokeResiliently<GetWhitePapersResponseModel>(() =>
                      {
                          return WebApiHelper.PostRestJson<GetWhitePapersResponseModel>(
                           _efoSettings.ContentHubApiUrl,
                           $"/api/leads/getWhitePaperTitleByCampaignId",
                           request,
                           _authHeaders);
                      });

            return response;
        }

        public LandingPageListingModel GetLandingPageListing(LandingPageListingRequestModel request)
        {
            var response = new LandingPageListingModel();

            response = Policy
                      .Handle<RestTimeoutException>()
                      .WithRetryPolicy()
                      .InvokeResiliently<LandingPageListingModel>(() =>
                      {
                          return WebApiHelper.PostRestJson<LandingPageListingModel>(
                           _efoSettings.ContentHubApiUrl,
                           $"/api/leads/getLandingPageListing",
                           request,
                           _authHeaders);
                      });

            return response;
        }
    }
}