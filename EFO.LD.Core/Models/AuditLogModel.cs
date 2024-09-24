using Amazon.DynamoDBv2.DataModel;
using System;

namespace EFO.LD.Core.Models
{
    public class AuditLogModel
    {
        [DynamoDBHashKey, DynamoDBProperty("pk")]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexRangeKey, DynamoDBProperty("sk")]
        public string SK { get; set; }

        [DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty("gsi1pk")]
        public string GSI1PK { get; set; }

        [DynamoDBProperty("email")]
        public string Email { get; set; }

        [DynamoDBProperty("payload")]
        public string Payload { get; set; }

        [DynamoDBProperty("message")]
        public string Message { get; set; }

        [DynamoDBProperty("integrationstatus")]
        public bool IntegrationStatus { get; set; }

        [DynamoDBProperty("campaignid")]
        public string CampaignId { get; set; }

        [DynamoDBProperty("prospectopayload")]
        public string ProspectoPayload { get; set; }

        [DynamoDBProperty("created_on")]
        public DateTime CreatedOn { get; set; }
    }
}
