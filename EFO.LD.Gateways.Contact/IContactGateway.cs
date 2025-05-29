using EFO.LD.Core.Models.Contact;
using ContactRequestModel = EFO.LD.Core.Models.Contact.ContactRequestModel;

namespace EFO.LD.Gateways.Contact
{
    public interface IContactGateway
    {
        Dictionary<string, string> ContactHeaders();
        ContactResponseModel GetContactByCidAndEmail(ContactRequestModel request);
    }
}
