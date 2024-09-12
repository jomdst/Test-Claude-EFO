using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class RoleItemResponseModel : BaseResponseModel<RoleItemResponseDataModel>
    {
        public RoleItemResponseModel()
        {
            Data = new RoleItemResponseDataModel();
        }
    }
    public class RoleItemResponseDataModel
    {
        public RoleModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class RoleListResponseModel : BaseResponseModel<RoleListResponseDataModel>
    {
        public RoleListResponseModel()
        {
            Data = new RoleListResponseDataModel();
        }
    }
    public class RoleListResponseDataModel
    {
        public IEnumerable<RoleModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }

    public class GetRolePermissionMappingListResponseModel : BaseResponseModel<GetRolePermissionMappingListResponseDataModel>
    {
        public GetRolePermissionMappingListResponseModel()
        {
            Data = new GetRolePermissionMappingListResponseDataModel();
        }
    }
    public class GetRolePermissionMappingListResponseDataModel
    {
        public IEnumerable<PermissionModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }
}
