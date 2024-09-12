using EFO.LD.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ISAI_ProductRepository
    {
        SAI_ProductDto GetProductByProductId(string productId);
        IEnumerable<SAI_ProductDto> GetAllProducts();
        SAI_ProductDto CreateProduct(SAI_ProductDto product);
        SAI_ProductDto UpdateProduct(SAI_ProductDto product);
    }
}
