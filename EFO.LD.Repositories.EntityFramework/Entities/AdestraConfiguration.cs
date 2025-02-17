using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class AdestraConfiguration : BaseTracked
    {
        public int PageSize { get; set; }
        public int PageResult { get; set; }
        public string JsonResult { get; set; }
    }
}
