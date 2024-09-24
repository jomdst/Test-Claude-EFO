using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using AutoMapper;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.DynamoDB.Entities;
using static EFO.LD.Repositories.DynamoDB.Constants.ContentHubDBConstants;

namespace EFO.LD.Repositories.DynamoDB
{
    public class ContentHubFormsRepository : IContentHubFormsRepository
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

        public ContentHubFormsRepository(IContentHubSettings settings)
        {
            _settings = settings;

            var region = RegionEndpoint.GetBySystemName(_settings.AWSRegion);

#if DEBUGX
            //_amazonDynamoDBClient = new AmazonDynamoDBClient("", "", region);
#else
            if (!string.IsNullOrWhiteSpace(_settings.AccessKey) && !string.IsNullOrWhiteSpace(_settings.SecretKey))
            {

                _amazonDynamoDBClient = new AmazonDynamoDBClient(_settings.AccessKey, _settings.SecretKey, _settings.SessionToken, region);
            }
            else
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(region);
            }
#endif

            _tableName = _settings.ContentHubFormsTableName;
            _dynamoDBContext = new DynamoDBContext(_amazonDynamoDBClient);
            _dbConfig = new DynamoDBOperationConfig() { OverrideTableName = _tableName, ConsistentRead = true };

            _dbTable = new Lazy<Table>(InitializeTable);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<FormDto, FormEntity>(MemberList.None).ReverseMap();

                cfg.CreateMap<PaginatedResultModel<FormDto>, PaginatedResultModel<FormEntity>>(MemberList.None).ReverseMap();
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

        private string GenerateChecksum<T>(T obj)
        {
            return CheckSumHelper.GenerateCheckSum(obj);
        }

        public async Task<FormDto> GetFormByPk(string pk)
        {
            try
            {

                var query = _dynamoDBContext.QueryAsync<FormEntity>(pk,
                                new DynamoDBOperationConfig()
                                {
                                    OverrideTableName = _tableName
                                });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<FormDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<FormDto> GetDDG(int siteId, int campaignId, int whitePaperId, int landingPageId)
        {
            try
            {
                var gsiIPK1 = $"TENANTID#{_tenantID}#SITEID#{siteId}#CAMPAIGNID#{campaignId}#WHITEPAPERID#{whitePaperId}#LANDINGPAGEID#{landingPageId}";

                var query = _dynamoDBContext.QueryAsync<FormEntity>(gsiIPK1,
                                new DynamoDBOperationConfig()
                                {
                                    OverrideTableName = _tableName,
                                    IndexName = ContentHubDBIndexes.GSI1,
                                    BackwardQuery = true
                                });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<FormDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<FormDto>> GetForms(FormListRequestModel request)
        {
            try
            {
                var GSI1PK = $"TENANTID#{_tenantID}#SITEID#{request.SiteId}#CAMPAIGNID#{request.CampaignId}#WHITEPAPERID#{request.WhitePaperId}#LANDINGPAGEID#{request.LandingPageId}";

                var query = _dynamoDBContext.QueryAsync<FormEntity>(GSI1PK,
                                new DynamoDBOperationConfig()
                                {
                                    OverrideTableName = _tableName
                                });

                var filter = new QueryFilter(ContentHubDBKeys.GSI1PK, QueryOperator.Equal, GSI1PK);
                ApplyFilter(filter, request.FilterCriteria);

                return _mapper.Map<PaginatedResultModel<FormDto>>(await GetPaginatedResult<FormEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, ContentHubDBIndexes.GSI1));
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

        public async Task<BaseChangeTrackedResponseModel<FormDto>> CreateForm(FormDto dto)
        {
            var entity = _mapper.Map<FormEntity>(dto);

            var id_pk = Guid.NewGuid().ToString("N");

            entity.TenantId = _tenantID;
            entity.Id = id_pk;
            entity.FormId = Math.Abs(entity.Id.GetHashCode());
            entity.Url = $"{entity.Url}?ddg={id_pk}&em=$AMF_FIELD_email$";
            entity.PK = id_pk; 
            entity.SK = $"{DateTime.UtcNow:s}";
            entity.GSI1PK = $"TENANTID#{_tenantID}#SITEID#{entity.SiteId}#CAMPAIGNID#{entity.CampaignId}#WHITEPAPERID#{entity.WhitePaperId}#LANDINGPAGEID#{entity.LandingPageId}";
            entity.Type = ContentHubEntityTypes.FormDDG;
            entity.CreatedOn = DateTime.UtcNow;
            entity.UpdatedOn = DateTime.UtcNow;
            entity.Checksum = GenerateChecksum(entity);

            await _dynamoDBContext.SaveAsync(entity, new DynamoDBOperationConfig()
            {
                OverrideTableName = _tableName,
                ConsistentRead = true,
                SkipVersionCheck = false
            });

            return new BaseChangeTrackedResponseModel<FormDto>
            {
                Data = _mapper.Map<FormDto>(await GetFormByPk(entity.PK)),
                HasChanges = true
            };
        }

        public async Task<BaseChangeTrackedResponseModel<FormDto>> UpdateForm(FormDto dto)
        {
            var entity = _mapper.Map<FormEntity>(dto);
            var currentEntity = _mapper.Map<FormEntity>(await GetFormByPk(entity.PK));

            if (currentEntity != null)
            {
                currentEntity.SiteId = entity.SiteId;
                currentEntity.LandingPageId = entity.LandingPageId;
                currentEntity.CampaignId = entity.CampaignId;
                currentEntity.WhitePaperId = entity.WhitePaperId;
                currentEntity.FormFields = entity.FormFields;
                currentEntity.Url = entity.Url;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<FormDto>
                    {
                        Data = _mapper.Map<FormDto>(currentEntity),
                        HasChanges = false
                    };
                }

                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);
            }

            return new BaseChangeTrackedResponseModel<FormDto>
            {
                Data = _mapper.Map<FormDto>(await GetFormByPk(entity.PK)),
                HasChanges = true
            };
        }
    }
}
