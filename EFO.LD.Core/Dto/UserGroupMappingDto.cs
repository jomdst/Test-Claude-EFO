using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class UserGroupMappingDto : BaseDto
    {
        public long GroupdId { get; set; }
        public long UserId { get; set; }
        public long OrgId { get; set; }
    }
}
