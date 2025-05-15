using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class AdestraList : BaseTracked
    {
        public int Page { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
        public int PageResult { get; set; }
        public int LastId { get; set; }
        public string JsonResult { get; set; }
    }
}
