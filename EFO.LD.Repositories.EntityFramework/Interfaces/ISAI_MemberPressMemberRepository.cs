using EFO.LD.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface ISAI_MemberPressMemberRepository
    {
        SAI_MemberPressMemberDto GetMember(long memberId);
        SAI_MemberPressMemberDto GetMemberByEmail(string email);
        SAI_MemberPressMemberDto CreateMember(SAI_MemberPressMemberDto member);
        SAI_MemberPressMemberDto UpdateMember(SAI_MemberPressMemberDto member);
    }
}
