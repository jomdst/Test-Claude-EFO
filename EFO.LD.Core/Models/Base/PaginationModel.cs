using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Base
{
    public class PaginationModel
    {
        public bool IncludeTotal { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public string LastPaginationToken { get; set; }
        public bool IsEmpty()
        {
            return Skip == 0 && Take == 0;
        }

        public static PaginationModel Default
        {
            get
            {
                return new PaginationModel()
                {
                    IncludeTotal = true,
                    Skip = 0,
                    Take = 25
                };
            }
        }
    }
}
