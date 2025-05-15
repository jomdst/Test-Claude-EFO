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
        AdestraEventModel GetEvents(AdestraEventSearchRequestModel request);
        AdestraEventStreamModel GetEventStream(AdestraEventStreamRequestModel request);
        AdestraLaunchModel GetLaunchByLaunchId(int launchId);
        AdestraCampaignModel GetCampaignByCampaignId(int campaignId);
        AdestraLeadsListModel GetListByCampaignId(string campaignId);
        IEnumerable<AdestraContactModel> GetContactByListId(int listId);
        AdestraContactListModel GetContactByListIdAndEmail(int listId, string email);
        AdestraEventModel GetEventsByContactIdAndLaunchId(int contactId, int launchId);
        AdestraEventModel GetEventsByContactId(int contactId, int page);
        AdestraLeadsListModel GetLeadsListByWorkspaceIds(List<int> workspaceIds, int page);
        AdestraContactListModel GetContactByTableIdAndListId(int tableId, int listId, int page);
        AdestraListResponseModel GetLeadsListById(int listId);
    }
}
