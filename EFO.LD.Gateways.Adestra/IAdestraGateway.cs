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
        AdestraLaunchListModel GetLaunchesByCampaignId(List<int> campaignIds, int page);
        AdestraCampaignModel GetCampaignByCampaignId(int campaignId);
        AdestraCampaignListModel GetCampaignListByClientRef(int campaignId);
        AdestraLeadsListModel GetListByCampaignId(string campaignId);
        IEnumerable<AdestraContactModel> GetContactByListId(int listId);
        AdestraContactListModel GetContactByListIdAndEmail(int listId, string email);
        AdestraEventModel GetEventsByContactIdAndLaunchId(int contactId, int launchId);
        AdestraEventModel GetEventsByContactId(int contactId, int page);
        AdestraEventModel GetEventsByContactIdAndLaunchIds(int contactId, int page, List<int> launchedIds);
    }
}
