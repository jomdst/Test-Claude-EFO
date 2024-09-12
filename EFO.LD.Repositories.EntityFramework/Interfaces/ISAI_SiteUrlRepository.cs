using EFO.LD.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface ISAI_SiteUrlRepository
    {
        IEnumerable<SAI_SiteUrlDto> GetAllSiteUrls();
        SAI_SiteUrlDto CreateUser(SAI_SiteUrlDto siteUrl);
        SAI_SiteUrlDto UpdateSiteUrl(SAI_SiteUrlDto siteUrl);
    }
}
