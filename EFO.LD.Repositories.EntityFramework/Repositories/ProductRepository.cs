using AutoMapper;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Enums;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class ProductRepository : BaseRepository<DSGContext>, IProductRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public ProductRepository(IContentHubSettings settings)
        {
            this._settings = settings;
            this._connectionStringReader = CryptographyHelper.Decrypt(settings.ConnectionStringReader, DatabaseConstants.ConnectionStringKey);
            this._connectionStringWriter = CryptographyHelper.Decrypt(settings.ConnectionStringWriter, DatabaseConstants.ConnectionStringKey);
            _mapper = AutoMapperLoader.Load();
        }

        public override DSGContext CreateNewReadDataContext()
        {
            return new DSGContext(this._connectionStringReader, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public override DSGContext CreateNewWriteDataContext()
        {
            return new DSGContext(this._connectionStringWriter, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public ProductDto GetProductById(long productId)
        {
            ProductDto product = null;

            UseReaderDataContext(ctx =>
            {
                var foundProduct = ctx.Product.AsNoTracking()
                                      .Where(w => w.Id == productId && !w.IsDeleted)
                                      .FirstOrDefault();

                if (foundProduct != null)
                {
                    product = _mapper.Map<ProductDto>(foundProduct);
                }
            });

            return product;
        }

        public ProductDto GetProductByName(string productName)
        {
            ProductDto product = null;

            UseReaderDataContext(ctx =>
            {
                var foundProduct = ctx.Product.AsNoTracking()
                                      .Where(w => w.ProductName.ToLower() == productName.ToLower() && !w.IsDeleted)
                                      .FirstOrDefault();

                if (foundProduct != null)
                {
                    product = _mapper.Map<ProductDto>(foundProduct);
                }
            });

            return product;
        }

        public ProductDto CreateProduct(ProductDto product)
        {
            long createdBy = product.CreatedBy == 0 ? 1 : product.CreatedBy;
            ProductDto createdProduct = null;

            var newProduct = _mapper.Map<Product>(product);

            UseWriterDataContext(ctx =>
            {
                var foundProduct = ctx.Product.AsNoTracking()
                                 .Where(w => w.ProductName.ToLower() == product.ProductName.ToLower() && !w.IsDeleted)
                                 .FirstOrDefault();

                // No existing product
                if (foundProduct == null)
                {
                    ctx.Product.Add(newProduct);
                    newProduct.FillCreated(createdBy);
                    newProduct.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdProduct = _mapper.Map<ProductDto>(newProduct);
                }
            });

            return createdProduct;
        }

        public IEnumerable<ProductPermissionListModel> GetProductList(long productId)
        {
            IEnumerable<ProductPermissionListModel> productList = Enumerable.Empty<ProductPermissionListModel>();

            UseReaderDataContext(ctx =>
            {
                if (productId == 0)
                {
                    productList = (from prod in ctx.Product
                                                    .AsNoTracking()

                                   let perm = ctx.Permission
                                                  .AsNoTracking()
                                                  .Where(w => w.ProductId == prod.Id && w.IsActive && !w.IsDeleted)
                                                  .Select(s => _mapper.Map<PermissionDto>(s))
                                                  .ToList()

                                   where
                                   prod.IsActive && !prod.IsDeleted
                                   select new ProductPermissionListModel()
                                   {
                                       ProductId = prod.Id,
                                       ProductName = prod.ProductName,
                                       IsActive = prod.IsActive,
                                       IsDeleted = prod.IsDeleted,
                                       Permissions = _mapper.Map<IEnumerable<PermissionModel>>(perm)
                                   }).ToList();
                }
                else
                {
                    productList = (from prod in ctx.Product
                                                   .AsNoTracking()

                                   let perm = ctx.Permission
                                                  .AsNoTracking()
                                                  .Where(w => w.ProductId == prod.Id && w.IsActive && !w.IsDeleted)
                                                  .Select(s => _mapper.Map<PermissionDto>(s))
                                                  .ToList()

                                   where
                                   prod.Id == productId &&
                                   prod.IsActive && !prod.IsDeleted
                                   select new ProductPermissionListModel()
                                   {
                                       ProductId = prod.Id,
                                       ProductName = prod.ProductName,
                                       IsActive = prod.IsActive,
                                       IsDeleted = prod.IsDeleted,
                                       Permissions = _mapper.Map<IEnumerable<PermissionModel>>(perm)
                                   }).ToList();
                }

            });

            return productList;
        }

        public PaginatedResultDto<ProductDto> GetProductList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto)
        {
            var searchGroups = new List<ProductDto>();
            var sortedGroups = new List<ProductDto>();
            var response = new PaginatedResultDto<ProductDto>();

            UseReaderDataContext(ctx =>
            {
                var foundProducts = ctx.Product.AsNoTracking();

                // For Search Feature
                var getSearchFilter = criteriaDto.Where(w => w.Type != nameof(FilterTypeEnum.Array)).Count();

                if (getSearchFilter > 0)
                {
                    searchGroups = ApplySearchGroup(ctx, foundProducts, criteriaDto).ToList();
                }
                if (sortColumnDto.Count() > 0)
                {

                    if (getSearchFilter > 0)
                    {
                        // Sort the search users results
                        sortedGroups = searchGroups.MultipleSort<ProductDto>(SortFieldEnum.Product, sortColumnDto.ToList()).ToList();
                    }
                    else
                    {
                        // Sort the default found users results
                        var groups = foundProducts.Select(g => _mapper.Map<ProductDto>(g)).ToList();

                        sortedGroups = groups.MultipleSort<ProductDto>(SortFieldEnum.Product, sortColumnDto.ToList()).ToList();
                    }

                    response = sortedGroups.AsQueryable().PageQuery(paginationDto);
                }
                else
                {
                    response = foundProducts.PageQuery(paginationDto).Select(g => _mapper.Map<ProductDto>(g));
                }
            });

            return response;
        }

        private IQueryable<ProductDto> ApplySearchGroup(DSGContext ctx, IQueryable<Product> filteredGroups, IEnumerable<FilterCriteriaDto> criteriaDto)
        {

            var searchResult = new List<ProductDto>();
            searchResult.AddRange(_mapper.Map<IEnumerable<ProductDto>>(filteredGroups));

            foreach (var criteriaItem in criteriaDto)
            {
                // For EnumValues
                var searchEnumValue = new List<string>();

                if (criteriaItem.EnumValue.Count() > 0)
                {
                    foreach (var enumVal in criteriaItem.EnumValue)
                    {
                        searchEnumValue.Add(enumVal.Text.ToLower());
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(criteriaItem.Value))
                    {
                        criteriaItem.Value = criteriaItem.Value.ToLower();
                    }
                }

                switch (criteriaItem.FieldCode)
                {
                    case ProductFields.Id:
                        {
                            searchResult = searchResult.Where(w => w.Id.ToString().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case ProductFields.ProductName:
                        {
                            searchResult = searchResult.Where(w =>
                                                                (w.ProductName != null &&
                                                                w.ProductName.ToLower().Contains(criteriaItem.Value))).ToList();
                            break;
                        }
                    case ProductFields.IsActive:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsActive.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case ProductFields.IsDeleted:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsDeleted.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case ProductFields.CreatedOn:
                        {
                            searchResult = searchResult.Where(w => w.CreatedOn != null && w.CreatedOn >= criteriaItem.DateFrom.Value && w.CreatedOn <= criteriaItem.DateTo.Value).ToList();
                            break;
                        }
                    case ProductFields.UpdatedOn:
                        {
                            searchResult = searchResult = searchResult.Where(w => w.UpdatedOn != null && w.UpdatedOn >= criteriaItem.DateFrom.Value && w.UpdatedOn <= criteriaItem.DateTo.Value).ToList();
                            break;
                        }

                }
            }

            return searchResult.AsQueryable();
        }
    }
}
