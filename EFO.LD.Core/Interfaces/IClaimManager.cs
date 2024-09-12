using EFO.LD.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IClaimManager
    {
        Dictionary<string, string> GenerateClaims(UserDto user, IEnumerable<PermissionDto> permissions);
    }
}
