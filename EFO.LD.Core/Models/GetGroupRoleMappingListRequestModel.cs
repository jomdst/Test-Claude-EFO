using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class GetGroupRoleMappingListRequestModel
    {
        public long GroupId { get; set; }
        public PaginationModel Pagination { get; set; }
    }
}
