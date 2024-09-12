using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto.Base
{
    public class PaginationDto
    {
        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IncludeTotal { get; set; }
    }
}
