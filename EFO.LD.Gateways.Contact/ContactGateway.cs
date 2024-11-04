

using Amazon.Runtime.Internal;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Models;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Core.Settings;
using Newtonsoft.Json;
using Polly;
using RestSharp;
using EFO.LD.Core.Models.Contact;
using ContactRequestModel = EFO.LD.Core.Models.Contact.ContactRequestModel;

namespace EFO.LD.Gateways.Contact
{
    public class ContactGateway : IContactGateway
    {
        private Dictionary<string, string> _authHeaders = new();
        private readonly ContactSettings _contactSettings;

        public ContactGateway(ContactSettings contactSettings)
        {
            _contactSettings = contactSettings;
        }

        public Dictionary<string, string> ContactHeaders()
        {
            var cmsHeaders = new Dictionary<string, string>
            {
                { "Authorization", $"Bearer {_contactSettings.ContactToken}" }
            };

            _authHeaders = cmsHeaders;
            return cmsHeaders;
        }

        public ContactResponseModel GetContactByCidAndEmail(ContactRequestModel request)
        {
            Console.WriteLine($"Contactn URL: {_contactSettings.ContactUrl}, {_contactSettings.ContactToken}");

            ContactResponseModel response = null;

            this.ContactHeaders();

            response = Policy
                       .Handle<RestTimeoutException>()
                       .WithRetryPolicy()
                       .InvokeResiliently<ContactResponseModel>(() =>
                       {
                            return WebApiHelper.GetRestData<ContactResponseModel>(
                            _contactSettings.ContactUrl,
                            $"/contact?cid={request.CampaignId}&email={request.Email}",
                            _authHeaders);
                       });

            if(response != null && response.Contact != null)
            {
                response.Contact.CampaignId = request.CampaignId;
                response.Contact.JsonResponse = Policy
                                               .Handle<RestTimeoutException>()
                                               .WithRetryPolicy()
                                               .InvokeResiliently<dynamic>(() =>
                                               {
                                                   return WebApiHelper.GetRestData<dynamic>(
                                                   _contactSettings.ContactUrl,
                                                   $"/contact?cid={request.CampaignId}&email={request.Email}",
                                                   _authHeaders);
                                               });


                Console.WriteLine($"Successfully retrieved contact API. CampaignId: {response.Contact.CampaignId} Email: {response.Contact.Email}");
            }

            return response;
        }
    }
}