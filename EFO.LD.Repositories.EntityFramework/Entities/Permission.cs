using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class Permission : BaseTracked
    {
        public string PermissionName { get; set; }
        public long ProductId { get; set; }
        public bool IsActive { get; set; }
    }
}
