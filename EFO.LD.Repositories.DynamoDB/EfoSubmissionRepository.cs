using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.XRay.Recorder.Core.Internal.Entities;
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.DynamoDB.Constants;
using EFO.LD.Repositories.DynamoDB.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static EFO.LD.Repositories.DynamoDB.Constants.EFODBConstants;

namespace EFO.LD.Repositories.DynamoDB
{
    public class EfoSubmissionRepository : IEfoSubmissionRepository
    {
        protected readonly EfoSettings _efoSettings;
        protected AmazonDynamoDBClient _amazonDynamoDBClient;
        private readonly string _tableName = string.Empty;
        private readonly DynamoDBContext _dynamoDBContext;
        private readonly DynamoDBOperationConfig _dbConfig;
        protected Lazy<Table> _dbTable;

        private readonly IMapper _mapper;

        // TODO : get this from auth
        private string _tenantID = "1";

        public EfoSubmissionRepository(EfoSettings efoSettings)
        {
            _efoSettings = efoSettings;

            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);

#if DEBUGX
            //_amazonDynamoDBClient = new AmazonDynamoDBClient("", "", region);
#else
            if (!string.IsNullOrWhiteSpace(_efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(_efoSettings.SecretKey))
            {

                _amazonDynamoDBClient = new AmazonDynamoDBClient(_efoSettings.AccessKey, _efoSettings.SecretKey, _efoSettings.SessionToken, region);
            }
            else
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(region);
            }
#endif

            _tableName = _efoSettings.EfoSubmissionTable;
            _dynamoDBContext = new DynamoDBContext(_amazonDynamoDBClient);
            _dbConfig = new DynamoDBOperationConfig() { OverrideTableName = _tableName, ConsistentRead = true };

            _dbTable = new Lazy<Table>(InitializeTable);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<EFOSubmissionDto, EFOSubmissionEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<LeadFileTemplateDto, LeadFileTemplateEntity>(MemberList.None).ReverseMap();

                cfg.CreateMap<PaginatedResultModel<EFOSubmissionDto>, PaginatedResultModel<EFOSubmissionEntity>>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<LeadFileTemplateDto>, PaginatedResultModel<LeadFileTemplateEntity>>(MemberList.None).ReverseMap();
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

