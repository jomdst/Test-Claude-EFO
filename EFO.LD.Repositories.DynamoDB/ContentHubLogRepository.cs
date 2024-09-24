using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using AutoMapper;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.DynamoDB.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static EFO.LD.Repositories.DynamoDB.Constants.ContentHubDBConstants;

namespace EFO.LD.Repositories.DynamoDB
{
    public class ContentHubLogRepository : IContentHubLogRepository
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

        public ContentHubLogRepository(IContentHubSettings settings)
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

            _tableName = _settings.ContentHubLogTableName;
            _dynamoDBContext = new DynamoDBContext(_amazonDynamoDBClient);
            _dbConfig = new DynamoDBOperationConfig() { OverrideTableName = _tableName, ConsistentRead = true };

            _dbTable = new Lazy<Table>(InitializeTable);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<CampaignSyncLogDto, CampaignSyncLogEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<WhitePaperSyncLogDto, WhitePaperSyncLogEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<WhitePaperSyncLogSummaryDto, WhitePaperSyncLogSummaryEntity>(MemberList.None).ReverseMap();

                cfg.CreateMap<PaginatedResultModel<CampaignSyncLogDto>, PaginatedResultModel<CampaignSyncLogEntity>>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<WhitePaperSyncLogDto>, PaginatedResultModel<WhitePaperSyncLogEntity>>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<WhitePaperSyncLogSummaryDto>, PaginatedResultModel<WhitePaperSyncLogSummaryEntity>>(MemberList.None).ReverseMap();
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

        public async Task<CampaignSyncLogDto> CreateOrUpdateCampaignSyncLog(CampaignSyncLogDto dto)
        {
            var entity = _mapper.Map<CampaignSyncLogEntity>(dto);
            var currentEntity = _mapper.Map<CampaignSyncLogEntity>(await GetCampaignSyncLog(entity.CampaignId, entity.SiteId, entity.BatchId));

            if (currentEntity != null)
            {
                currentEntity.CampaignName = entity.CampaignName;
                currentEntity.CompanyId = entity.CompanyId;
                currentEntity.CompanyName = entity.CompanyName;

                // Get campaign stats (synced and failed)
                GetCampaignSyncLogStats(currentEntity);

                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.UpdatedBy = entity.UpdatedBy;

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.ContentHub.CAMPAIGN_UPDATED_COUNT);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#SITEID#{entity.SiteId}#BATCHID#{entity.BatchId}";
                entity.SK = $"{DateTime.UtcNow:s}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#CAMPAIGN";
                entity.GSI2PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}";
                entity.GSI2SK = $"{DateTime.UtcNow:s}";
                entity.Type = ContentHubEntityTypes.CampaignSyncLog;
                entity.Status = (int)ContentHubCampaignSyncLogStatus.Started;

