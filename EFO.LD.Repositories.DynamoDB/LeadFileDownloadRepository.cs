using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime.Internal;
using Amazon.XRay.Recorder.Core.Internal.Entities;
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.LeadFile;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.DynamoDB.Constants;
using EFO.LD.Repositories.DynamoDB.Entities;
using static EFO.LD.Repositories.DynamoDB.Constants.EFODBConstants;

namespace EFO.LD.Repositories.DynamoDB
{
    public class LeadFileDownloadRepository : ILeadFileDownloadRepository
    {
        protected readonly LeadFileSettings _leadFileSettings;
        protected AmazonDynamoDBClient _amazonDynamoDBClient;
        private readonly string _tableName = string.Empty;
        private readonly DynamoDBContext _dynamoDBContext;
        private readonly DynamoDBOperationConfig _dbConfig;
        protected Lazy<Table> _dbTable;

        private readonly IMapper _mapper;

        // TODO : get this from auth
        private string _tenantID = "1";

        public LeadFileDownloadRepository(LeadFileSettings efoSettings)
        {
            _leadFileSettings = efoSettings;

            var region = RegionEndpoint.GetBySystemName(_leadFileSettings.AWSRegion);

            if (!string.IsNullOrWhiteSpace(_leadFileSettings.AccessKey) && !string.IsNullOrWhiteSpace(_leadFileSettings.SecretKey) && !string.IsNullOrWhiteSpace(_leadFileSettings.SessionToken))
            {

                _amazonDynamoDBClient = new AmazonDynamoDBClient(_leadFileSettings.AccessKey, _leadFileSettings.SecretKey, _leadFileSettings.SessionToken, region);
            }
            else
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(region);
            }

            _tableName = _leadFileSettings.LeadFileTable;
            _dynamoDBContext = new DynamoDBContext(_amazonDynamoDBClient);
            _dbConfig = new DynamoDBOperationConfig() { OverrideTableName = _tableName, ConsistentRead = true };

            _dbTable = new Lazy<Table>(InitializeTable);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<LeadFileDownloadDto, LeadFileDownloadEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<LeadFileDownloadDto>, PaginatedResultModel<LeadFileDownloadEntity>>(MemberList.None).ReverseMap();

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


        private async Task<LeadFileDownloadDto> GetLeadFileDownloadByPk(string pk)
        {
            try
            {
                var query = _dynamoDBContext.QueryAsync<LeadFileDownloadEntity>(pk,
                                new DynamoDBOperationConfig()
                                {
                                    OverrideTableName = _tableName
                                });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<LeadFileDownloadDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> Create(LeadFileDownloadDto dto)
        {
            var entity = _mapper.Map<LeadFileDownloadEntity>(dto);

            //var id_pk = Guid.NewGuid().ToString("N");

            entity.TenantId = _tenantID;
            entity.Id = dto.Id;
            entity.PK = dto.Id;
            entity.SK = $"{DateTime.UtcNow:s}";
            entity.GSI1PK = $"TENANTID#{_tenantID}#USERNAME#{dto.CreatedBy}";
            entity.CreatedOn = DateTime.UtcNow;
            entity.UpdatedOn = DateTime.UtcNow;
            //entity.CreatedBy = dto.CreatedBy;

            await _dynamoDBContext.SaveAsync(entity, new DynamoDBOperationConfig()
            {
                OverrideTableName = _tableName,
                ConsistentRead = true,
                SkipVersionCheck = false
            });

            return new BaseChangeTrackedResponseModel<LeadFileDownloadDto>
            {
                Data = _mapper.Map<LeadFileDownloadDto>(await GetLeadFileDownloadByPk(entity.PK)),
                HasChanges = true
            };
        }

        public async Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> UpdateLeadFile(LeadFileDownloadDto dto)
        {
            var entity = _mapper.Map<LeadFileDownloadDto>(dto);
            entity.PK = dto.Id;
            var currentEntity = _mapper.Map<LeadFileDownloadEntity>(await GetFormByPk(dto.Id));

            if (currentEntity != null)
            {
                currentEntity.Label = dto.Label;
                currentEntity.Status = dto.Status;
                currentEntity.UpdatedOn = DateTime.UtcNow;

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);
            }

            return new BaseChangeTrackedResponseModel<LeadFileDownloadDto>
            {
                Data = _mapper.Map<LeadFileDownloadDto>(await GetFormByPk(entity.PK)),
                HasChanges = true
            };
        }

        public async Task<PaginatedResultModel<LeadFileDownloadDto>> GetLeadFilesByUser(LeadFileRequestModel request)
        {
            try
            {
                var GSI1PK = $"TENANTID#{_tenantID}#USERNAME#{request.Username}";
                var query = _dynamoDBContext.QueryAsync<LeadFileDownloadEntity>(GSI1PK,
                new DynamoDBOperationConfig()
                {
                    OverrideTableName = _tableName
                });
                var filter = new QueryFilter(EFODBKeys.GSI1PK, QueryOperator.Equal, GSI1PK);
                ApplyFilter(filter, request.FilterCriteria);

                return _mapper.Map<PaginatedResultModel<LeadFileDownloadDto>>(await GetPaginatedResult<LeadFileDownloadEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, EFODBIndexes.GSI1));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<LeadFileDownloadDto> GetFormByPk(string pk)
        {
            try
            {
                Console.WriteLine($"Searching for id[{pk}]");

                var query = _dynamoDBContext.QueryAsync<LeadFileDownloadEntity>(pk,
                                new DynamoDBOperationConfig()
                                {
                                    OverrideTableName = _tableName
                                });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<LeadFileDownloadDto>(entity);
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
                var keyAttributeName = EFODBKeys.GetFieldName(filter.FieldCode);
                var queryOperator = ((FilterOperatorEnum)int.Parse(filter.Operator)).ToQueryOperator();

                if (!string.IsNullOrEmpty(keyAttributeName) && queryOperator.HasValue)
                {
                    switch (keyAttributeName)
                    {
                        //int fields
                        case EFODBKeys.SiteId:
                        case EFODBKeys.CampaignId:
                        case EFODBKeys.FormId:
                            queryFilter.AddCondition(keyAttributeName, queryOperator.Value, Convert.ToInt32(filter.Value));
                            break;

                        //datetime fields
                        case EFODBKeys.PublisherCreatedDate:
                        case EFODBKeys.DateProcessed:
                        case EFODBKeys.CreatedOn:
                        case EFODBKeys.UpdatedOn:
                            queryFilter.AddCondition(keyAttributeName, queryOperator.Value, Convert.ToDateTime(filter.Value));
                            break;

                        //boolean fields
                        case EFODBKeys.IsProcessed:
                            queryFilter.AddCondition(keyAttributeName, queryOperator.Value, Convert.ToBoolean(filter.Value));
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

        public async Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> UpdateLeUpdateExtractedLeadFileadFile(UpdateExtractedLabelRequestModel request)
        {

            var currentEntity = _mapper.Map<LeadFileDownloadEntity>(await GetFormByPk(request.ID));

            if (currentEntity != null)
            {
                currentEntity.Label = request.Label;
                currentEntity.UpdatedOn = DateTime.UtcNow;

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);
            }

            return new BaseChangeTrackedResponseModel<LeadFileDownloadDto>
            {
                Data = _mapper.Map<LeadFileDownloadDto>(await GetFormByPk(currentEntity.PK)),
                HasChanges = true
            };
        }
    }
}


