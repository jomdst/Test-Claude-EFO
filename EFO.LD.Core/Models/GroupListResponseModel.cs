using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{

    public class GroupListResponseModel : BaseResponseModel<GroupListResponseDataModel>
    {
        public GroupListResponseModel()
        {
            Data = new GroupListResponseDataModel();
        }
    }
    public class GroupListResponseDataModel
    {
        public IEnumerable<GroupModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }
}
