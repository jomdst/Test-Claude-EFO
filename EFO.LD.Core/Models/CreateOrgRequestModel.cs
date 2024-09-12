using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreateOrgRequestModel
    {
        public string OrgName { get; set; }
        public long CreatedByUserId { get; set; }
        public bool IsPublic { get; set; }
    }
}
