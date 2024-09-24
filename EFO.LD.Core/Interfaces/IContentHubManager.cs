using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IContentHubManager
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


        Task<CampaignSyncLogDto> CreateOrUpdateCampaignSyncLog(CampaignSyncLogDto dto);

        Task<CampaignSyncLogDto> UpdateCampaignSyncLog(int campaignId, int siteId, string batchId);

        Task<CampaignSyncLogDto> GetCampaignSyncLog(int campaignId, int siteId, string batchId);

        Task<PaginatedResultModel<CampaignSyncLogDto>> GetCampaignSyncLogs(ContentHubListRequestModel request);

        Task<WhitePaperSyncLogDto> CreateWhitePaperSyncLog(WhitePaperSyncLogDto dto);

        Task<WhitePaperSyncLogDto> GetWhitePaperSyncLog(int campaignId, int whitePaperId, int landingPageId);

        Task<PaginatedResultModel<WhitePaperSyncLogDto>> GetWhitePaperSyncLogs(ContentHubListRequestModel request);

        Task<WhitePaperSyncLogSummaryDto> CreateOrUpdateWhitePaperSyncLogSummary(WhitePaperSyncLogSummaryDto dto);

        Task<WhitePaperSyncLogSummaryDto> UpdateWhitePaperSyncLogSummary(int campaignId, int whitePaperId, int landingPageId, string batchId, WhitePaperLinkDto newWhitePaperLink, string username);

        Task<WhitePaperSyncLogSummaryDto> GetWhitePaperSyncLogSummary(int campaignId, int whitePaperId, int landingPageId);

        Task<WhitePaperSyncLogSummaryDto> GetWhitePaperSyncLogSummary(int campaignId, int whitePaperId, int landingPageId, string batchId);

        Task<PaginatedResultModel<WhitePaperSyncLogSummaryDto>> GetWhitePaperSyncLogSummaries(ContentHubListRequestModel request);
        Task<CampaignInfoDto> GetCampaignInfoByCampignId(int campaignId);

        Task<BaseChangeTrackedResponseModel<CompanyDto>> CreateCompany(CompanyDto dto);
        Task<BaseChangeTrackedResponseModel<CompanyDto>> UpdateCompany(CompanyDto dto);
        Task<CompanyDto> GetCompanyBySiteIdAndCompanyId(int siteId, int companyId);

        Task<BaseChangeTrackedResponseModel<FormDto>> CreateForm(FormDto dto);
        Task<BaseChangeTrackedResponseModel<FormDto>> UpdateForm(FormDto dto);
        Task<FormDto> GetFormByPk(string pk);
        Task<PaginatedResultModel<FormDto>> GetForms(FormListRequestModel request);
        Task<FormDto> GetDDGUrl(int siteId, int campaignId, int whitePaperId, int landingPageId);
    }
}