using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IRoleManager
    {
        RoleItemResponseModel GetRoleById(long roleId);
        RoleItemResponseModel GetRoleByName(string roleName);
        RoleItemResponseModel CreateRole(CreateRoleRequestModel request);
        RoleListResponseModel GetRoleList(GetRoleListRequestModel request);
        GetRolePermissionMappingListResponseModel GetRolePermissionMappingList(GetRolePermissionMappingListRequestModel request);
    }
}
