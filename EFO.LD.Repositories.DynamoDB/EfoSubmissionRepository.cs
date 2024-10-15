using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2;
using AutoMapper;
using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Models.Base;
using EFO.LD.Repositories.DynamoDB.Entities;
using Amazon;
using EFO.LD.Core.Utils;
using static EFO.LD.Repositories.DynamoDB.Constants.ContentHubDBConstants;
using EFO.LD.Core.Dto;
using EFO.LD.Repositories.DynamoDB.Constants;
using EFO.LD.Core.Settings;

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
            var currentEntity = _mapper.Map<EFOSubmissionEntity>(await GetEfoSubmission(entity.CampaignId, entity.FormId.Value, entity.Email));

            if (currentEntity != null)
            {
                currentEntity.CampaignId = entity.CampaignId;
                currentEntity.FormId = entity.FormId;
                currentEntity.PublisherCreatedDate = entity.PublisherCreatedDate;
                currentEntity.Email = entity.Email;
                currentEntity.FirstName = entity.FirstName;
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
                currentEntity.IsProcess = entity.IsProcess;

                currentEntity.SubmissionJsonResult = entity.SubmissionJsonResult;
                currentEntity.ContactJsonResult = entity.ContactJsonResult;
                currentEntity.MergedDetailsJson = entity.MergedDetailsJson;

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
                    Version = newVersion,
                    CurrentVersion = newVersion,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = currentEntity.CreatedBy,
                    UpdatedOn = DateTime.UtcNow,
                    UpdatedBy = currentEntity.UpdatedBy,
                    SubmissionJsonResult = currentEntity.SubmissionJsonResult,
                    ContactJsonResult = currentEntity.ContactJsonResult,
                    MergedDetailsJson = currentEntity.MergedDetailsJson,
                    IsProcess = currentEntity.IsProcess,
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
                entity.PK = $"TENANTID#{_tenantID}#CAMPAIGNID#{entity.CampaignId}#FORMID#{entity.FormId.Value}#EMAIL#{entity.Email}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#CAMPAIGN#{entity.CampaignId}";
                entity.GSI2PK = $"TENANTID#{_tenantID}#CAMPAIGN#{entity.CampaignId}#FORMID#{entity.FormId.Value}";
                entity.Type = EFOConstants.EFOEntityTypes.SUBMISSION;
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
                Data = _mapper.Map<EFOSubmissionDto>(await GetEfoSubmission(entity.CampaignId, entity.FormId.Value, entity.Email)),
                HasChanges = true
            };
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
            var currentEntity = _mapper.Map<LeadFileTemplateEntity>(await GetLeadFileTemplate(entity.CampaignId, entity.FormId.Value));

            if (currentEntity != null)
            {
                currentEntity.CampaignId = entity.CampaignId;
                currentEntity.FormId = entity.FormId;
                currentEntity.FieldListJson = entity.FieldListJson;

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
                currentEntity.UpdatedBy = entity.UpdatedBy;
                currentEntity.CreatedOn = DateTime.UtcNow;
                currentEntity.CreatedBy = entity.CreatedBy;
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
                    FieldListJson = currentEntity.FieldListJson,
                    GSI1PK = currentEntity.GSI1PK,
                    GSI2PK = currentEntity.GSI2PK,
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
                entity.PK = $"TENANTID#{_tenantID}#LEADFILETEMPLATE#CAMPAIGNID#{entity.CampaignId}#FORMID#{entity.FormId.Value}";
                entity.SK = $"V#{entity.Version}";
                entity.GSI1PK = $"TENANTID#{_tenantID}#LEADFILETEMPLATE#CAMPAIGN#{entity.CampaignId}";
                entity.GSI2PK = $"TENANTID#{_tenantID}#LEADFILETEMPLATE";
                entity.Type = EFOConstants.EFOEntityTypes.LEAD_FILE_TEMPLATE;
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
                Data = _mapper.Map<LeadFileTemplateDto>(await GetLeadFileTemplate(entity.CampaignId, entity.FormId.Value)),
                HasChanges = true
            };
        }
        #endregion
    }
}


