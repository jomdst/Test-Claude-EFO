using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IOrganizationManager
    {
        OrgItemResponseModel GetOrgById(long orgId);
        OrgItemResponseModel GetOrgByName(string orgName);
        OrgItemResponseModel CreateOrg(CreateOrgRequestModel request);
    }
}
