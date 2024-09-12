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
    public interface IRolePermissionMappingRepository : IBaseRepository<DSGContext>
    {
        PaginatedResultDto<PermissionDto> GetRolePermissionMappingList(long roleId, PaginationDto paginationDto);
    }
}