        public async Task<EFOSubmissionDto> GetEfoSubmission(int campaignId, int formId, string email)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#CAMPAIGNID#{campaignId}#FORMID#{formId}#EMAIL#{email}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<EFOSubmissionEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<EFOSubmissionDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto)
        {
            var entity = _mapper.Map<EFOSubmissionEntity>(dto);
            var currentEntity = _mapper.Map<EFOSubmissionEntity>(await GetEfoSubmission(entity.CampaignId, entity.FormId, entity.Email));

            if (currentEntity != null)
            {
                currentEntity.CampaignId = entity.CampaignId;
                currentEntity.FormId = entity.FormId;
                currentEntity.PublisherCreatedDate = entity.PublisherCreatedDate;
                currentEntity.Email = entity.Email;
                currentEntity.FirstName = entity.FirstName;
                currentEntity.LastName = entity.LastName;
                currentEntity.CompanyName = entity.CompanyName;
                currentEntity.Address = entity.Address;
                currentEntity.City = entity.City;
                currentEntity.PostCode = entity.PostCode;
                currentEntity.Country = entity.Country;
                currentEntity.Telephone = entity.Telephone;
                currentEntity.CompanyName = entity.CompanyName;
                currentEntity.CompanyRevenue = entity.CompanyRevenue;
                currentEntity.CompanySize = entity.CompanySize;
                currentEntity.Industry = entity.Industry;
                currentEntity.JobTitle = entity.JobTitle;
                currentEntity.JobLevel = entity.JobLevel;
                currentEntity.LinkedInUrl = entity.LinkedInUrl;
                currentEntity.IsNotInContactDB = entity.IsNotInContactDB;
                currentEntity.IsProcessed = entity.IsProcessed;
                currentEntity.DateProcessed = entity.DateProcessed;

                currentEntity.SubmissionJsonResult = entity.SubmissionJsonResult;
                currentEntity.ContactJsonResult = entity.ContactJsonResult;
                currentEntity.MergedDetailsJson = entity.MergedDetailsJson;

                currentEntity.IsUploadedToConvertr = entity.IsUploadedToConvertr;
                currentEntity.Remarks = entity.Remarks;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<EFOSubmissionDto>
                    {
                        Data = _mapper.Map<EFOSubmissionDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.UpdatedBy = entity.UpdatedBy;
                currentEntity.CreatedOn = DateTime.UtcNow;
                currentEntity.CreatedBy = entity.CreatedBy;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                var newEntity = new EFOSubmissionEntity
                {
                    PK = currentEntity.PK,
                    SK = $"V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    CampaignId = currentEntity.CampaignId,
                    FormId = currentEntity.FormId,
                    PublisherCreatedDate = currentEntity.PublisherCreatedDate,
                    Email = currentEntity.Email,
                    FirstName = currentEntity.FirstName,
                    LastName = currentEntity.LastName,
                    Address = currentEntity.Address,
                    City = currentEntity.City,
                    Country = currentEntity.Country,
                    PostCode = currentEntity.PostCode,
                    Telephone = currentEntity.Telephone,
                    CompanyName = currentEntity.CompanyName,
                    CompanyRevenue = currentEntity.CompanyRevenue,
                    CompanySize = currentEntity.CompanySize,
                    Industry = currentEntity.Industry,
                    JobTitle = currentEntity.JobTitle,
                    JobLevel = currentEntity.JobLevel,
                    LinkedInUrl = currentEntity.LinkedInUrl,
                    GSI1PK = currentEntity.GSI1PK,
                    GSI2PK = currentEntity.GSI2PK,
                    GSI3PK = currentEntity.GSI3PK,
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = currentEntity.CreatedBy,
                    UpdatedOn = DateTime.UtcNow,
                    UpdatedBy = currentEntity.UpdatedBy,
                    SubmissionJsonResult = currentEntity.SubmissionJsonResult,
                    ContactJsonResult = currentEntity.ContactJsonResult,
                    MergedDetailsJson = currentEntity.MergedDetailsJson,
                    IsNotInContactDB = currentEntity.IsNotInContactDB,
                    IsProcessed = currentEntity.IsProcessed,
                    DateProcessed = currentEntity.DateProcessed,
                    IsUploadedToConvertr = currentEntity.IsUploadedToConvertr,
                    Remarks = currentEntity.Remarks
                };

                newEntity.Checksum = GenerateChecksum(newEntity);
                await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.Version = 0;
                entity.CurrentVersion = 0;
                entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#FORMID#{entity.FormId}#EMAIL#{entity.Email}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#CAMPAIGN#{entity.CampaignId}";
                entity.GSI2PK = $"TENANTID#{_tenantID}#CAMPAIGN#{entity.CampaignId}#FORMID#{entity.FormId}";
                entity.GSI3PK = $"TENANTID#{_tenantID}#ISUPLOADEDTOCONVERTR#{entity.IsUploadedToConvertr}";
                entity.Type = EFODBConstants.EFOEntityTypes.SUBMISSION;
                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;

                entity.CurrentVersion = 1;
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                entity.Version = 1;
                entity.SK = $"V#{entity.Version}";
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);
            }

            return new BaseChangeTrackedResponseModel<EFOSubmissionDto>
            {
                Data = _mapper.Map<EFOSubmissionDto>(await GetEfoSubmission(entity.CampaignId, entity.FormId, entity.Email)),
                HasChanges = true
            };
        }

