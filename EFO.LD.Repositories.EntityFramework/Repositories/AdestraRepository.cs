using System.Collections.Generic;
using System.Data;
using System.Linq;
using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using Microsoft.EntityFrameworkCore;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public partial class AdestraRepository : BaseRepository<EFOContext>, IAdestraRepository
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

        public AdestraWorkspaceDto GetWorkspaceByWorkspaceId(int workspaceId)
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

        #region Adestra Lists

        public AdestraListDto AddAdestraList(AdestraListDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            AdestraListDto response = null;

            var newList = _mapper.Map<AdestraList>(dto);
            newList.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundList = ctx.AdestraList
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundList == null)
                {
                    ctx.AdestraList.Add(newList);
                    newList.FillCreated(createdBy);
                    newList.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraListDto>(newList);
                }
            });

            return response;
        }

        public AdestraListDto GetLatestAdestraList()
        {
            AdestraListDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraList
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderByDescending(ord => ord.Id)
                              .Select(s => _mapper.Map<AdestraListDto>(s))
                              .FirstOrDefault();
            });

            return response;
        }

        #endregion

        #region Adestra Leads List Header

        public AdestraLeadsListHeaderDto AddLeadsListHeader(AdestraLeadsListHeaderDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            AdestraLeadsListHeaderDto response = null;

            var newLeadsList = _mapper.Map<AdestraLeadsListHeader>(dto);
            newLeadsList.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundLeadsList = ctx.AdestraLeadsListHeader
                                        .AsNoTracking()
                                        .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                        .FirstOrDefault();

                if (foundLeadsList == null)
                {
                    ctx.AdestraLeadsListHeader.Add(newLeadsList);
                    newLeadsList.FillCreated(createdBy);
                    newLeadsList.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraLeadsListHeaderDto>(newLeadsList);
                }
            });

            return response;
        }

        public PaginatedResultDto<AdestraLeadsListHeaderDto> GetAllLeadsListHeader(PaginationDto dto)
        {
            var response = new PaginatedResultDto<AdestraLeadsListHeaderDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListHeader
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(dto)
                              .Select(s => _mapper.Map<AdestraLeadsListHeaderDto>(s));


            });

            return response;
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderByWorkspaceIdAndCampaignId(int workspaceId, int campaignId)
        {
            AdestraLeadsListHeaderDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListHeader
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted && w.WorkspaceId == workspaceId && w.CampaignId == campaignId)
                              .Select(s => _mapper.Map<AdestraLeadsListHeaderDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderForReprocessLeads(int ListId, int workspaceId, int campaignId, string ListName)
        {
            AdestraLeadsListHeaderDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListHeader
                              .AsNoTracking()
                              .Where(w => 
                                    !w.IsDeleted &&
                                     w.ListId == ListId &&
                                     w.WorkspaceId == workspaceId && 
                                     w.CampaignId == campaignId &&
                                     w.ListName.ToLower() == ListName.ToLower())
                              .Select(s => _mapper.Map<AdestraLeadsListHeaderDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderById(long id)
        {
            AdestraLeadsListHeaderDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListHeader
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted && w.Id == id)
                              .Select(s => _mapper.Map<AdestraLeadsListHeaderDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderByListId(int listId)
        {
            AdestraLeadsListHeaderDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListHeader
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted && w.ListId == listId)
                              .Select(s => _mapper.Map<AdestraLeadsListHeaderDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraLeadsListHeaderDto UpdateLeadsListHeader(AdestraLeadsListHeaderDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;
            AdestraLeadsListHeaderDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundList = ctx.AdestraLeadsListHeader
                                   .AsNoTracking()
                                   .Where(w => w.ListId == dto.ListId && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundList != null)
                {
                    foundList.ListName = dto.ListName;
                    foundList.ListDescription = dto.ListDescription;
                    foundList.ListCount = dto.ListCount;
                    foundList.ListType = dto.ListType;
                    foundList.CampaignId = dto.CampaignId;
                    foundList.WorkspaceId = dto.WorkspaceId;
                    foundList.ExpiryPeriod = dto.ExpiryPeriod;
                    foundList.OwnerUserId = dto.OwnerUserId;
                    foundList.TableId = dto.TableId;
                    foundList.IsDeleted = dto.IsDeleted;

                    foundList.FillUpdated(createdBy);

                    ctx.AdestraLeadsListHeader.Update(foundList);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraLeadsListHeaderDto>(foundList);
                }
            });

            return response;
        }

        public AdestraLeadsListHeaderDto GetLatestLeadsListHeader()
        {
            AdestraLeadsListHeaderDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListHeader
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderByDescending(ord => ord.Id)
                              .Select(s => _mapper.Map<AdestraLeadsListHeaderDto>(s))
                              .FirstOrDefault();
            });

            return response;
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderByWorkspaceIdAndCampaignIdAndListId(int workspaceId, int campaignId, int listId)
        {
            AdestraLeadsListHeaderDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListHeader
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted && w.WorkspaceId == workspaceId && w.CampaignId == campaignId && w.ListId == listId)
                              .Select(s => _mapper.Map<AdestraLeadsListHeaderDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        #endregion

        #region Adestra Leads List Items

        public AdestraLeadsListItemDto GetLeadsListItem(long id)
        {
            AdestraLeadsListItemDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListItem
                              .AsNoTracking()
                              .Where(w => w.Id == id)
                              .Select(s => _mapper.Map<AdestraLeadsListItemDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraLeadsListItemDto GetLeadsListItem(int listId, int workspaceId, int campaignId, string email)
        {
            AdestraLeadsListItemDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListItem
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted && w.ListId == listId && w.WorkspaceId == workspaceId && w.CampaignId == campaignId && w.Email.ToLower() == email.ToLower())
                              .Select(s => _mapper.Map<AdestraLeadsListItemDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraLeadsListItemDto GetLeadsListItem(int listId, int workspaceId, int campaignId, int contactId)
        {
            AdestraLeadsListItemDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListItem
                              .AsNoTracking()
                              .Where(w => 
                                    !w.IsDeleted && 
                                     w.ListId == listId && 
                                     w.WorkspaceId == workspaceId && 
                                     w.CampaignId == campaignId && 
                                     w.ContactId == contactId)
                              .Select(s => _mapper.Map<AdestraLeadsListItemDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraLeadsListItemDto AddLeadsListItem(AdestraLeadsListItemDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            AdestraLeadsListItemDto response = null;

            var newItem = _mapper.Map<AdestraLeadsListItem>(dto);
            newItem.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundItem = ctx.AdestraLeadsListItem
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundItem == null)
                {
                    ctx.AdestraLeadsListItem.Add(newItem);
                    newItem.FillCreated(createdBy);
                    newItem.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraLeadsListItemDto>(newItem);
                }
            });

            return response;
        }

        public PaginatedResultDto<AdestraLeadsListItemDto> GetAllLeadsListItems(PaginationDto dto)
        {
            var response = new PaginatedResultDto<AdestraLeadsListItemDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListItem
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(dto)
                              .Select(s => _mapper.Map<AdestraLeadsListItemDto>(s));


            });

            return response;
        }

        public AdestraLeadsListItemDto UpdateLeadsListItem(AdestraLeadsListItemDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;
            AdestraLeadsListItemDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundLead = ctx.AdestraLeadsListItem
                                   .AsNoTracking()
                                   .Where(w => 
                                          w.ListId == dto.ListId && 
                                          w.WorkspaceId == dto.WorkspaceId && 
                                          w.CampaignId == dto.CampaignId && 
                                          w.Email.ToLower() == dto.Email.ToLower() && 
                                          !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundLead != null)
                {
                    foundLead.LeadsListHeaderId = dto.LeadsListHeaderId;
                    foundLead.ListId = dto.ListId;
                    foundLead.ContactId = dto.ContactId;
                    foundLead.FirstName = dto.FirstName;
                    foundLead.FirstName = dto.FirstName;
                    foundLead.CampaignId = dto.CampaignId;
                    foundLead.WorkspaceId = dto.WorkspaceId;
                    foundLead.LaunchId = dto.LaunchId;
                    foundLead.IsDeleted = dto.IsDeleted;

                    foundLead.FillUpdated(createdBy);

                    ctx.AdestraLeadsListItem.Update(foundLead);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraLeadsListItemDto>(foundLead);
                }
            });

            return response;
        }

        public int GetLeadsListItemCount(int listId, int workspaceId)
        {
            int response = 0;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraLeadsListItem
                              .AsNoTracking()
                              .Where(w =>
                                    !w.IsDeleted &&
                                     w.ListId == listId &&
                                     w.WorkspaceId == workspaceId)
                              .Count();

            });

            return response;
        }

        #endregion

        #region Leads List Crawler

        public LeadsListCrawlerDto AddLeadsListCrawler(LeadsListCrawlerDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            LeadsListCrawlerDto response = null;

            var newCrawler = _mapper.Map<LeadsListCrawler>(dto);
            newCrawler.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundCrawler = ctx.LeadsListCrawler
                                      .AsNoTracking()
                                      .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                      .FirstOrDefault();

                if (foundCrawler == null)
                {
                    ctx.LeadsListCrawler.Add(newCrawler);
                    newCrawler.FillCreated(createdBy);
                    newCrawler.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<LeadsListCrawlerDto>(newCrawler);
                }
            });

            return response;
        }

        public LeadsListCrawlerDto GetLatestLeadsListCrawler()
        {
            LeadsListCrawlerDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.LeadsListCrawler
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderByDescending(ord => ord.Id)
                              .Select(s => _mapper.Map<LeadsListCrawlerDto>(s))
                              .FirstOrDefault();
            });

            return response;
        }

        #endregion
    }
}
