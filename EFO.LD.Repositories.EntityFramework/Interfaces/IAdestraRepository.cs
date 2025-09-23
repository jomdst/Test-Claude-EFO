using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IAdestraRepository : IBaseRepository<EFOContext>
    {
        AdestraWorkspaceDto GetWorkspaceByWorkspaceId(int workspaceId);
        AdestraConfigurationDto GetLatestConfiguration();
        AdestraConfigurationDto GetConfigurationById(long configId);
        AdestraConfigurationDto CreateConfiguration(AdestraConfigurationDto config);
        AdestraConfigurationDto UpdateConfiguration(AdestraConfigurationDto config);
        IEnumerable<AdestraWorkspaceDto> GetAllWorkspace();
        WPSettingDto GetLatestWPSetting();
        WPSettingDto CreateNewWPSettings(WPSettingDto dto);

        AdestraListDto AddAdestraList(AdestraListDto dto);
        AdestraListDto GetLatestAdestraList();

        AdestraLeadsListHeaderDto AddLeadsListHeader(AdestraLeadsListHeaderDto dto);
        PaginatedResultDto<AdestraLeadsListHeaderDto> GetAllLeadsListHeader(PaginationDto dto);
        AdestraLeadsListHeaderDto GetLeadsListHeaderByWorkspaceIdAndCampaignId(int workspaceId, int campaignId);
        AdestraLeadsListHeaderDto GetLeadsListHeaderForReprocessLeads(int ListId, int workspaceId, int campaignId, string ListName);
        AdestraLeadsListHeaderDto GetLeadsListHeaderById(long id);
        AdestraLeadsListHeaderDto GetLeadsListHeaderByListId(int listId);
        AdestraLeadsListHeaderDto UpdateLeadsListHeader(AdestraLeadsListHeaderDto dto);
        AdestraLeadsListHeaderDto GetLatestLeadsListHeader();
        AdestraLeadsListHeaderDto GetLeadsListHeaderByWorkspaceIdAndCampaignIdAndListId(int workspaceId, int campaignId, int listId);

        AdestraLeadsListItemDto GetLeadsListItem(long id);
        AdestraLeadsListItemDto GetLeadsListItem(int listId, int workspaceId, int campaignId, string email);
        AdestraLeadsListItemDto GetLeadsListItem(int listId, int workspaceId, int campaignId, int contactId);
        AdestraLeadsListItemDto AddLeadsListItem(AdestraLeadsListItemDto dto);
        PaginatedResultDto<AdestraLeadsListItemDto> GetAllLeadsListItems(PaginationDto dto);
        AdestraLeadsListItemDto UpdateLeadsListItem(AdestraLeadsListItemDto dto);
        int GetLeadsListItemCount(int listId, int workspaceId);

        PaginatedResultDto<AdestraEventDto> GetAdestraEvents(PaginationDto dto);
        AdestraEventDto GetAdestraEvent(int id);
        AdestraEventDto GetAdestraEvent(int workspaceId, int launchId, int contactId);
        AdestraEventDto CreateOrUpdateAdestraEvent(AdestraEventDto dto);
        AdestraEventDto AddAdestraEvent(AdestraEventDto dto);
        AdestraEventDto UpdateAdestraEvent(AdestraEventDto dto);

        LeadsListCrawlerDto AddLeadsListCrawler(LeadsListCrawlerDto dto);
        LeadsListCrawlerDto GetLatestLeadsListCrawler();

        List<WhitepaperDto> SearchWhitepaper(int campaignId, int whitepaperId);
        List<WhitepaperDto> SearchWhitepaper(int campaignId, int whitepaperId, int siteId);
        List<WhitepaperDto> SearchWhitepaper(Expression<Func<Whitepaper, bool>> exppression);

        PaginatedResultDto<InvalidLeadsBatchJobLogDto> GetInvalidLeadsBatchJobLogs(PaginationDto dto);
        InvalidLeadsBatchJobLogDto GetInvalidLeadsBatchJobLogDto(long id);
        InvalidLeadsBatchJobLogDto CreateOrUpdateInvalidLeadsBatchJobLog(InvalidLeadsBatchJobLogDto dto);
        PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(int campaignId, PaginationDto pagination);
        PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(int campaignId, long leadId, PaginationDto pagination);
        PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(Expression<Func<InvalidLead, bool>> search, PaginationDto dto);
        InvalidLeadDto GetInvalidLead(long id);
        InvalidLeadDto CreateOrUpdateInvalidLead(InvalidLeadDto dto);
    }
}
