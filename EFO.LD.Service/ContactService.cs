using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Gateways.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class ContactService : IContactService
    {
        private readonly IContactGateway _contactGateway;
        public ContactService(IContactGateway contactGateway)
        {
            _contactGateway = contactGateway;
        }

        public ContactResponseModel GetContactByCidAndEmail(ContactRequestModel request)
        {
            ContactResponseModel response = null;

            var contact = _contactGateway.GetContactByCidAndEmail(request);

            if (contact != null) 
            {
                response = contact;
            }

            return response;
        }
    }
}
