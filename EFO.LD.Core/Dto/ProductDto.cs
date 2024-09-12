using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class ProductDto : BaseTrackedDto
    {
        public string ProductName { get; set; }
        public bool IsActive { get; set; }
    }
}
