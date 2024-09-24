using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Models.Base;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IContentHubRepository
    {
        Task<BaseChangeTrackedResponseModel<CampaignDto>> CreateOrUpdateCampaign(CampaignDto dto);
        Task<CampaignDto> GetCampaign(int campaignId);
        Task<PaginatedResultModel<CampaignDto>> GetCampaigns(BaseListRequestModel request);

        Task<BaseChangeTrackedResponseModel<WhitePaperDto>> CreateOrUpdateWhitePaper(WhitePaperDto dto);
        Task<WhitePaperDto> GetWhitePaper(int campaignId, int whitePaperId);
        Task<PaginatedResultModel<WhitePaperDto>> GetWhitePapers(ContentHubListRequestModel request);

        Task<BaseChangeTrackedResponseModel<LandingPageDto>> CreateOrUpdateLandingPage(LandingPageDto dto);
        Task<LandingPageDto> GetLandingPage(int campaignId, int whitePaperId, int landingPageId);
        Task<PaginatedResultModel<LandingPageDto>> GetLandingPages(ContentHubListRequestModel request);

        Task<BaseChangeTrackedResponseModel<SiteDto>> CreateOrUpdateSite(SiteDto dto);
        Task<SiteDto> GetSite(int siteId);
        Task<PaginatedResultModel<SiteDto>> GetSites(BaseListRequestModel request);
        Task<CampaignInfoDto> GetCampaignInfoByCampaignId(int campaignId);

        Task<BaseChangeTrackedResponseModel<CompanyDto>> CreateCompany(CompanyDto dto);
        Task<BaseChangeTrackedResponseModel<CompanyDto>> UpdateCompany(CompanyDto dto);
        Task<CompanyDto> GetCompany(int siteId, int companyId);
    }
}
