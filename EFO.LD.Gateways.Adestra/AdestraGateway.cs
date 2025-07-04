using Amazon.Runtime.Internal;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Gateways.Adestra
{
    public class AdestraGateway : IAdestraGateway
    {
        EfoSettings _efoSettings;
        private Dictionary<string, string> _authHeaders = new();
        public AdestraGateway(EfoSettings efoSettings) 
        {
            _efoSettings = efoSettings;
        }

        private Dictionary<string, string> GenerateRequestHeaders()
        {
            //var plainTextBytes = System.Text.Encoding.UTF8.GetBytes($"{_efoSettings.AdestraApiUsername}:{_efoSettings.AdestraApiPassword}");
            //var authToken = System.Convert.ToBase64String(plainTextBytes);
            var cmsHeaders = new Dictionary<string, string>
            {
                { "Authorization", $"TOKEN {_efoSettings.AdestraApiToken}" }
            };

            _authHeaders = cmsHeaders;
            return cmsHeaders;
        }

        public AdestraContactModel GetContactByContactId(int contactId)
        {
            AdestraContactModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraContactModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraContactModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/contacts/{contactId}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraEventsSearchModel GetEvents(AdestraEventSearchRequestModel request)
        {
            GenerateRequestHeaders();

            string searchType = "search:type=";

            string searchPayload = string.Empty;

            if(request.SearchTypes.Any())
            {
                int counter = 0;

                foreach(var types in request.SearchTypes)
                {
                    if(counter == 0)
                    {
                        searchPayload = $"{searchType}{types.ToLower()}";
                    }
                    else
                    {
                        searchPayload += $"&{searchType}{types.ToLower()}";
                    }

                    counter++;
                }
            }

            return Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraEventsSearchModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraEventsSearchModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/events?{searchPayload}&paging:page_size=250&paging:page={request.Pagination}&options:include_link_url=true",
                           _authHeaders);
                       });
        }

        public AdestraEventsStreamModel GetEventStream(AdestraEventStreamRequestModel request)
        {
            GenerateRequestHeaders();

            string searchType = "options:type=";

            string searchPayload = string.Empty;

            if (request.SearchTypes.Any())
            {
                int counter = 0;

                foreach (var types in request.SearchTypes)
                {
                    if (counter == 0)
                    {
                        searchPayload = $"{searchType}{types.ToLower()}";
                    }
                    else
                    {
                        searchPayload += $"&{searchType}{types.ToLower()}";
                    }

                    counter++;
                }
            }

            return Policy
                .Handle<RestTimeoutException>()
                .WithRetryPolicy()
                .InvokeResiliently<AdestraEventsStreamModel>(() =>
                {
                    return WebApiHelper.GetRestData<AdestraEventsStreamModel>(
                    _efoSettings.AdestraApiUrl,
                    $"/events/stream?{searchPayload}&options:include_email=true&options:include_link_url=true&options:rows={request.PageSize}&last_id={request.EventLastId}",
                    _authHeaders);
                });
        }

        public AdestraLaunchModel GetLaunchByLaunchId(int launchId)
        {
            AdestraLaunchModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraLaunchModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraLaunchModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/launches/{launchId}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraLaunchListModel GetLaunchByCampaignIdAndLaunchId(int campaignId, int launchId)
        {
            AdestraLaunchListModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraLaunchListModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraLaunchListModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/launches?search:campaign_id={campaignId}&search:id={launchId}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraLaunchListModel GetLaunchesByCampaignId(List<int> campaignIds, int page)
        {
            AdestraLaunchListModel response = null;

            string searchType = "search:campaign_id=";

            string searchPayload = string.Empty;

            if (campaignIds.Any())
            {
                int counter = 0;

                foreach (var id in campaignIds)
                {
                    if (counter == 0)
                    {
                        searchPayload = $"{searchType}{id}";
                    }
                    else
                    {
                        searchPayload += $"&{searchType}{id}";
                    }

                    counter++;
                }
            }

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraLaunchListModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraLaunchListModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/launches?{searchPayload}&paging:page={page}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraEventsSearchModel GetEventsByContactIdAndLaunchIds(int contactId, int page, List<int> launchedIds)
        {
            AdestraEventsSearchModel response = null;

            string searchType = "search:launch_id=";

            string searchPayload = string.Empty;

            if (launchedIds.Any())
            {
                int counter = 0;

                foreach (var projectId in launchedIds)
                {
                    if (counter == 0)
                    {
                        searchPayload = $"{searchType}{projectId}";
                    }
                    else
                    {
                        searchPayload += $"&{searchType}{projectId}";
                    }

                    counter++;
                }
            }

            this.GenerateRequestHeaders();


            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraEventsSearchModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraEventsSearchModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/events?search:type=click&options:include_link_url=true&paging:page={page}&search:contact_id={contactId}&{searchPayload}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraCampaignModel GetCampaignByCampaignId(int campaignId)
        {
            AdestraCampaignModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraCampaignModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraCampaignModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/campaigns/{campaignId}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraCampaignListModel GetCampaignListByClientRef(int campaignId)
        {
            AdestraCampaignListModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraCampaignListModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraCampaignListModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/campaigns?search:client_ref={campaignId}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraLeadsListModel GetListByCampaignId(string campaignId)
        {
            AdestraLeadsListModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraLeadsListModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraLeadsListModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/lists?search:name={campaignId} Leads List",
                           _authHeaders);
                       });

            return response;
        }

        public IEnumerable<AdestraContactModel> GetContactByListId(int listId)
        {
            IEnumerable<AdestraContactModel> response = Enumerable.Empty<AdestraContactModel>();

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<IEnumerable<AdestraContactModel>>(() =>
                       {
                           return WebApiHelper.GetRestData<IEnumerable<AdestraContactModel>>(
                           _efoSettings.AdestraApiUrl,
                           $"/core_tables/1/contacts?search:_list_id={listId}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraContactListModel GetContactByListIdAndEmail(int listId, string email)
        {
            AdestraContactListModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraContactListModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraContactListModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/core_tables/1/contacts?search:_list_id={listId}&search:email={email}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraEventsSearchModel GetClickEventsByContactIdAndLaunchId(int contactId, int launchId)
        {
            GenerateRequestHeaders();

            return Policy
                .Handle<RestTimeoutException>()
                .WithRetryPolicy()
                .InvokeResiliently<AdestraEventsSearchModel>(() =>
                {
                    return WebApiHelper.GetRestData<AdestraEventsSearchModel>(
                    _efoSettings.AdestraApiUrl,
                    $"/events?search:type=click&options:include_link_url=true&search:contact_id={contactId}&search:launch_id={launchId}",
                    _authHeaders);
                });
        }

        public AdestraEventsSearchModel GetClickEventsByContactId(int contactId, int page)
        {
            GenerateRequestHeaders();

            return Policy
                .Handle<RestTimeoutException>()
                .WithRetryPolicy()
                .InvokeResiliently<AdestraEventsSearchModel>(() =>
                {
                    return WebApiHelper.GetRestData<AdestraEventsSearchModel>(
                    _efoSettings.AdestraApiUrl,
                    $"/events?search:type=click&options:include_link_url=true&paging:page={page}&search:contact_id={contactId}",
                    _authHeaders);
                });
        }

        public AdestraLeadsListModel GetLeadsListByWorkspaceIds(List<int> workspaceIds, int page)
        {
            AdestraLeadsListModel response = null;

            this.GenerateRequestHeaders();

            string search = "search:workspace_id=";

            string searchPayload = string.Empty;

            if (workspaceIds.Any())
            {
                int counter = 0;

                foreach (var workspaceId in workspaceIds)
                {
                    if (counter == 0)
                    {
                        searchPayload = $"{search}{workspaceId}";
                    }
                    else
                    {
                        searchPayload += $"&{search}{workspaceId}";
                    }

                    counter++;
                }
            }

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraLeadsListModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraLeadsListModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/lists?{searchPayload}&paging:page_size=250&paging:page={page}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraContactListModel GetContactByTableIdAndListId(int tableId, int listId, int page)
        {
            AdestraContactListModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraContactListModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraContactListModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/core_tables/{tableId}/contacts?search:_list_id={listId}&paging:page_size=250&paging:page={page}",
                           _authHeaders);
                       });

            return response;
        }

        public AdestraListResponseModel GetLeadsListById(int listId)
        {
            AdestraListResponseModel response = null;

            this.GenerateRequestHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraListResponseModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraListResponseModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/lists/{listId}",
                           _authHeaders);
                       });

            return response;
        }
    }
}
