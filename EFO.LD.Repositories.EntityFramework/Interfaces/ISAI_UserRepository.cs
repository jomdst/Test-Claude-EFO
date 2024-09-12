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
    public interface ISAI_UserRepository : IBaseRepository<DSGContext>
    {
        SAI_UserDto GetUserByEmail(string email);
        SAI_UserDto CreateUser(SAI_UserDto user);
        SAI_UserDto UpdateUser(SAI_UserDto user);
    }
}
