using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class ProductModel : BaseTrackedModel
    {
        public string ProductName { get; set; }
        public bool IsActive { get; set; }
    }

    public class ProductItemResponseModel : BaseResponseModel<ProductItemResponseDataModel>
    {
        public ProductItemResponseModel()
        {
            Data = new ProductItemResponseDataModel();
        }
    }
    public class ProductItemResponseDataModel
    {
        public ProductModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class ProductListResponseModel : BaseResponseModel<ProductListResponseDataModel>
    {
        public ProductListResponseModel()
        {
            Data = new ProductListResponseDataModel();
        }
    }
    public class ProductListResponseDataModel
    {
        public IEnumerable<ProductModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }
}
