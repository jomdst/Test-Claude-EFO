using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LeadsListCrawlerModel : BaseTrackedModel
    {
        public long LastId { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
        public int PageResult { get; set; }
        public string JsonResult { get; set; }
    }
}
