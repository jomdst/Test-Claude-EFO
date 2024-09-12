using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IUserGroupMappingRepository : IBaseRepository<DSGContext>
    {
        UserGroupMappingDto GetUserGroupMappingById(long id);
        IEnumerable<UserGroupMappingDto> GetUserListUserGroupMappingByUserId(long userId);
        UserGroupMappingDto CreateUserGroupMapping(UserGroupMappingDto userGroupMapping);
        UserGroupMappingDto GetUserGroupMappingByUserAndGroupId(long userId, long groupId);
        IEnumerable<GroupRolesDto> GetGroupRolesByUserId(long userId);
    }
}
