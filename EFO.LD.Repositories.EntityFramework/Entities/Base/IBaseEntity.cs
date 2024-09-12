using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities.Base
{
    public interface IBaseEntity
    {
        long Id { get; set; }
        bool IsDeleted { get; set; }
    }
}
