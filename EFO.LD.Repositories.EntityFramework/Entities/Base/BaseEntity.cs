using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities.Base
{
    public abstract class BaseEntity : IBaseEntity
    {
        public long Id { get; set; }
        public bool IsDeleted { get; set; }
    }
}
