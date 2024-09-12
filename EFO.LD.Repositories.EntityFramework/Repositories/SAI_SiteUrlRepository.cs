using AutoMapper;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Utils;
using EFO.LD.Entites;
using EFO.LD.Repositories.Core;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class SAI_SiteUrlRepository : BaseRepository<DSGContext>, ISAI_SiteUrlRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public SAI_SiteUrlRepository(IContentHubSettings settings)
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

        public IEnumerable<SAI_SiteUrlDto> GetAllSiteUrls()
        {
            IEnumerable<SAI_SiteUrlDto> siteUrls = Enumerable.Empty<SAI_SiteUrlDto>();

            UseReaderDataContext(ctx =>
            {
                var foundSiteUrls = ctx.SAI_SiteUrl.AsNoTracking()
                                                   .Where(w => !w.IsDeleted)
                                                   .ToList();

                if (foundSiteUrls.Any())
                {
                    siteUrls = _mapper.Map<IEnumerable<SAI_SiteUrlDto>>(foundSiteUrls);
                }
            });

            return siteUrls;
        }

        public SAI_SiteUrlDto CreateUser(SAI_SiteUrlDto siteUrl)
        {
            long createdBy = siteUrl.CreatedBy == 0 ? 1 : siteUrl.CreatedBy;
            SAI_SiteUrlDto createdSiteUrl = null;

            var newSiteUrl = _mapper.Map<SAI_SiteUrl>(siteUrl);

            UseWriterDataContext(ctx =>
            {
                var foundSiteUrl = ctx.SAI_SiteUrl.AsNoTracking()
                                            .Where(w => w.SiteUrl.ToLower() == siteUrl.SiteUrl.ToLower() && !w.IsDeleted)
                                            .FirstOrDefault();

                // No existing site url
                if (foundSiteUrl == null)
                {
                    ctx.SAI_SiteUrl.Add(newSiteUrl);
                    newSiteUrl.FillCreated(createdBy);
                    newSiteUrl.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdSiteUrl = _mapper.Map<SAI_SiteUrlDto>(newSiteUrl);
                }
            });

            return createdSiteUrl;
        }

        public SAI_SiteUrlDto UpdateSiteUrl(SAI_SiteUrlDto siteUrl)
        {
            long createdBy = siteUrl.CreatedBy == 0 ? 1 : siteUrl.CreatedBy;
            SAI_SiteUrlDto updatedSiteUrl = null;

            UseWriterDataContext(ctx =>
            {
                var foundSiteUrl = ctx.SAI_SiteUrl.AsNoTracking()
                                                  .Where(w => w.SiteUrl.ToLower() == siteUrl.SiteUrl.ToLower() && !w.IsDeleted)
                                                  .FirstOrDefault();

                if (foundSiteUrl != null)
                {
                    foundSiteUrl.SiteUrl = siteUrl.SiteUrl;
                    foundSiteUrl.IsDeleted = siteUrl.IsDeleted;

                    ctx.SAI_SiteUrl.Update(foundSiteUrl);

                    foundSiteUrl.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    updatedSiteUrl = _mapper.Map<SAI_SiteUrlDto>(foundSiteUrl);
                }
            });

            return updatedSiteUrl;
        }
    }
}
