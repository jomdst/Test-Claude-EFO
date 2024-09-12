using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IPermissionRepository : IBaseRepository<DSGContext>
    {
        PermissionDto GetPermissionById(long permissionId);
        PermissionDto GetPermissionByName(string permissionName);
        PermissionDto CreatePermission(PermissionDto perm);
        IEnumerable<PermissionDto> GetUserPermissionList(long userId);
    }
}
