using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraEventSearchRequestModel
    {
        public IEnumerable<string> SearchTypes { get; set; }
        public int Pagination { get; set; }
        public int PageSize { get; set; }
    }

    public class AdestraEventStreamRequestModel
    {
        public IEnumerable<string> SearchTypes { get; set; }
        public int EventLastId { get; set; }
        public int PageSize { get; set; }
    }
}
