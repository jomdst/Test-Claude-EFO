using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Models;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IProductRepository : IBaseRepository<DSGContext>
    {
        ProductDto GetProductById(long productId);
        ProductDto GetProductByName(string productName);
        ProductDto CreateProduct(ProductDto product);
        IEnumerable<ProductPermissionListModel> GetProductList(long productId);
        PaginatedResultDto<ProductDto> GetProductList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto);
    }
}
