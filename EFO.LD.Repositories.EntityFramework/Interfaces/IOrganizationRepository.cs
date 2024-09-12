using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IOrganizationRepository : IBaseRepository<DSGContext>
    {
        OrganizationDto GetOrgById(long orgId);
        OrganizationDto GetOrgByName(string orgName);
        OrganizationDto CreateOrg(OrganizationDto org);
        IEnumerable<OrganizationDto> GetOrgByUserId(long userId);
        IEnumerable<OrganizationDto> GetOrgByUserEmail(string email);
        OrganizationDto GetUserOrgByEmailAndOrgId(string email, long orgId);
    }
}
