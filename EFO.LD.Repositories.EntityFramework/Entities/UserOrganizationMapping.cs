using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class UserOrganizationMapping : BaseEntity
    {
        public long UserId { get; set; }
        public long OrgId { get; set; }
    }
}
