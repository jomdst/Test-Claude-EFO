using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using AutoMapper;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.DynamoDB.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static EFO.LD.Repositories.DynamoDB.Constants.ContentHubDBConstants;

namespace EFO.LD.Repositories.DynamoDB
{
    public class ContentHubRepository : IContentHubRepository
    {
        protected AmazonDynamoDBClient _amazonDynamoDBClient;
        protected readonly IContentHubSettings _settings;
        private readonly string _tableName = string.Empty;
        private readonly DynamoDBContext _dynamoDBContext;
        private readonly DynamoDBOperationConfig _dbConfig;
        protected Lazy<Table> _dbTable;

        private readonly IMapper _mapper;

        // TODO : get this from auth
        private string _tenantID = "1";

        public ContentHubRepository(IContentHubSettings settings)
        {
            _settings = settings;

            var region = RegionEndpoint.GetBySystemName(_settings.AWSRegion);

#if DEBUGX
            //_amazonDynamoDBClient = new AmazonDynamoDBClient("", "", region);
#else
            if (!string.IsNullOrWhiteSpace(_settings.AccessKey) && !string.IsNullOrWhiteSpace(_settings.SecretKey))
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(_settings.AccessKey, _settings.SecretKey, region);
            }
            else
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(region);
            }
#endif

            _tableName = _settings.ContentHubTableName;
            _dynamoDBContext = new DynamoDBContext(_amazonDynamoDBClient);
            _dbConfig = new DynamoDBOperationConfig() { OverrideTableName = _tableName, ConsistentRead = true };

            _dbTable = new Lazy<Table>(InitializeTable);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<CampaignDto, CampaignEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<WhitePaperDto, WhitePaperEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<LandingPageDto, LandingPageEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<SiteDto, SiteEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<CampaignInfoDto, CampaignEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<CompanyDto, CompanyEntity>(MemberList.None).ReverseMap();

