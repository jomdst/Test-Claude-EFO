using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreatePermissionRequestModel
    {
        public string PermissionName { get; set; }
        public long CreatedByUserId { get; set; }
        public long? ProductId { get; set; }
    }
}
