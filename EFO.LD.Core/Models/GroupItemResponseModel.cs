using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class GroupModel : BaseTrackedModel
    {
        public string GroupName { get; set; }
        public bool IsActive { get; set; }
    }

    public class GroupItemResponseModel : BaseResponseModel<GroupItemResponseDataModel>
    {
        public GroupItemResponseModel()
        {
            Data = new GroupItemResponseDataModel();
        }

    }
    public class GroupItemResponseDataModel
    {
        public GroupModel Items { get; set; }
        public bool Success { get; set; } = true;
    }
}
