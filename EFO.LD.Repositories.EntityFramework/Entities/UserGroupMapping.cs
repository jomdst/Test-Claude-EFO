using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class UserGroupMapping : BaseEntity
    {
        public long GroupdId { get; set; }
        public long UserId { get; set; }
        public long OrgId { get; set; }
    }
}