        public async Task<PaginatedResultModel<EFOSubmissionDto>> GetSubmissions(EfoSubmissionListRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string indexName = null;

                if (request.FormId > 0)
                {
                    var pk = $"TENANTID#{_tenantID}#CAMPAIGN#{request.CampaignId}#FORMID#{request.FormId}";
                    filter.AddCondition(EFODBKeys.GSI2PK, QueryOperator.Equal, pk);
                    indexName = EFODBIndexes.GSI2;
                }
                else
                {
                    var pk = $"TENANTID#{_tenantID}#CAMPAIGN#{request.CampaignId}";
                    filter.AddCondition(EFODBKeys.GSI1PK, QueryOperator.Equal, pk);                    
                    indexName = EFODBIndexes.GSI1;
                }

                filter.AddCondition(EFODBKeys.SK, QueryOperator.Equal, $"V#0");

                if (request.DateFrom.HasValue && request.DateTo.HasValue)
                {
                    filter.AddCondition(EFODBKeys.PublisherCreatedDate, QueryOperator.Between, request.DateFrom.Value, request.DateTo.Value);
                }

                if (request.IsProcessed.HasValue)
                {
                    filter.AddCondition(EFODBKeys.IsProcessed, QueryOperator.Equal, request.IsProcessed.Value);
                }

                return _mapper.Map<PaginatedResultModel<EFOSubmissionDto>>(await GetPaginatedResult<EFOSubmissionEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, indexName));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task DeleteAll()
        {

            string paginationToken = "{}";

            do
            {
                var result = Table.Scan(new ScanOperationConfig { PaginationToken = paginationToken });

                var items = await result.GetNextSetAsync();

                paginationToken = result.PaginationToken;

                foreach (var item in items)
                {
                    var r = Table.DeleteItemAsync(item).GetAwaiter().GetResult();
                }
            }
            while (!string.Equals(paginationToken, "{}", StringComparison.Ordinal));

            Console.WriteLine("All records deleted.");
        }

        #region Lead File template
        public async Task<LeadFileTemplateDto> GetLeadFileTemplate(int campaignId, int formId)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#LEADFILETEMPLATE#CAMPAIGNID#{campaignId}#FORMID#{formId}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<LeadFileTemplateEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<LeadFileTemplateDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto)
        {
            var entity = _mapper.Map<LeadFileTemplateEntity>(dto);
            var currentEntity = _mapper.Map<LeadFileTemplateEntity>(await GetLeadFileTemplate(entity.CampaignId, entity.FormId));

            if (currentEntity != null)
            {
                currentEntity.CampaignId = entity.CampaignId;
                currentEntity.FormId = entity.FormId;
                currentEntity.FieldListString = entity.FieldListString;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<LeadFileTemplateDto>
                    {
                        Data = _mapper.Map<LeadFileTemplateDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                var newEntity = new LeadFileTemplateEntity
                {
                    PK = currentEntity.PK,
                    SK = $"V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    CampaignId = currentEntity.CampaignId,
                    FormId = currentEntity.FormId,
                    FieldListString = currentEntity.FieldListString,
                    GSI1PK = currentEntity.GSI1PK,
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow,
                };

                newEntity.Checksum = GenerateChecksum(newEntity);
                await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);
            }
            else
            {
                entity.TenantId = _tenantID;
                entity.Id = Guid.NewGuid().ToString("N");
                entity.Version = 0;
                entity.CurrentVersion = 0;
                entity.PK = $"TENANTID#{_tenantID}#LEADFILETEMPLATE#CAMPAIGNID#{entity.CampaignId}#FORMID#{entity.FormId}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#LEADFILETEMPLATE#CAMPAIGN#{entity.CampaignId}";
                entity.Type = EFODBConstants.EFOEntityTypes.LEAD_FILE_TEMPLATE;
                entity.CreatedOn = DateTime.UtcNow;
                entity.UpdatedOn = DateTime.UtcNow;

                entity.CurrentVersion = 1;
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);

                entity.Version = 1;
                entity.SK = $"V#{entity.Version}";
                entity.Checksum = GenerateChecksum(entity);
                await _dynamoDBContext.SaveAsync(entity, _dbConfig);
            }

