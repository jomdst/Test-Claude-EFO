using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class PermissionListResponseModel : BaseResponseModel<PermissionListResponseDataModel>
    {
        public PermissionListResponseModel()
        {
            Data = new PermissionListResponseDataModel();
        }

    }
    public class PermissionListResponseDataModel
    {
        public IEnumerable<PermissionModel> Items { get; set; }
        public int Count { get; set; }
        public bool Success { get; set; } = true;
    }
}
