using Amazon.DynamoDBv2.DataModel;
using System;

namespace EFO.LD.Core.Models
{
    public class AuditLogRequestModel
    {
        public string Email { get; set; }
        public string Payload { get; set; }
        public string CampaignId { get; set; }      
        public bool IntegrationStatus { get; set; }
        public string Message { get; set; }
        public string ProspectoPayload { get; set; }
    }
}
