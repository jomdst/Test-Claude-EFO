using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.ContentHubSites
{
    public class GetContentHubSitesResponseModel : BaseResponseModel<ListResponseData<SiteDto>>
    {
        public string LastPaginationToken { get; set; }
    }
}
