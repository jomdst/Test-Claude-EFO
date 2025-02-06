using EFO.LD.Core.Models.Adestra;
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
    }
}
