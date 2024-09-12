using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Base
{
    public class BaseListRequestModel
    {
        public BaseListRequestModel()
        {
            FilterCriteria = Enumerable.Empty<FilterCriteriaModel>();
            Pagination = PaginationModel.Default;
            Sort = Enumerable.Empty<SortColumnModel>();
        }

        public IEnumerable<FilterCriteriaModel> FilterCriteria { get; set; }
        public PaginationModel Pagination { get; set; }
        public IEnumerable<SortColumnModel> Sort { get; set; }
    }
}
