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
    public interface IGroupRepository : IBaseRepository<DSGContext>
    {
        GroupDto GetGroupById(long groupId);
        GroupDto GetGroupByName(string groupName);
        GroupDto CreateGroup(GroupDto group);
        IEnumerable<GroupDto> GetGroupByUserId(long userId);
        PaginatedResultDto<GroupDto> GetGroupList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto);
    }

}
