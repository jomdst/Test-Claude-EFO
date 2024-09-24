using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class RoleDto : BaseTrackedDto
    {
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }
}
