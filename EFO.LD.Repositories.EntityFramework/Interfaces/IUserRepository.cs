using EFO.LD.Entites;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    
namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IUserRepository : IBaseRepository<DSGContext>
    {
        UserDto GetUserById(long userId);
        UserDto GetUserByEmail(string email);
        UserDto CreateUser(UserDto user);
        UserDto UpdateUser(UserDto user);
        PaginatedResultDto<UserDto> GetUserList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto);
    }
}
