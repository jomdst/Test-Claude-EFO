using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreateRoleRequestModel
    {
        public string RoleName { get; set; }
        public long CreatedByUserId { get; set; }
    }
}
