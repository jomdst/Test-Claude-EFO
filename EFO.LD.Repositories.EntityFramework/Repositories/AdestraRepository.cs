using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class AdestraRepository : BaseRepository<EFOContext>, IAdestraRepository
    {
        IMapper _mapper;
        private readonly EfoSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public AdestraRepository(EfoSettings settings)
        {
            this._settings = settings;
            this._connectionStringReader = CryptographyHelper.Decrypt(settings.AdestraConnectionStringReader, DatabaseConstants.ConnectionStringKey);
            this._connectionStringWriter = CryptographyHelper.Decrypt(settings.AdestraConnectionStringWriter, DatabaseConstants.ConnectionStringKey);
            _mapper = AutoMapperLoader.Load();
        }

        public override EFOContext CreateNewReadDataContext()
        {
            return new EFOContext(this._connectionStringReader, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public override EFOContext CreateNewWriteDataContext()
        {
            return new EFOContext(this._connectionStringWriter, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public AdestraConfigurationDto GetLatestConfiguration()
        {
            AdestraConfigurationDto response = null;

            UseReaderDataContext(ctx =>
            {
                var foundConfiguration = ctx.AdestraConfiguration.AsNoTracking()
                                            .Where(w => !w.IsDeleted)
                                            .OrderByDescending(ord => ord.Id)
                                            .FirstOrDefault();

                if (foundConfiguration != null)
                {
                    response = _mapper.Map<AdestraConfigurationDto>(foundConfiguration);
                }
            });

            return response;
        }

        public AdestraConfigurationDto GetConfigurationById(long configId)
        {
            AdestraConfigurationDto response = null;

            UseReaderDataContext(ctx =>
            {
                var foundConfiguration = ctx.AdestraConfiguration.AsNoTracking()
                                            .Where(w => !w.IsDeleted && w.Id == configId)
                                            .FirstOrDefault();

                if (foundConfiguration != null)
                {
                    response = _mapper.Map<AdestraConfigurationDto>(foundConfiguration);
                }
            });

            return response;
        }

        public AdestraConfigurationDto CreateConfiguration(AdestraConfigurationDto config)
        {
            long createdBy = config.CreatedBy == 0 ? 1 : config.CreatedBy;
            AdestraConfigurationDto createdConfig = null;

            var newConfig = _mapper.Map<AdestraConfiguration>(config);

            UseWriterDataContext(ctx =>
            {
                var foundConfig = ctx.AdestraConfiguration.AsNoTracking()
                                     .Where(w => w.Id == config.Id && !w.IsDeleted)
                                     .FirstOrDefault();

                if (foundConfig == null)
                {
                    ctx.AdestraConfiguration.Add(newConfig);
                    newConfig.FillCreated(createdBy);
                    newConfig.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdConfig = _mapper.Map<AdestraConfigurationDto>(newConfig);
                }
            });

            return createdConfig;
        }

        public AdestraConfigurationDto UpdateConfiguration(AdestraConfigurationDto config)
        {
            long createdBy = config.CreatedBy == 0 ? 1 : config.CreatedBy;
            AdestraConfigurationDto updatedConfig = null;

            UseWriterDataContext(ctx =>
            {
                var foundConfig = ctx.AdestraConfiguration
                                     .AsNoTracking()
                                     .Where(w => w.Id == config.Id && !w.IsDeleted)
                                     .FirstOrDefault();

                if (foundConfig != null)
                {
                    foundConfig.EventLastId = config.EventLastId == 0 ? foundConfig.EventLastId : config.EventLastId;
                    foundConfig.Take = config.Take == 0 ? foundConfig.Take : config.Take;
                    foundConfig.Skip = config.Skip == 0 ? foundConfig.Skip : config.Skip;
                    foundConfig.PageResult = config.PageResult == 0 ? foundConfig.PageResult : config.PageResult;
                    foundConfig.JsonResult = string.IsNullOrEmpty(config.JsonResult) ? foundConfig.JsonResult : config.JsonResult;
                    foundConfig.IsDeleted = config.IsDeleted;

                    foundConfig.FillUpdated(createdBy);

                    ctx.AdestraConfiguration.Update(foundConfig);

                    ctx.SaveChanges();

                    updatedConfig = _mapper.Map<AdestraConfigurationDto>(foundConfig);
                }
            });

            return updatedConfig;
        }

        public AdestraWorkspaceDto GetWorkspaceByWorkspaceId(long workspaceId)
        {
            AdestraWorkspaceDto response = null;

            UseReaderDataContext(ctx =>
            {
                var foundWorkspace = ctx.AdestraWorkspace
                                            .AsNoTracking()
                                            .Where(w => !w.IsDeleted && w.WorkspaceId == workspaceId)
                                            .FirstOrDefault();

                if (foundWorkspace != null)
                {
                    response = _mapper.Map<AdestraWorkspaceDto>(foundWorkspace);
                }
            });

            return response;
        }

        public IEnumerable<AdestraWorkspaceDto> GetAllWorkspace()
        {
            IEnumerable<AdestraWorkspaceDto> response = Enumerable.Empty<AdestraWorkspaceDto>();

            UseReaderDataContext(ctx =>
            {
                var foundWorkspace = ctx.AdestraWorkspace
                                            .AsNoTracking()
                                            .Where(w => !w.IsDeleted && w.IsActive.Value)
                                            .ToList();

                if (foundWorkspace != null && foundWorkspace.Any())
                {
                    response = _mapper.Map<IEnumerable<AdestraWorkspaceDto>>(foundWorkspace);
                }
            });

            return response;
        }

        public WPSettingDto GetLatestWPSetting()
        {
            WPSettingDto response = null;

            UseReaderDataContext(ctx =>
            {
                var foundWPSettings = ctx.WPSetting
                                         .AsNoTracking()
                                         .OrderByDescending(ord => ord.Id)
                                         .FirstOrDefault();

                if (foundWPSettings != null )
                {
                    response = _mapper.Map<WPSettingDto>(foundWPSettings);
                }
            });

            return response;
        }

        public WPSettingDto CreateNewWPSettings(WPSettingDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;
            WPSettingDto wpSetting = null;

            var newSetting = _mapper.Map<WPSetting>(dto);

            UseWriterDataContext(ctx =>
            {
                var foundSetting = ctx.WPSetting.AsNoTracking()
                                      .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                      .FirstOrDefault();

                if (foundSetting == null)
                {
                    ctx.WPSetting.Add(newSetting);
                    newSetting.FillCreated(createdBy);
                    newSetting.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    wpSetting = _mapper.Map<WPSettingDto>(newSetting);
                }
            });

            return wpSetting;
        }
    }
}
