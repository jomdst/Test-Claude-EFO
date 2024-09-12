using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreateGroupRequestModel
    {
        public string GroupName { get; set; }
        public long CreatedByUserId { get; set; }
    }
}
