using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Settings;
using System;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.DynamoDB
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        protected AmazonDynamoDBClient _amazonDynamoDBClient;
        //protected readonly AuthServiceSettings _authServiceSettings;
        private DynamoDBContext _dynamoDBContext;
        private DynamoDBOperationConfig _dynamoDBOperationConfig;
        private readonly IAnalyticsSettings _analyticsSettings;
        public string TableName { get; set; }

        public AnalyticsRepository(IAnalyticsSettings analyticsSettings)
        {
            _analyticsSettings = analyticsSettings;
            var region = RegionEndpoint.GetBySystemName(_analyticsSettings.AWSRegion);

            if (!string.IsNullOrWhiteSpace(_analyticsSettings.AWSAccessKey))
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(_analyticsSettings.AWSAccessKey, _analyticsSettings.AWSSecretKey, region);
            }
            else
            {
                _amazonDynamoDBClient = new AmazonDynamoDBClient(region);
            }

            TableName = _analyticsSettings.AuditLogTableName;
            _dynamoDBContext = new DynamoDBContext(_amazonDynamoDBClient);
            _dynamoDBOperationConfig = new DynamoDBOperationConfig() { OverrideTableName = TableName, ConsistentRead = true };
        }

        public async Task<AuditLogModel> SaveQueryData(AuditLogRequestModel auditLog)
        {

            var model = new AuditLogModel();
            model.PK = auditLog.Email;
            model.SK = DateTime.UtcNow.ToString();
            model.CreatedOn = DateTime.UtcNow;
            model.Payload = auditLog.Payload;
            model.IntegrationStatus = auditLog.IntegrationStatus;
            model.Message = auditLog.Message;
            model.CampaignId = auditLog.CampaignId;
            model.ProspectoPayload = auditLog.ProspectoPayload;
            model.Email = auditLog.Email;

            await _dynamoDBContext.SaveAsync(model, _dynamoDBOperationConfig);

            var record = model;

            return record;
        }
    }
}
