using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface IContactsManager
    {
        ContactRespoonseModel CreateContact(ContactRequestModel contactModel);
        ContactsModel GetContact(ContactRequestModel contactRequestModel);
    }
}
