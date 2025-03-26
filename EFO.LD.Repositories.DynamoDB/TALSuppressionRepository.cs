using System;
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.DynamoDB.Constants;
using EFO.LD.Repositories.DynamoDB.Entities;

namespace EFO.LD.Repositories.DynamoDB
{
    public class TALSuppressionRepository : ITALSuppressionRepository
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

        public TALSuppressionRepository(LeadFileSettings efoSettings)
        {
            _leadFileSettings = efoSettings;

            var region = RegionEndpoint.GetBySystemName(_leadFileSettings.AWSRegion);

#if DEBUG
            //_amazonDynamoDBClient = new AmazonDynamoDBClient("", "", region);
#else
            if (!string.IsNullOrWhiteSpace(_leadFileSettings.AccessKey) && !string.IsNullOrWhiteSpace(_leadFileSettings.SecretKey))
            {

                _amazonDynamoDBClient = new AmazonDynamoDBClient(_leadFileSettings.AccessKey, _leadFileSettings.SecretKey, region);
            }
            else
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(region);
            }
#endif

            _tableName = _leadFileSettings.TALSuppressionTable;
            _dynamoDBContext = new DynamoDBContext(_amazonDynamoDBClient);
            _dbConfig = new DynamoDBOperationConfig() { OverrideTableName = _tableName, ConsistentRead = true };

            _dbTable = new Lazy<Table>(InitializeTable);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<TALSuppressionDto, TALSuppressionEntity>(MemberList.None).ReverseMap();
                cfg.CreateMap<PaginatedResultModel<TALSuppressionDto>, PaginatedResultModel<TALSuppressionEntity>>(MemberList.None).ReverseMap();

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

        public async Task<TALSuppressionDto> GetById(string id)
        {
            try
            {
                var pk = $"TENANTID#{_tenantID}#ID#{id}";
                var sk = $"V#0";

                var query = _dynamoDBContext.QueryAsync<EFOSubmissionEntity>(pk,
                                       QueryOperator.Equal,
                                       new object[] { sk },
                                       new DynamoDBOperationConfig() { OverrideTableName = _tableName });

                var results = await query.GetNextSetAsync();
                var entity = results?.FirstOrDefault();

                return _mapper.Map<TALSuppressionDto>(entity);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<TALSuppressionDto>> Upsert(TALSuppressionDto dto)
        {
            var entity = _mapper.Map<TALSuppressionEntity>(dto);
            var currentEntity = _mapper.Map<TALSuppressionEntity>(await GetById(entity.Id));

            if (currentEntity != null)
            {
                currentEntity.Status = entity.Status;
                currentEntity.TALFileName = entity.TALFileName;
                currentEntity.IsTALFileUploaded = entity.IsTALFileUploaded;
                currentEntity.SuppressionFileName = entity.SuppressionFileName;
                currentEntity.IsSuppressionFileUploaded = entity.IsSuppressionFileUploaded;
                currentEntity.SuppressionFieldName = entity.SuppressionFieldName;
                currentEntity.DomainFieldName = entity.DomainFieldName;
                currentEntity.ErrorsJson = entity.ErrorsJson;

                if (currentEntity.Checksum == GenerateChecksum(currentEntity))
                {
                    return new BaseChangeTrackedResponseModel<TALSuppressionDto>
                    {
                        Data = _mapper.Map<TALSuppressionDto>(currentEntity),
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

                var newEntity = new TALSuppressionEntity
                {
                    PK = currentEntity.PK,
                    SK = $"V#{newVersion}",
                    Type = currentEntity.Type,
                    TenantId = currentEntity.TenantId,
                    Id = currentEntity.Id,
                    Status = currentEntity.Status,
                    TALFileName = currentEntity.TALFileName,
                    IsTALFileUploaded = currentEntity.IsTALFileUploaded,
                    SuppressionFileName = currentEntity.SuppressionFileName,
                    IsSuppressionFileUploaded = currentEntity.IsSuppressionFileUploaded,
                    SuppressionFieldName = currentEntity.SuppressionFieldName,
                    DomainFieldName = currentEntity.DomainFieldName,
                    ErrorsJson = currentEntity.ErrorsJson,
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = currentEntity.CreatedBy,
                    UpdatedOn = DateTime.UtcNow,
                    UpdatedBy = currentEntity.UpdatedBy,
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
                entity.PK = $"TENANTID#{_tenantID}#ID#{entity.Id}";
                entity.SK = $"V#{entity.Version}";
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

            return new BaseChangeTrackedResponseModel<TALSuppressionDto>
            {
                Data = _mapper.Map<TALSuppressionDto>(await GetById(entity.Id)),
                HasChanges = true
            };
        }
    }
}
