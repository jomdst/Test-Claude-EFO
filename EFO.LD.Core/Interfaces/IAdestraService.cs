using EFO.LD.Core.Dto;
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
    }
}
