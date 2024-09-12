using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class Organization : BaseTracked
    {
        public string OrgName { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublic { get; set; }
    }
}
