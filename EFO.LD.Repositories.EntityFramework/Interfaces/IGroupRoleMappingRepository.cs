using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IGroupRoleMappingRepository : IBaseRepository<DSGContext>
    {
        GroupRoleMappingDto GetGroupRoleMappingById(long id);
        IEnumerable<GroupRoleMappingDto> GetGroupRoleMappingListByGroupId(long groupId);
        IEnumerable<GroupRoleMappingDto> GetGroupRoleMappingListByUserId(long userId);
        GroupRoleMappingDto CreateGroupRoleMapping(GroupRoleMappingDto groupRoleMapping);
        GroupRoleMappingDto GetGroupRoleMappingByUserMappingAndRoleId(long ugmId, long roleId);
        PaginatedResultDto<RoleDto> GetGroupRoleMappingList(long groupId, PaginationDto paginationDto);
    }
}