            return new BaseChangeTrackedResponseModel<LeadFileTemplateDto>
            {
                Data = _mapper.Map<LeadFileTemplateDto>(await GetLeadFileTemplate(entity.CampaignId, entity.FormId)),
                HasChanges = true
            };
        }
        #endregion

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

        public async Task<PaginatedResultModel<EFOSubmissionDto>> GetEfoRecords(EfoRecordsListRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string indexName = null;

                if(request.CampaignId.HasValue)
                {
                    var pk = $"TENANTID#{_tenantID}#CAMPAIGN#{request.CampaignId}#FORMID#{request.FormId}";
                    filter.AddCondition(EFODBKeys.GSI2PK, QueryOperator.Equal, pk);
                    indexName = EFODBIndexes.GSI2;
                }
                else
                {
                    var pk = $"TENANTID#{_tenantID}#ISUPLOADEDTOCONVERTR#{(request.IsUploadedToConvertr.HasValue ? request.IsUploadedToConvertr.Value : false)}";
                    filter.AddCondition(EFODBKeys.GSI3PK, QueryOperator.Equal, pk);
                    indexName = EFODBIndexes.GSI3;
                }

                filter.AddCondition(EFODBKeys.SK, QueryOperator.Equal, $"V#0");
                filter.AddCondition(EFODBKeys.IsProcessed, QueryOperator.Equal, true);

                if (request.IsUploadedToConvertr.HasValue)
                {
                    filter.AddCondition(EFODBKeys.IsUploadedToConvertr, QueryOperator.Equal, request.IsUploadedToConvertr.Value);
                }

                if (request.DateFrom.HasValue && request.DateTo.HasValue)
                {
                    filter.AddCondition(EFODBKeys.PublisherCreatedDate, QueryOperator.Between, request.DateFrom.Value, request.DateTo.Value);
                }

                return _mapper.Map<PaginatedResultModel<EFOSubmissionDto>>(await GetPaginatedResult<EFOSubmissionEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, indexName));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpdateEfoConvertrUpload(UpdateEfoConvertrUpload request)
        {
            var currentEntity = _mapper.Map<EFOSubmissionEntity>(await GetEfoSubmission(request.CampaignId, request.FormId, request.Email));

            if (currentEntity != null)
            {
                currentEntity.IsUploadedToConvertr = request.IsUploadedToConvertr.HasValue ? request.IsUploadedToConvertr.Value : currentEntity.IsUploadedToConvertr;
                currentEntity.Remarks = !string.IsNullOrEmpty(request.Remarks) ? request.Remarks : currentEntity.Remarks;
                currentEntity.GSI3PK = $"TENANTID#{_tenantID}#ISUPLOADEDTOCONVERTR#{(request.IsUploadedToConvertr.HasValue ? request.IsUploadedToConvertr.Value : false)}";
                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<EFOSubmissionDto>
                    {
                        Data = _mapper.Map<EFOSubmissionDto>(currentEntity),
                        HasChanges = false
                    };
                }

                int increment = 1;
                int newVersion = currentEntity.CurrentVersion += increment;

                currentEntity.CurrentVersion = newVersion;
                currentEntity.UpdatedOn = DateTime.UtcNow;
                currentEntity.CreatedOn = DateTime.UtcNow;
                currentEntity.Checksum = GenerateChecksum(currentEntity);

                await _dynamoDBContext.SaveAsync(currentEntity, _dbConfig);

                var newEntity = new EFOSubmissionEntity
                {
                    PK = currentEntity.PK,
                    SK = $"V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    CampaignId = currentEntity.CampaignId,
                    FormId = currentEntity.FormId,
                    PublisherCreatedDate = currentEntity.PublisherCreatedDate,
                    Email = currentEntity.Email,
                    FirstName = currentEntity.FirstName,
                    LastName = currentEntity.LastName,
                    Address = currentEntity.Address,
                    City = currentEntity.City,
                    Country = currentEntity.Country,
                    PostCode = currentEntity.PostCode,
                    Telephone = currentEntity.Telephone,
                    CompanyName = currentEntity.CompanyName,
                    CompanyRevenue = currentEntity.CompanyRevenue,
                    CompanySize = currentEntity.CompanySize,
                    Industry = currentEntity.Industry,
                    JobTitle = currentEntity.JobTitle,
                    JobLevel = currentEntity.JobLevel,
                    LinkedInUrl = currentEntity.LinkedInUrl,
                    GSI1PK = currentEntity.GSI1PK,
                    GSI2PK = currentEntity.GSI2PK,
                    GSI3PK = $"TENANTID#{_tenantID}#ISUPLOADEDTOCONVERTR#{(request.IsUploadedToConvertr.HasValue ? request.IsUploadedToConvertr.Value : false)}",
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = currentEntity.CreatedBy,
                    UpdatedOn = DateTime.UtcNow,
                    UpdatedBy = currentEntity.UpdatedBy,
                    SubmissionJsonResult = currentEntity.SubmissionJsonResult,
                    ContactJsonResult = currentEntity.ContactJsonResult,
                    MergedDetailsJson = currentEntity.MergedDetailsJson,
                    IsNotInContactDB = currentEntity.IsNotInContactDB,
                    IsProcessed = currentEntity.IsProcessed,
                    DateProcessed = currentEntity.DateProcessed,
                    IsUploadedToConvertr = currentEntity.IsUploadedToConvertr,
                    Remarks = currentEntity.Remarks
                };

                newEntity.Checksum = GenerateChecksum(newEntity);
                await _dynamoDBContext.SaveAsync(newEntity, _dbConfig);
            }
           
