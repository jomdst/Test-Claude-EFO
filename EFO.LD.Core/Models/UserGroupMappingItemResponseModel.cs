using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class UserGroupMappingModel : BaseModel
    {
        public long GroupdId { get; set; }
        public long UserId { get; set; }
        public long OrgId { get; set; }
    }

    public class UserGroupMappingItemResponseModel : BaseResponseModel<UserGroupMappingItemResponseDataModel>
    {
        public UserGroupMappingItemResponseModel()
        {
            Data = new UserGroupMappingItemResponseDataModel();
        }
    }
    public class UserGroupMappingItemResponseDataModel
    {
        public UserGroupMappingModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class UserGroupMappingListResponseModel : BaseResponseModel<UserGroupMappingListResponseDataModel>
    {
        public UserGroupMappingListResponseModel()
        {
            Data = new UserGroupMappingListResponseDataModel();
        }

    }
    public class UserGroupMappingListResponseDataModel
    {
        public IEnumerable<UserGroupMappingModel> Items { get; set; }
        public int Count { get; set; }
        public bool Success { get; set; } = true;
    }
}
