using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class GroupRoleRequestModel
    {
        public long GroupRoleMappingId { get; set; }
        public long GroupId { get; set; }
        public long UserId { get; set; }
    }
}
