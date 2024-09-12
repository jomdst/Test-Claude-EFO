using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class PermissionRequestModel
    {
        public long PermissionId { get; set; }
        public long UserId { get; set; }
        public string PermissionName { get; set; }
    }
}
