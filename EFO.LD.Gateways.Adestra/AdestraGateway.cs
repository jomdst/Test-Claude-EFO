using EFO.LD.Core.Extensions;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public AdestraEventModel GetEvents(AdestraEventSearchRequestModel request)
        {
            AdestraEventModel response = null;

            this.GenerateRequestHeaders();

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

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<AdestraEventModel>(() =>
                       {
                           return WebApiHelper.GetRestData<AdestraEventModel>(
                           _efoSettings.AdestraApiUrl,
                           $"/events?{searchPayload}&paging:page_size=250&paging:page={request.Pagination}",
                           _authHeaders);
                       });

            return response;
        }
    }
}
