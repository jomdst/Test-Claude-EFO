using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class AdestraConfigurationDto : BaseTrackedDto
    {
        public int PageSize { get; set; }
        public int PageResult { get; set; }
        public string JsonResult { get; set; }
    }
}
