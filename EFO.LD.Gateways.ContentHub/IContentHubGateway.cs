using EFO.LD.Core.Models.ContentHub;

namespace EFO.LD.Gateways.ContentHub
{
    public interface IContentHubGateway
    {
        GetWhitePapersResponseModel GetWhitePapers(ContentHubListRequestModel request);
        GetWhitePapersResponseModel GetWhitePaperTitleByCampaignId(ContentHubListRequestModel request);
        LandingPageListingModel GetLandingPageListing(LandingPageListingRequestModel request);
        FormResponseModel GetForm(string formId);
    }
}
