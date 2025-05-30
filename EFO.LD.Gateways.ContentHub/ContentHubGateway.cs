using EFO.LD.Core.Extensions;
using EFO.LD.Core.Models.ContentHub;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Polly;

namespace EFO.LD.Gateways.ContentHub
{
    public class ContentHubGateway : IContentHubGateway
    {
        private Dictionary<string, string> _authHeaders = new();
        private readonly EfoSettings _efoSettings;

        public ContentHubGateway(EfoSettings efoSettings)
        {
            _efoSettings = efoSettings;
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

        public FormResponseModel GetForm(string formId)
        {
            try
            {
                return Policy
                    .Handle<RestTimeoutException>()
                    .WithRetryPolicy()
                    .InvokeResiliently<FormResponseModel>(() =>
                    {
                        return WebApiHelper.GetRestData<FormResponseModel>(
                            _efoSettings.ContentHubApiUrl,
                            $"/api/ContentHubForms/getFormByPk/{formId}",
                            _authHeaders);
                    });
            }
            catch (Exception ex) {
                LogUtils.LogERROR(ex, $"Unable to find FormId:[{formId}]");
                return null;
            }
        }
    }
}