                cfg.CreateMap<PaginatedResultModel<CampaignDto>, PaginatedResultModel<CampaignEntity>>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<WhitePaperDto>, PaginatedResultModel<WhitePaperDto>>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<LandingPageDto>, PaginatedResultModel<LandingPageEntity>>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<SiteDto>, PaginatedResultModel<SiteEntity>>(MemberList.None).ReverseMap();
            });

            _mapper = new Mapper(config);
        }

        private Table InitializeTable()
        {
            var cfg = new TableConfig(_tableName);
            return Table.LoadTable(_amazonDynamoDBClient, cfg);
        }

        private Table Table
        {
            get
            {
                return _dbTable.Value;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<CampaignDto>> CreateOrUpdateCampaign(CampaignDto dto)
        {
            var entity = _mapper.Map<CampaignEntity>(dto);
            var currentEntity = _mapper.Map<CampaignEntity>(await GetCampaign(entity.CampaignId));

            if (currentEntity != null)
            {
                currentEntity.CampaignName = entity.CampaignName;
                currentEntity.CompanyId = entity.CompanyId;
                currentEntity.CompanyName = entity.CompanyName;
                currentEntity.Status = entity.Status;
                currentEntity.EndDate = entity.EndDate;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<CampaignDto>
                    {
                        Data = _mapper.Map<CampaignDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.UpdatedBy = entity.UpdatedBy;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                var newEntity = new CampaignEntity
                {
                    PK = currentEntity.PK,
                    SK = $"V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    CampaignId = currentEntity.CampaignId,
                    CampaignName = currentEntity.CampaignName,
                    CompanyId = currentEntity.CompanyId,
                    CompanyName = currentEntity.CompanyName,
                    Status = currentEntity.Status,
                    EndDate = currentEntity.EndDate,
                    GSI1PK = currentEntity.GSI1PK,
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow,
                    UpdatedBy = currentEntity.UpdatedBy
                    
                };

                newEntity.Checksum = GenerateChecksum(newEntity);

                await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.ContentHub.CAMPAIGN_UPDATED_COUNT);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.Version = 0;
                entity.CurrentVersion = 0;
                entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#CAMPAIGN";
                entity.Type = ContentHubEntityTypes.Campaign;
                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;

                entity.CurrentVersion = 1;
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                entity.Version = 1;
                entity.SK = $"V#{entity.Version}";
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.ContentHub.CAMPAIGN_CREATED_COUNT);
            }

            return new BaseChangeTrackedResponseModel<CampaignDto>
            {
                Data = _mapper.Map<CampaignDto>(await GetCampaign(entity.CampaignId)),
                HasChanges = true
            };
        }

        public async Task<CampaignDto> GetCampaign(int campaignId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<CampaignEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<CampaignDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<CampaignDto>> GetCampaigns(BaseListRequestModel request)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGN";
                var sk = $"V#0";

                var filter = new QueryFilter(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, pk);
                filter.AddCondition(ContentHubDBKeys.SK, QueryOperator.Equal, sk);

                return _mapper.Map<PaginatedResultModel<CampaignDto>>(await GetPaginatedResult<CampaignEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, ContentHubDBIndexes.GSI1));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<WhitePaperDto>> CreateOrUpdateWhitePaper(WhitePaperDto dto)
        {
            var entity = _mapper.Map<WhitePaperEntity>(dto);
            var currentEntity = _mapper.Map<WhitePaperEntity>(await GetWhitePaper(entity.CampaignId, entity.WhitePaperId));

            if (currentEntity != null)
            {
                currentEntity.Headline = entity.Headline;
                currentEntity.Synopsis = entity.Synopsis;
                currentEntity.Description = entity.Description;
                currentEntity.LocaleId = entity.LocaleId;
                currentEntity.FileId = entity.FileId;
                currentEntity.FileName = entity.FileName;
                currentEntity.FileExtension = entity.FileExtension;
                currentEntity.FileMineType = entity.FileMineType;
                currentEntity.Companies = entity.Companies;
                currentEntity.Categories = entity.Categories;
                currentEntity.Tags = entity.Tags;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<WhitePaperDto>
                    {
                        Data = _mapper.Map<WhitePaperDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                var newEntity = new WhitePaperEntity
                {
                    PK = currentEntity.PK,
                    SK = $"WHITEPAPERID#{entity.WhitePaperId}#V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    CampaignId = currentEntity.CampaignId,
                    WhitePaperId = currentEntity.WhitePaperId,
                    Headline = currentEntity.Headline,
                    Synopsis = currentEntity.Synopsis,
                    Description = currentEntity.Description,
                    LocaleId = currentEntity.LocaleId,
                    FileId = currentEntity.FileId,
                    FileName = currentEntity.FileName,
                    FileExtension = currentEntity.FileExtension,
                    FileMineType = currentEntity.FileMineType,
                    Companies = currentEntity.Companies,
                    Categories = currentEntity.Categories,
                    Tags = currentEntity.Tags,
                    GSI1PK = currentEntity.GSI1PK,
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow
                };

                newEntity.Checksum = GenerateChecksum(newEntity);

                await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_UPDATED_COUNT);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.Version = 0;
                entity.CurrentVersion = 0;
                entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#WHITEPAPER#CAMPAIGNID#{entity.CampaignId}";
                entity.Type = ContentHubEntityTypes.WhitePaper;
                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;

                entity.CurrentVersion = 1;
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                entity.Version = 1;
                entity.SK = $"V#{entity.Version}";
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_CREATED_COUNT);
            }

            return new BaseChangeTrackedResponseModel<WhitePaperDto>
            {
                Data = _mapper.Map<WhitePaperDto>(await GetWhitePaper(entity.CampaignId, entity.WhitePaperId)),
                HasChanges = true
            };
        }

        public async Task<WhitePaperDto> GetWhitePaper(int campaignId, int whitePaperId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}#WHITEPAPERID#{whitePaperId}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<WhitePaperEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<WhitePaperDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<WhitePaperDto>> GetWhitePapers(ContentHubListRequestModel request)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#WHITEPAPER#CAMPAIGNID#{request.CampaignId}";
                var sk = $"V#0";

                var filter = new QueryFilter(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, pk);
                filter.AddCondition(ContentHubDBKeys.SK, QueryOperator.Equal, sk);

                return _mapper.Map<PaginatedResultModel<WhitePaperDto>>(await GetPaginatedResult<WhitePaperEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, ContentHubDBIndexes.GSI1));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<LandingPageDto>> CreateOrUpdateLandingPage(LandingPageDto dto)
        {
            var entity = _mapper.Map<LandingPageEntity>(dto);
            var currentEntity = _mapper.Map<LandingPageEntity>(await GetLandingPage(entity.CampaignId, entity.WhitePaperId, entity.LandingPageId));

            if (currentEntity != null)
            {
                currentEntity.Title = entity.Title;
                currentEntity.FormInfo = entity.FormInfo;
                currentEntity.LandingPageUrl = entity.LandingPageUrl;
                currentEntity.Slug = entity.Slug;
                currentEntity.CampaignLinkId = entity.CampaignLinkId;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<LandingPageDto>
                    {
                        Data = _mapper.Map<LandingPageDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                var newEntity = new LandingPageEntity
                {
                    PK = currentEntity.PK,
                    SK = $"V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    CampaignId = currentEntity.CampaignId,
                    WhitePaperId = currentEntity.WhitePaperId,
                    LandingPageId = currentEntity.LandingPageId,
                    Title = currentEntity.Title,
                    FormInfo = currentEntity.FormInfo,
                    LandingPageUrl = currentEntity.LandingPageUrl,
                    Slug = currentEntity.Slug,
                    CampaignLinkId = currentEntity.CampaignLinkId,
                    GSI1PK = currentEntity.GSI1PK,
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow
                };

                newEntity.Checksum = GenerateChecksum(newEntity);

                await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_UPDATED_COUNT);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.Version = 0;
                entity.CurrentVersion = 0;
                entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}#LANDINGPAGEID#{entity.LandingPageId}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#LANDINGPAGE#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}";
                entity.Type = ContentHubEntityTypes.LandingPage;
                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;

                entity.CurrentVersion = 1;
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                entity.Version = 1;
                entity.SK = $"V#{entity.Version}";
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_CREATED_COUNT);
            }

            return new BaseChangeTrackedResponseModel<LandingPageDto>
            {
                Data = _mapper.Map<LandingPageDto>(await GetLandingPage(entity.CampaignId, entity.WhitePaperId, entity.LandingPageId)),
                HasChanges = true
            };
        }

        public async Task<LandingPageDto> GetLandingPage(int campaignId, int whitePaperId, int landingPageId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}#WHITEPAPERID#{whitePaperId}#LANDINGPAGEID#{landingPageId}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<LandingPageEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<LandingPageDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<LandingPageDto>> GetLandingPages(ContentHubListRequestModel request)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#LANDINGPAGE#CAMPAIGNID#{request.CampaignId}#WHITEPAPERID#{request.WhitePaperId}";
                var sk = $"V#0";

                var filter = new QueryFilter(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, pk);
                filter.AddCondition(ContentHubDBKeys.SK, QueryOperator.Equal, sk);

                return _mapper.Map<PaginatedResultModel<LandingPageDto>>(await GetPaginatedResult<LandingPageEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, ContentHubDBIndexes.GSI1));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<SiteDto>> CreateOrUpdateSite(SiteDto dto)
        {
            var entity = _mapper.Map<SiteEntity>(dto);
            var currentEntity = _mapper.Map<SiteEntity>(await GetSite(entity.SiteId));

            if (currentEntity != null)
            {
                currentEntity.SiteName = entity.SiteName;
                currentEntity.BaseApiUrl = entity.BaseApiUrl;
                currentEntity.Username = entity.Username;
                currentEntity.Password = entity.Password;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<SiteDto>
                    {
                        Data = _mapper.Map<SiteDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                var newEntity = new SiteEntity
                {
                    PK = currentEntity.PK,
                    SK = $"V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    SiteName = currentEntity.SiteName,
                    BaseApiUrl = currentEntity.BaseApiUrl,
                    Username = currentEntity.Username,
                    Password = currentEntity.Password,
                    GSI1PK = currentEntity.GSI1PK,
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow
                };

                newEntity.Checksum = GenerateChecksum(newEntity);

                await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_UPDATED_COUNT);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.Version = 0;
                entity.CurrentVersion = 0;
                entity.PK = $"TENANTID#{_tenantID}#SITEID#{entity.SiteId}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#SITE";
                entity.Type = ContentHubEntityTypes.Site;
                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;

                entity.CurrentVersion = 1;
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                entity.Version = 1;
                entity.SK = $"V#{entity.Version}";
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_CREATED_COUNT);
            }

            return new BaseChangeTrackedResponseModel<SiteDto>
            {
                Data = _mapper.Map<SiteDto>(await GetSite(entity.SiteId)),
                HasChanges = true
            };
        }

        public async Task<SiteDto> GetSite(int siteId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#SITEID#{siteId}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<SiteEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<SiteDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<SiteDto>> GetSites(BaseListRequestModel request)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#SITE";
                var sk = $"V#0";

                var filter = new QueryFilter(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, pk);
                filter.AddCondition(ContentHubDBKeys.SK, QueryOperator.Equal, sk);

                return _mapper.Map<PaginatedResultModel<SiteDto>>(await GetPaginatedResult<SiteEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, ContentHubDBIndexes.GSI1));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        private async Task<PaginatedResultModel<T>> GetPaginatedResult<T>(string lastPaginationToken, int pageSize, QueryFilter filter, string indexName = null)
        {
            try
            {
                List<T> itemList = new List<T>();

                string paginationToken = string.IsNullOrEmpty(lastPaginationToken) ? "{}" : lastPaginationToken;

                //Get record count
                var resultItem = Table.Query(new QueryOperationConfig
                {
                    BackwardSearch = true,
                    IndexName = indexName,
                    Filter = filter,
                    Select = SelectValues.Count
                });

                var totalCount = resultItem.Count;
                int limit = pageSize;

                //Pagination
                do
                {
                    var result = Table.Query(new QueryOperationConfig
                    {
                        PaginationToken = paginationToken,
                        Limit = limit,
                        BackwardSearch = true,
                        IndexName = indexName,
                        Filter = filter,
                        Select = SelectValues.AllAttributes
                    });

                    var items = await result.GetNextSetAsync();
                    paginationToken = result.PaginationToken;

                    var results = _dynamoDBContext.FromDocuments<T>(items);

                    //page size to return
                    itemList.AddRange(results);

                    if (itemList.Count < pageSize && !string.Equals(paginationToken, "{}", StringComparison.Ordinal))
                    {
                        //get discrepancy to be added on page size to return
                        limit = pageSize - itemList.Count;
                    }
                    else
                    {
                        //page size to return == page size parameter
                        if (itemList.Count == pageSize) break;
                    }
                }
                while (!string.Equals(paginationToken, "{}", StringComparison.Ordinal));


                //return PaginatedResult
                return new PaginatedResultModel<T>()
                {
                    Items = itemList,
                    TotalCount = totalCount,
                    LastPaginationToken = paginationToken
                };
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        private string GenerateChecksum<T>(T obj)
        {
            return CheckSumHelper.GenerateCheckSum(obj);
        }

        public async Task<CampaignInfoDto> GetCampaignInfoByCampaignId(int campaignId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<CampaignEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<CampaignInfoDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<CompanyDto>> CreateCompany(CompanyDto dto)
        {
            var entity = _mapper.Map<CompanyEntity>(dto);
            //var currentEntity = _mapper.Map<CompanyEntity>(await GetCompany(entity.SiteId, entity.CompanyId));

            //if (currentEntity != null)
            //{
            //    currentEntity.SiteId = entity.SiteId;
            //    currentEntity.CompanyId = entity.CompanyId;
            //    currentEntity.CmsId = entity.CmsId;
            //    currentEntity.CompanyName = entity.CompanyName;
            //    currentEntity.CompanyEmail = entity.CompanyEmail;
            //    currentEntity.CompanyWebsite = entity.CompanyWebsite;
            //    currentEntity.CompanyDescription = entity.CompanyDescription;
            //    currentEntity.ParentId = entity.ParentId;

            //    if (currentEntity.Checksum == GenerateChecksum(currentEntity))
            //    {
            //        return new BaseChangeTrackedResponseModel<CompanyDto>
            //        {
            //            Data = _mapper.Map<CompanyDto>(currentEntity),
            //            HasChanges = false
            //        };
            //    }

            //    int increment = 1;
            //    int newVersion = currentEntity.CurrentVersion += increment;

            //    currentEntity.CurrentVersion = newVersion;
            //    currentEntity.UpdatedOn = DateTime.UtcNow;
            //    currentEntity.Checksum = GenerateChecksum(currentEntity);

            //    await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

            //    var newEntity = new CompanyEntity
            //    {
            //        PK = currentEntity.PK,
            //        SK = $"V#{newVersion}",
            //        Type = currentEntity.Type,
            //        Id = currentEntity.Id,
            //        TenantId = currentEntity.TenantId,
            //        SiteId = currentEntity.SiteId,
            //        CompanyId = currentEntity.CompanyId,
            //        CmsId = currentEntity.CmsId,
            //        CompanyName = currentEntity.CompanyName,
            //        CompanyEmail = currentEntity.CompanyEmail,
            //        CompanyWebsite = currentEntity.CompanyWebsite,
            //        CompanyDescription = currentEntity.CompanyDescription,
            //        ParentId = currentEntity.ParentId,
            //        GSI1PK = currentEntity.GSI1PK,
            //        Version = newVersion,
            //        CurrentVersion = newVersion,
            //        CreatedOn = DateTime.UtcNow,
            //        UpdatedOn = DateTime.UtcNow
            //    };

            //    newEntity.Checksum = GenerateChecksum(newEntity);

            //    await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);

            //    //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_UPDATED_COUNT);
            //}
            //else
            //{
            //    entity.TenantId = _tenantID;
            //    entity.Id = Guid.NewGuid().ToString("N");
            //    entity.Version = 0;
            //    entity.CurrentVersion = 0;
            //    entity.PK = $"TENANTID#{_tenantID}#SITEID#{entity.SiteId}#COMPANYID#{entity.CompanyId}";
            //    entity.SK = $"V#{entity.Version}";
            //    entity.GSI1PK = $"TENANTID#{_tenantID}#SITEID#{entity.SiteId}";
            //    entity.Type = ContentHubEntityTypes.Company;
            //    entity.CreatedOn = DateTime.UtcNow;
            //    entity.UpdatedOn = DateTime.UtcNow;

            //    entity.CurrentVersion = 1;
            //    entity.Checksum = GenerateChecksum(entity);
            //    await _dynamoDBContext.SaveAsync(entity, _dbConfig);

            //    entity.Version = 1;
            //    entity.SK = $"V#{entity.Version}";
            //    entity.Checksum = GenerateChecksum(entity);
            //    await _dynamoDBContext.SaveAsync(entity, _dbConfig);

            //    //MetricUtils.RecordCounter(MetricConstants.OffPace.OFFPACE_CREATED_COUNT);
            //}

            // NOTE: https://stackoverflow.com/questions/51434050/how-can-i-get-dynamodbcontext-to-throw-an-exception-on-save-if-an-item-hash-key

            entity.TenantId = _tenantID;
            entity.Id = Guid.NewGuid().ToString("N");
            entity.Version = null; // set to null to save only one version only
            entity.CurrentVersion = 0;
            entity.PK = $"TENANTID#{_tenantID}#SITEID#{entity.SiteId}#COMPANYID#{entity.CompanyId}";
            entity.SK = $"V#{(entity.Version.HasValue ? entity.Version.Value : 0)}";
            entity.GSI1PK = $"TENANTID#{_tenantID}#SITEID#{entity.SiteId}";
            entity.Type = ContentHubEntityTypes.Company;
            entity.CreatedOn = DateTime.UtcNow;
            entity.UpdatedOn = DateTime.UtcNow;
            entity.Checksum = GenerateChecksum(entity);

            await _dynamoDBContext.SaveAsync(entity, new DynamoDBOperationConfig() 
            { 
                OverrideTableName = _tableName, 
                ConsistentRead = true, 
                SkipVersionCheck = false 
            });

            return new BaseChangeTrackedResponseModel<CompanyDto>
            {
                Data = _mapper.Map<CompanyDto>(await GetCompany(entity.SiteId, entity.CompanyId)),
                HasChanges = true
            };
        }

        public async Task<BaseChangeTrackedResponseModel<CompanyDto>> UpdateCompany(CompanyDto dto)
        {
            var entity = _mapper.Map<CompanyEntity>(dto);
            var currentEntity = _mapper.Map<CompanyEntity>(await GetCompany(entity.SiteId, entity.CompanyId));

            if (currentEntity != null)
            {
                currentEntity.SiteId = entity.SiteId;
                currentEntity.CompanyId = entity.CompanyId;
                currentEntity.CmsId = entity.CmsId;
                currentEntity.CompanyName = entity.CompanyName;
                currentEntity.CompanyEmail = entity.CompanyEmail;
                currentEntity.CompanyWebsite = entity.CompanyWebsite;
                currentEntity.CompanyDescription = entity.CompanyDescription;
                currentEntity.ParentId = entity.ParentId;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<CompanyDto>
                    {
                        Data = _mapper.Map<CompanyDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);
            }

            return new BaseChangeTrackedResponseModel<CompanyDto>
            {
                Data = _mapper.Map<CompanyDto>(await GetCompany(entity.SiteId, entity.CompanyId)),
                HasChanges = true
            };
        }

        public async Task<CompanyDto> GetCompany(int siteId, int companyId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#SITEID#{siteId}#COMPANYID#{companyId}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<CompanyEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<CompanyDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }
    }
}
