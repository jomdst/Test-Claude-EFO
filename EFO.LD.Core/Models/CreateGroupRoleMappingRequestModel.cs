using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreateGroupRoleMappingRequestModel
    {
        public long UserGroupMappingId { get; set; }
        public long RoleId { get; set; }
    }
}