            return new BaseChangeTrackedResponseModel<EFOSubmissionDto>
            {
                Data = _mapper.Map<EFOSubmissionDto>(await GetEfoSubmission(request.CampaignId, request.FormId, request.Email)),
                HasChanges = true
            };
        }

        public async Task<PaginatedResultModel<EFOSubmissionDto>> GetRecordsByCampaignAndForm(EfoRecordsByCampaignAndFormIdRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string indexName = null;

                var pk = $"TENANTID#{_tenantID}#CAMPAIGN#{request.CampaignId}";
                filter.AddCondition(EFODBKeys.GSI1PK, QueryOperator.Equal, pk);
                indexName = EFODBIndexes.GSI1;

                filter.AddCondition(EFODBKeys.FormId, QueryOperator.Equal, request.FormId);
                filter.AddCondition(EFODBKeys.SK, QueryOperator.Equal, $"V#0");


                return _mapper.Map<PaginatedResultModel<EFOSubmissionDto>>(await GetPaginatedResult<EFOSubmissionEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, indexName));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<EFOSubmissionDto>> GetLeadsInQueue(EfoRecordsByCampaignAndFormIdRequestModel request)
        {
            try
            {
                var filter = new QueryFilter();
                string indexName = null;

                var pk = $"TENANTID#{_tenantID}#CAMPAIGN#{request.CampaignId}";
                filter.AddCondition(EFODBKeys.GSI1PK, QueryOperator.Equal, pk);
                indexName = EFODBIndexes.GSI1;

                var gSI3PK = $"TENANTID#{_tenantID}#ISUPLOADEDTOCONVERTR#False";
                filter.AddCondition(EFODBKeys.GSI3PK, QueryOperator.Equal, gSI3PK);


                filter.AddCondition(EFODBKeys.SK, QueryOperator.Equal, $"V#0");
                filter.AddCondition(EFODBKeys.IsProcessed, QueryOperator.Equal, true);



                return _mapper.Map<PaginatedResultModel<EFOSubmissionDto>>(await GetPaginatedResult<EFOSubmissionEntity>(request.Pagination.LastPaginationToken, request.Pagination.Take, filter, indexName));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }
    }
}


