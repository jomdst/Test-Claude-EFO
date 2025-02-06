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
    }
}
