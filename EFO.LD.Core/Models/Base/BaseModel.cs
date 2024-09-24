using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Base
{
    public class BaseModel
    {
        public long Id { get; set; }
        public bool IsDeleted { get; set; }
    }
}