                // Get campaign stats (synced and failed)
                GetCampaignSyncLogStats(entity);

                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;               

                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.ContentHub.CAMPAIGN_CREATED_COUNT);
            }

            return _mapper.Map<CampaignSyncLogDto>(await GetCampaignSyncLog(entity.CampaignId, entity.SiteId, entity.BatchId));
        }

        public async Task<CampaignSyncLogDto> GetCampaignSyncLog(int campaignId, int siteId, string batchId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}#SITEID#{siteId}#BATCHID#{batchId}";

                var query = _dynamoDBContext.QueryAsync<CampaignSyncLogEntity>(pk,
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<CampaignSyncLogDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<CampaignSyncLogDto>> GetCampaignSyncLogs(ContentHubListRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string indexName = null;

                if (request.CampaignId > 0)
                {
                    string pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{request.CampaignId}";
                    filter.AddCondition(ContentHubDBKeys.GSI2PK, QueryOperator.Equal, pk);
                    indexName = ContentHubDBIndexes.GSI2;
                }
                else
                {
                    string pk = $"TENANTID#{_tenantID}#CAMPAIGN";
                    filter.AddCondition(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, pk);
                    indexName = ContentHubDBIndexes.GSI1;

                }

                ApplyFilter(filter, request.FilterCriteria);

                return _mapper.Map<PaginatedResultModel<CampaignSyncLogDto>>(await GetPaginatedResult<CampaignSyncLogEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, indexName));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<WhitePaperSyncLogDto> CreateWhitePaperSyncLog(WhitePaperSyncLogDto dto)
        {
            var entity = _mapper.Map<WhitePaperSyncLogEntity>(dto);

            entity.TenantId = _tenantID;
            entity.Id = Guid.NewGuid().ToString("N");
            entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}#LANDINGPAGEID#{entity.LandingPageId}";
            entity.SK = $"{DateTime.UtcNow:s}";
            entity.GSI1PK = $"TENANTID#{_tenantID}#WHITEPAPER";
            entity.GSI2PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#SITEID#{entity.SiteId}#BATCHID#{entity.BatchId}";
            entity.GSI2SK = $"{DateTime.UtcNow:s}";
            entity.GSI3PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}#LANDINGPAGEID#{entity.LandingPageId}#BATCHID#{entity.BatchId}";
            entity.Type = ContentHubEntityTypes.WhitePaperSyncLog;
            entity.CreatedOn = DateTime.UtcNow;
           
            await _dynamoDBContext.SaveAsync(entity, _dbConfig);

            return _mapper.Map<WhitePaperSyncLogDto>(entity);
        }

        public async Task<WhitePaperSyncLogDto> GetWhitePaperSyncLog(int campaignId, int whitePaperId, int landingPageId, bool getLatest = true)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}#WHITEPAPERID#{whitePaperId}#LANDINGPAGEID#{landingPageId}";

                var query = _dynamoDBContext.QueryAsync<WhitePaperSyncLogEntity>(pk,
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName, BackwardQuery = getLatest });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<WhitePaperSyncLogDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<WhitePaperSyncLogDto>> GetWhitePaperSyncLogs(ContentHubListRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string indexName = null;

                if (request.CampaignId > 0 && request.WhitePaperId > 0 && request.LandingPageId > 0 && request.SiteId > 0)
                {
                    var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{request.CampaignId}#WHITEPAPERID#{request.WhitePaperId}#LANDINGPAGEID#{request.LandingPageId}";
                    filter.AddCondition(ContentHubDBKeys.PK, QueryOperator.Equal, pk);
                    filter.AddCondition(ContentHubDBKeys.SiteId, QueryOperator.Equal, request.SiteId);
                }
                else
                {
                    var pk = $"TENANTID#{_tenantID}#WHITEPAPER";
                    filter.AddCondition(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, pk);
                    indexName = ContentHubDBIndexes.GSI1;
                }

                ApplyFilter(filter, request.FilterCriteria);

                return _mapper.Map<PaginatedResultModel<WhitePaperSyncLogDto>>(await GetPaginatedResult<WhitePaperSyncLogEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, indexName));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        private async Task<PaginatedResultModel<WhitePaperSyncLogDto>> GetWhitePaperSyncLogsByCampaign(ContentHubListRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{request.CampaignId}#SITEID#{request.SiteId}#BATCHID#{request.BatchId}";
                filter.AddCondition(ContentHubDBKeys.GSI2PK, QueryOperator.Equal, pk);

                ApplyFilter(filter, request.FilterCriteria);

                return _mapper.Map<PaginatedResultModel<WhitePaperSyncLogDto>>(await GetPaginatedResult<WhitePaperSyncLogEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, ContentHubDBIndexes.GSI2));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        private async Task<PaginatedResultModel<WhitePaperSyncLogDto>> GetWhitePaperSyncLogsByLandingPageAndBatch(ContentHubListRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{request.CampaignId}#WHITEPAPERID#{request.WhitePaperId}#LANDINGPAGEID#{request.LandingPageId}#BATCHID#{request.BatchId}";
                filter.AddCondition(ContentHubDBKeys.GSI3PK, QueryOperator.Equal, pk);
                ApplyFilter(filter, request.FilterCriteria);
                return _mapper.Map<PaginatedResultModel<WhitePaperSyncLogDto>>(await GetPaginatedResult<WhitePaperSyncLogEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, ContentHubDBIndexes.GSI3));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<WhitePaperSyncLogSummaryDto> CreateOrUpdateWhitePaperSyncLogSummary(WhitePaperSyncLogSummaryDto dto)
        {
            var entity = _mapper.Map<WhitePaperSyncLogSummaryEntity>(dto);
            var currentEntity = _mapper.Map<WhitePaperSyncLogSummaryEntity>(await GetWhitePaperSyncLogSummary(entity.CampaignId, entity.WhitePaperId, entity.LandingPageId, entity.BatchId));

            if (currentEntity != null)
            {
                currentEntity.CampaignName = entity.CampaignName;
                currentEntity.CompanyId = entity.CompanyId;
                currentEntity.CompanyName = entity.CompanyName;
                currentEntity.WhitePaperLinksJson = entity.WhitePaperLinksJson;
                currentEntity.UpdatedBy = entity.UpdatedBy;

                // Get campaign stats (synced and failed)
                GetWhitePaperSyncLogSummaryStats(currentEntity);

                currentEntity.UpdatedOn = DateTime.UtcNow;

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.ContentHub.CAMPAIGN_UPDATED_COUNT);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}#LANDINGPAGEID#{entity.LandingPageId}#BATCHID#{entity.BatchId}";
                entity.SK = $"{DateTime.UtcNow:s}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}#LANDINGPAGEID#{entity.LandingPageId}";
                entity.GSI2PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}";
                entity.GSI2SK = $"{DateTime.UtcNow:s}";
                entity.GSI3PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}";
                entity.GSI4PK = $"TENANTID#{_tenantID}#COMPANYID#{entity.CompanyId}";
                entity.Type = ContentHubEntityTypes.WhitePaperSyncLogSummary;
                entity.Status = (int)ContentHubWhitePaperSyncLogStatus.InProgress;

                // Get campaign stats (synced and failed)
                GetWhitePaperSyncLogSummaryStats(entity);

                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;

                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                //MetricUtils.RecordCounter(MetricConstants.ContentHub.CAMPAIGN_CREATED_COUNT);
            }

            return _mapper.Map<WhitePaperSyncLogSummaryDto>(await GetWhitePaperSyncLogSummary(entity.CampaignId, entity.WhitePaperId, entity.LandingPageId, entity.BatchId));
        }

        public async Task<WhitePaperSyncLogSummaryDto> GetWhitePaperSyncLogSummary(int campaignId, int whitePaperId, int landingPageId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}#WHITEPAPERID#{whitePaperId}#LANDINGPAGEID#{landingPageId}";

                var query = _dynamoDBContext.QueryAsync<WhitePaperSyncLogSummaryEntity>(pk,
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName, IndexName = ContentHubDBIndexes.GSI1, BackwardQuery = true });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<WhitePaperSyncLogSummaryDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<WhitePaperSyncLogSummaryDto> GetWhitePaperSyncLogSummary(int campaignId, int whitePaperId, int landingPageId, string batchId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}#WHITEPAPERID#{whitePaperId}#LANDINGPAGEID#{landingPageId}#BATCHID#{batchId}";

                var query = _dynamoDBContext.QueryAsync<WhitePaperSyncLogSummaryEntity>(pk,
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<WhitePaperSyncLogSummaryDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<WhitePaperSyncLogSummaryDto>> GetWhitePaperSyncLogSummaries(ContentHubListRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string indexName = null;

                if (request.LandingPageId > 0)
                {
                    string pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{request.CampaignId}#WHITEPAPERID#{request.WhitePaperId}#LANDINGPAGEID#{request.LandingPageId}";
                    filter.AddCondition(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, pk);
                    indexName = ContentHubDBIndexes.GSI1;
                }
                else if (request.CampaignId > 0 && request.WhitePaperId > 0)
                {
                    string pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{request.CampaignId}#WHITEPAPERID#{request.WhitePaperId}";
                    filter.AddCondition(ContentHubDBKeys.GSI2PK, QueryOperator.Equal, pk);
                    indexName = ContentHubDBIndexes.GSI2;
                }
                else if (request.CampaignId > 0)
                {
                    string pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{request.CampaignId}";
                    filter.AddCondition(ContentHubDBKeys.GSI3PK, QueryOperator.Equal, pk);
                    indexName = ContentHubDBIndexes.GSI3;

                    if (request.WhitePaperIds != null && request.WhitePaperIds.Count > 0)
                    {
                        var values = new List<AttributeValue>();

                        request.WhitePaperIds.ForEach(x => values.Add(new AttributeValue { N = x.ToString() }));

                        filter.AddCondition(ContentHubDBKeys.WhitePaperId, ScanOperator.In, values);
                    }
                }
                else if (request.CompanyId > 0)
                {
                    string pk = $"TENANTID#{_tenantID}#COMPANYID#{request.CompanyId}";
                    filter.AddCondition(ContentHubDBKeys.GSI4PK, QueryOperator.Equal, pk);
                    indexName = ContentHubDBIndexes.GSI4;

                    if (request.CampaignIds != null && request.CampaignIds.Count > 0)
                    {
                        var values = new List<AttributeValue>();

                        request.CampaignIds.ForEach(x => values.Add(new AttributeValue { N = x.ToString() }));

                        filter.AddCondition(ContentHubDBKeys.CampaignId, ScanOperator.In, values);
                    }

                    if (request.WhitePaperIds != null && request.WhitePaperIds.Count > 0)
                    {
                        var values = new List<AttributeValue>();

                        request.WhitePaperIds.ForEach(x => values.Add(new AttributeValue { N = x.ToString() }));

                        filter.AddCondition(ContentHubDBKeys.WhitePaperId, ScanOperator.In, values);
                    }
                }

                if (request.StatusIds != null && request.StatusIds.Count > 0)
                {
                    var values = new List<AttributeValue>();

                    request.StatusIds.ForEach(x => values.Add(new AttributeValue { N = x.ToString() }));

                    filter.AddCondition(ContentHubDBKeys.Status, ScanOperator.In, values);
                }

                ApplyFilter(filter, request.FilterCriteria);

                return _mapper.Map<PaginatedResultModel<WhitePaperSyncLogSummaryDto>>(await GetPaginatedResult<WhitePaperSyncLogSummaryEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, indexName));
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

        private QueryFilter ApplyFilter(QueryFilter queryFilter, IEnumerable<FilterCriteriaModel> filterCriteria)
        {
            foreach (var filter in filterCriteria)
            {
                var keyAttributeName = ContentHubDBKeys.GetFieldName(filter.FieldCode);
                var queryOperator = ((FilterOperatorEnum)int.Parse(filter.Operator)).ToQueryOperator();

                if (!string.IsNullOrEmpty(keyAttributeName) && queryOperator.HasValue)
                {
                    switch (keyAttributeName)
                    {
                        //int fields
                        case ContentHubDBKeys.SiteId:
                        case ContentHubDBKeys.CompanyId:
                        case ContentHubDBKeys.CampaignId:
                        case ContentHubDBKeys.WhitePaperId:
                        case ContentHubDBKeys.LandingPageId:
                        case ContentHubDBKeys.IsSuccessful:
                            queryFilter.AddCondition(keyAttributeName, queryOperator.Value, Convert.ToInt32(filter.Value));
                            break;

                        //datetime fields
                        case ContentHubDBKeys.ExecutionDate:
                        case ContentHubDBKeys.CreatedOn:
                        case ContentHubDBKeys.UpdatedOn:
                            queryFilter.AddCondition(keyAttributeName, queryOperator.Value, Convert.ToDateTime(filter.Value));
                            break;

                        //case ContentHubDBKeys.BatchId:
                        //case ContentHubDBKeys.PK:
                        //case ContentHubDBKeys.SK:
                        //case ContentHubDBKeys.Type:
                        //case ContentHubDBKeys.TenantId:
                        //case ContentHubDBKeys.Id:
                        //case ContentHubDBKeys.GSI1PK:
                        //case ContentHubDBKeys.GSI2PK:
                        //case ContentHubDBKeys.GSI2SK:
                        //case ContentHubDBKeys.GSI3PK:
                        //case ContentHubDBKeys.GSI4PK:
                        default:
                            queryFilter.AddCondition(keyAttributeName, queryOperator.Value, filter.Value);
                            break;
                    }
                }
            }

            return queryFilter;
        }

        private void GetCampaignSyncLogStats(CampaignSyncLogEntity campaignSyncLogEntity)
        {
            int pagesize = 100;
            var request = new ContentHubListRequestModel
            {
                CampaignId = campaignSyncLogEntity.CampaignId,
                SiteId = campaignSyncLogEntity.SiteId,
                BatchId = campaignSyncLogEntity.BatchId,
                Pagination = new PaginationModel
                {
                    IncludeTotal = true,
                    Skip = 0,
                    Take = pagesize,
                    LastPaginationToken = ""
                }
            };

            var list = new List<WhitePaperSyncLogDto>();
            string paginationToken = "";
            int currentPage = 0;

            do
            {
                request.Pagination.Skip = pagesize * currentPage;
                request.Pagination.LastPaginationToken = paginationToken;

                var result = GetWhitePaperSyncLogsByCampaign(request).Result;

                var itemCount = result.Items.Count();
                list.AddRange(result.Items);

                if (itemCount < pagesize) break;

                currentPage++;
            }
            while (!string.Equals(paginationToken, "{}", StringComparison.Ordinal));

            campaignSyncLogEntity.SyncedWhitePaperCount = list.Where(x => x.IsSuccessful).GroupBy(x => x.WhitePaperId).Count();
            campaignSyncLogEntity.SyncedWhitePaperLandingPageCount = list.Count(x => x.IsSuccessful);
            campaignSyncLogEntity.FailedWhitePaperCount = list.Where(x => !x.IsSuccessful).GroupBy(x => x.WhitePaperId).Count();
            campaignSyncLogEntity.FailedWhitePaperLandingPageCount = list.Count(x => !x.IsSuccessful);

            if (campaignSyncLogEntity.FailedWhitePaperLandingPageCount > 0)
            {
                campaignSyncLogEntity.Status = (int)ContentHubCampaignSyncLogStatus.Failed;
            }
            else if (campaignSyncLogEntity.WhitePaperCount == campaignSyncLogEntity.SyncedWhitePaperLandingPageCount + campaignSyncLogEntity.FailedWhitePaperLandingPageCount)
            {
                campaignSyncLogEntity.Status = (int)ContentHubCampaignSyncLogStatus.Success;
                campaignSyncLogEntity.CompletionDate = DateTime.UtcNow;
            }
        }

        private void GetWhitePaperSyncLogSummaryStats(WhitePaperSyncLogSummaryEntity whitePaperSyncLogSummaryEntity)
        {
            int pagesize = 100;
            var request = new ContentHubListRequestModel
            {
                CampaignId = whitePaperSyncLogSummaryEntity.CampaignId,
                WhitePaperId = whitePaperSyncLogSummaryEntity.WhitePaperId,
                LandingPageId = whitePaperSyncLogSummaryEntity.LandingPageId,
                BatchId = whitePaperSyncLogSummaryEntity.BatchId,
                Pagination = new PaginationModel
                {
                    IncludeTotal = true,
                    Skip = 0,
                    Take = pagesize,
                    LastPaginationToken = ""
                }
            };

            var list = new List<WhitePaperSyncLogDto>();
            string paginationToken = "";
            int currentPage = 0;

            do
            {
                request.Pagination.Skip = pagesize * currentPage;
                request.Pagination.LastPaginationToken = paginationToken;

                var result = GetWhitePaperSyncLogsByLandingPageAndBatch(request).Result;

                var itemCount = result.Items.Count();
                list.AddRange(result.Items);

                if (itemCount < pagesize) break;

                currentPage++;
            }
            while (!string.Equals(paginationToken, "{}", StringComparison.Ordinal));

            whitePaperSyncLogSummaryEntity.SyncedWhitePaperLandingPageCount = list.Count(x => x.IsSuccessful);
            whitePaperSyncLogSummaryEntity.FailedWhitePaperLandingPageCount = list.Count(x => !x.IsSuccessful);

            if (whitePaperSyncLogSummaryEntity.FailedWhitePaperLandingPageCount > 0)
            {
                whitePaperSyncLogSummaryEntity.Status = (int)ContentHubWhitePaperSyncLogStatus.Failed;
            }
            else if (whitePaperSyncLogSummaryEntity.WhitePaperLandingPageCount == whitePaperSyncLogSummaryEntity.SyncedWhitePaperLandingPageCount + whitePaperSyncLogSummaryEntity.FailedWhitePaperLandingPageCount)
            {
                whitePaperSyncLogSummaryEntity.Status = (int)ContentHubWhitePaperSyncLogStatus.Success;
                whitePaperSyncLogSummaryEntity.CompletionDate = DateTime.UtcNow;
            }
        }
    }
}
