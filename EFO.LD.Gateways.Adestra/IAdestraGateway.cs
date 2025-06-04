using EFO.LD.Core.Models.Adestra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Gateways.Adestra
{
    public interface IAdestraGateway
    {
        AdestraContactModel GetContactByContactId(int contactId);
        AdestraEventsSearchModel GetEvents(AdestraEventSearchRequestModel request);
        AdestraEventsStreamModel GetEventStream(AdestraEventStreamRequestModel request);
        AdestraLaunchModel GetLaunchByLaunchId(int launchId);
        AdestraLaunchListModel GetLaunchByCampaignIdAndLaunchId(int campaignId, int launchId);
        AdestraLaunchListModel GetLaunchesByCampaignId(List<int> campaignIds, int page);
        AdestraEventsSearchModel GetEventsByContactIdAndLaunchIds(int contactId, int page, List<int> launchedIds);
        AdestraCampaignModel GetCampaignByCampaignId(int campaignId);
        AdestraCampaignListModel GetCampaignListByClientRef(int campaignId);
        AdestraLeadsListModel GetListByCampaignId(string campaignId);
        IEnumerable<AdestraContactModel> GetContactByListId(int listId);
        AdestraContactListModel GetContactByListIdAndEmail(int listId, string email);
        AdestraEventsSearchModel GetClickEventsByContactIdAndLaunchId(int contactId, int launchId);
        AdestraEventsSearchModel GetClickEventsByContactId(int contactId, int page);
        AdestraLeadsListModel GetLeadsListByWorkspaceIds(List<int> workspaceIds, int page);
        AdestraContactListModel GetContactByTableIdAndListId(int tableId, int listId, int page);
        AdestraListResponseModel GetLeadsListById(int listId);
    }
}
