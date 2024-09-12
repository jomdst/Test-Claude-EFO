using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class ProductPermissionListResponseModel : BaseResponseModel<ProductPermissionListResponseDataModel>
    {
        public ProductPermissionListResponseModel()
        {
            Data = new ProductPermissionListResponseDataModel();
        }
    }
    public class ProductPermissionListResponseDataModel
    {
        public IEnumerable<ProductPermissionListModel> Items { get; set; }
        public int Count { get; set; }
        public bool Success { get; set; } = true;
    }
}
