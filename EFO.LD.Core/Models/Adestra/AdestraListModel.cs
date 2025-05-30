using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraListModel : BaseTrackedModel
    {
        public int Page { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
        public int LastId { get; set; }
        public int PageResult { get; set; }
        public string JsonResult { get; set; }
    }
}
