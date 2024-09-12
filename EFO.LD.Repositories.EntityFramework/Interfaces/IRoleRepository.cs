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
    public interface IRoleRepository : IBaseRepository<DSGContext>
    {
        RoleDto GetRoleById(long roleId);
        RoleDto GetRoleByName(string roleName);
        RoleDto CreateRole(RoleDto role);
        PaginatedResultDto<RoleDto> GetRoleList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto);
    }
}
