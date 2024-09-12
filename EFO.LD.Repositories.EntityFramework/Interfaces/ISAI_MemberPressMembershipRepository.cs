using EFO.LD.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface ISAI_MemberPressMembershipRepository
    {
        SAI_MemberPressMembershipDto GetMembership(long membershipId);
        SAI_MemberPressMembershipDto GetMembershipForBulkUpload();
        IEnumerable<SAI_MemberPressMembershipDto> GetAllMembership();
        SAI_MemberPressMembershipDto CreateMembership(SAI_MemberPressMembershipDto membership);
        SAI_MemberPressMembershipDto UpdateMembership(SAI_MemberPressMembershipDto membership);
    }
}
