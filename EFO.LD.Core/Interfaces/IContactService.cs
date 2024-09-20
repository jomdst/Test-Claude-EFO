using EFO.LD.Core.Models.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IContactService
    {
        ContactResponseModel GetContactByCidAndEmail(ContactRequestModel request);
    }
}
