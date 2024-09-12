using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IPermissionManager
    {
        PermissionItemResponseModel GetPermissionById(long permissionId);
        PermissionItemResponseModel GetPermissionByName(string permissionName);
        PermissionItemResponseModel CreatePermission(CreatePermissionRequestModel request);
        PermissionListResponseModel GetUserPermissionList(long userId);
    }
}
