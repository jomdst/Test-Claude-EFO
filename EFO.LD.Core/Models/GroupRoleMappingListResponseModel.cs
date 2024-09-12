using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class RoleModel : BaseTrackedModel
    {
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }

    public class GroupRoleMappingModel : BaseModel
    {
        public long UserGroupMappingId { get; set; }
        public long RoleId { get; set; }
    }

    public class GroupRoleMappingListResponseModel : BaseResponseModel<GroupRoleMappingListResponseDataModel>
    {
        public GroupRoleMappingListResponseModel()
        {
            Data = new GroupRoleMappingListResponseDataModel();
        }

    }
    public class GroupRoleMappingListResponseDataModel
    {
        public IEnumerable<GroupRoleMappingModel> Items { get; set; }
        public int Count { get; set; }
        public bool Success { get; set; } = true;
    }

    public class GroupRoleMappingItemResponseModel : BaseResponseModel<GroupRoleMappingItemResponseDataModel>
    {
        public GroupRoleMappingItemResponseModel()
        {
            Data = new GroupRoleMappingItemResponseDataModel();
        }
    }
    public class GroupRoleMappingItemResponseDataModel
    {
        public GroupRoleMappingModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class GetGroupRoleMappingListResponseModel : BaseResponseModel<GetGroupRoleMappingListDataModel>
    {
        public GetGroupRoleMappingListResponseModel()
        {
            Data = new GetGroupRoleMappingListDataModel();
        }
    }
    public class GetGroupRoleMappingListDataModel
    {
        public IEnumerable<RoleModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }
}
