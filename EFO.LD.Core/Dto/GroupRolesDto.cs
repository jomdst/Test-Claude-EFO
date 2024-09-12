using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class GroupRolesDto
    {
        public Int64 GroupId { get; set; }
        public string GroupName { get; set; }
        public Int64 UserGroupId { get; set; }
        public IEnumerable<Int64> RoleIds { get; set; }
        public IEnumerable<RoleDto> Roles { get; set; }
    }
}
