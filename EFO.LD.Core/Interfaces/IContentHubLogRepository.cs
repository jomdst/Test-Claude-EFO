using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Models.Base;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IContentHubLogRepository
    {
        Task<CampaignSyncLogDto> CreateOrUpdateCampaignSyncLog(CampaignSyncLogDto dto);

        Task<CampaignSyncLogDto> GetCampaignSyncLog(int campaignId, int siteId, string batchId);

        Task<PaginatedResultModel<CampaignSyncLogDto>> GetCampaignSyncLogs(ContentHubListRequestModel request);

        Task<WhitePaperSyncLogDto> CreateWhitePaperSyncLog(WhitePaperSyncLogDto dto);

        Task<WhitePaperSyncLogDto> GetWhitePaperSyncLog(int campaignId, int whitePaperId, int landingPageId, bool getLatest = true);

        Task<PaginatedResultModel<WhitePaperSyncLogDto>> GetWhitePaperSyncLogs(ContentHubListRequestModel request);

        Task<WhitePaperSyncLogSummaryDto> CreateOrUpdateWhitePaperSyncLogSummary(WhitePaperSyncLogSummaryDto dto);

        Task<WhitePaperSyncLogSummaryDto> GetWhitePaperSyncLogSummary(int campaignId, int whitePaperId, int landingPageId);

        Task<WhitePaperSyncLogSummaryDto> GetWhitePaperSyncLogSummary(int campaignId, int whitePaperId, int landingPageId, string batchId);

        Task<PaginatedResultModel<WhitePaperSyncLogSummaryDto>> GetWhitePaperSyncLogSummaries(ContentHubListRequestModel request);
    }
}
