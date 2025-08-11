using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Formidable;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IAdestraService
    {
        AdestraContactResponseModel GetContactByContactId(int contactId);
        AdestraSearchResponseModel GetEvents(AdestraEventSearchRequestModel request);
        AdestraConfigurationResponseModel GetLatestConfiguration();
        AdestraConfigurationResponseModel CreateConfig(AdestraConfigurationModel request);
        StringResponseModel SearchCampaignByCampaignId(int campaignId);
        IEnumerable<FormidableFieldModel> GetFormFields(int formId);
        BoolResponseModel PostToWordpress(PostFieldModel request);
        Task PublishAdestraEntry(AdestraEntryModel adestraEntry);
        Task PublishAdestraDLQEntry(AdestraEntryModel adestraEntry);
        Task SQSQueue(string queueUrl, string serializedBody);
        AdestraEventDto GetItemClickEvent(int workspaceId, int campaignId, int launchId, int contactId, long leadsListItemId);
        List<AdestraEventDto> GetItemClickEventList(int workspaceId, int campaignId, int launchId, int contactId, long leadsListItemId);
        AdestraSecondTouchModel GetSecondTouch(int campaignId, int contactId, int workspaceId);
        IEnumerable<AdestraWorkspaceDto> GetAllWorkspace();

        AdestraListDto AddAdestraList(AdestraListDto dto);
        AdestraListDto GetLatestAdestraList();

        AdestraLeadsListHeaderDto AddLeadsListHeader(AdestraLeadsListHeaderDto dto);
        PaginatedResultDto<AdestraLeadsListHeaderDto> GetAllLeadsListHeader(PaginationDto dto);
        AdestraLeadsListHeaderDto GetLeadsListHeaderByWorkspaceIdAndCampaignId(int workspaceId, int campaignId);
        AdestraLeadsListHeaderDto GetLeadsListHeaderForReprocessLeads(int listId, int workspaceId, int campaignId, string listName);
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

        LeadsListCrawlerDto AddLeadsListCrawler(LeadsListCrawlerDto dto);
        LeadsListCrawlerDto GetLatestLeadsListCrawler();
    }
}
