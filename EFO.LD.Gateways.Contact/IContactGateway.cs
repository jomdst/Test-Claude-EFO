using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Models.ContentHub;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContactRequestModel = EFO.LD.Core.Models.Contact.ContactRequestModel;

namespace EFO.LD.Gateways.Contact
{
    public interface IContactGateway
    {
        Dictionary<string, string> ContactHeaders();
        ContactResponseModel GetContactByCidAndEmail(ContactRequestModel request);
        GetWhitePapersResponseModel GetWhitePapers(ContentHubListRequestModel request);
        GetWhitePapersResponseModel GetWhitePaperTitleByCampaignId(ContentHubListRequestModel request);
        LandingPageListingModel GetLandingPageListing(LandingPageListingRequestModel request);
    }
}
