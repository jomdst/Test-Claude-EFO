using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class SAI_ProductRepository : BaseRepository<DSGContext>, ISAI_ProductRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public SAI_ProductRepository(IContentHubSettings settings)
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

        public SAI_ProductDto GetProductByProductId(string productId)
        {
            SAI_ProductDto product = null;

            UseReaderDataContext(ctx =>
            {
                product = ctx.SAI_Product.AsNoTracking()
                                         .Where(w => w.StripeProductId == productId && !w.IsDeleted)
                                         .Select(s => _mapper.Map<SAI_ProductDto>(s))
                                         .FirstOrDefault();

            });

            return product;
        }

        public IEnumerable<SAI_ProductDto> GetAllProducts()
        {
            IEnumerable<SAI_ProductDto> products = Enumerable.Empty<SAI_ProductDto>();

            UseReaderDataContext(ctx =>
            {
                var foundProducts = ctx.SAI_Product.AsNoTracking()
                                                   .Where(w => !w.IsDeleted)
                                                   .ToList();

                if (foundProducts.Any())
                {
                    products = _mapper.Map<IEnumerable<SAI_ProductDto>>(foundProducts);
                }
            });

            return products;
        }

        public SAI_ProductDto CreateProduct(SAI_ProductDto product)
        {
            long createdBy = product.CreatedBy == 0 ? 1 : product.CreatedBy;
            SAI_ProductDto createdProduct = null;

            var newProduct = _mapper.Map<SAI_Product>(product);

            UseWriterDataContext(ctx =>
            {
                var foundProductl = ctx.SAI_Product
                                       .AsNoTracking()
                                       .Where(w => w.StripeProductId.ToLower() == product.StripeProductId.ToLower() && !w.IsDeleted)
                                       .FirstOrDefault();

                // No existing product
                if (foundProductl == null)
                {
                    ctx.SAI_Product.Add(newProduct);
                    newProduct.FillCreated(createdBy);
                    newProduct.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdProduct = _mapper.Map<SAI_ProductDto>(newProduct);
                }
            });

            return createdProduct;
        }

        public SAI_ProductDto UpdateProduct(SAI_ProductDto product)
        {
            long createdBy = product.CreatedBy == 0 ? 1 : product.CreatedBy;
            SAI_ProductDto updatedProduct = null;

            UseWriterDataContext(ctx =>
            {
                var foundProduct = ctx.SAI_Product.AsNoTracking()
                                                  .Where(w => w.StripeProductName.ToLower() == product.StripeProductName.ToLower() && !w.IsDeleted)
                                                  .FirstOrDefault();

                if (foundProduct != null)
                {
                    foundProduct.StripeProductName = product.StripeProductName;
                    foundProduct.StripeProductDescription = product.StripeProductDescription;
                    foundProduct.IsDeleted = product.IsDeleted;

                    ctx.SAI_Product.Update(foundProduct);

                    foundProduct.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    updatedProduct = _mapper.Map<SAI_ProductDto>(foundProduct);
                }
            });

            return updatedProduct;
        }
    }
}
