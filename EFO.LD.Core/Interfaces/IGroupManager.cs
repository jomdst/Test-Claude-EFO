using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IGroupManager
    {
        GroupItemResponseModel GetGroupById(long groupId);
        GroupItemResponseModel GetGroupByName(string groupName);
        GroupItemResponseModel CreateGroup(CreateGroupRequestModel request);
        GroupRoleMappingItemResponseModel GetGroupRoleMappingById(long id);
        GroupRoleMappingListResponseModel GetGroupRoleMappingListByGroupId(long groupId);
        GroupRoleMappingListResponseModel GetGroupRoleMappingListByUserId(long userId);
        GroupRoleMappingItemResponseModel CreateGroupRoleMapping(CreateGroupRoleMappingRequestModel request);
        GroupListResponseModel GetGroupList(GetGroupListRequestModel request);
        GetGroupRoleMappingListResponseModel GetGroupRoleMappingList(GetGroupRoleMappingListRequestModel request);
    }
}
