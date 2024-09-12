using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{

    public class PermissionItemResponseModel : BaseResponseModel<PermissionItemResponseDataModel>
    {
        public PermissionItemResponseModel()
        {
            Data = new PermissionItemResponseDataModel();
        }

    }
    public class PermissionItemResponseDataModel
    {
        public PermissionModel Items { get; set; }
        public bool Success { get; set; } = true;
    }
}
