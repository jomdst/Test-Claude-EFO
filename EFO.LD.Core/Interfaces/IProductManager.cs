using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IProductManager
    {
        ProductItemResponseModel GetProductById(long productId);
        ProductItemResponseModel GetProductByName(string productName);
        ProductItemResponseModel CreateProduct(CreateProductRequestModel request);
        ProductPermissionListResponseModel GetProductList(long productId);
        ProductListResponseModel GetProductList(GetProductListRequestModel request);
    }
}
