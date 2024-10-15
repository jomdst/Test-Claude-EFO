using Amazon.DynamoDBv2.DataModel;
using EFO.LD.Repositories.DynamoDB.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.DynamoDB.Entities
{
    public class EFOSubmissionEntity
    {
        public EFOSubmissionEntity()
        {
            Type = EFOConstants.EFOEntityTypes.SUBMISSION;
        }

        [DynamoDBHashKey, DynamoDBProperty(EFOConstants.EFODBKeys.PK)]
        public string PK { get; set; }
        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(EFOConstants.EFODBKeys.SK)]
        public string SK { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.TenantId)]
        public string TenantId { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Type)]
        public string Type { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.CampaignId)]
        public int CampaignId { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Email)]
        public string Email { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.FormId)]
        public int? FormId { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.PublisherCreatedDate)]
        public DateTime? PublisherCreatedDate { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.IsProcess)]
        public bool IsProcess { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.SubmissionJsonResult)]
        public string SubmissionJsonResult { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.ContactJsonResult)]
        public string ContactJsonResult { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.MergedDetailsJson)]
        public string MergedDetailsJson { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.FirstName)]
        public string FirstName { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.LastName)]
        public string LastName { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Address)]
        public string Address { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.City)]
        public string City { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Country)]
        public string Country { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.PostCode)]
        public string PostCode { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Telephone)]
        public string Telephone { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.CompanyName)]
        public string CompanyName { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.CompanySize)]
        public string CompanySize { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.CompanyRevenue)]
        public string CompanyRevenue { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Industry)]
        public string Industry { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.JobTitle)]
        public string JobTitle { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.JobLevel)]
        public string JobLevel { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.LinkedInUrl)]
        public string LinkedInUrl { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.GSI1PK)]
        public string GSI1PK { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.GSI2PK)]
        public string GSI2PK { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Checksum)]
        public string Checksum { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.Version)]
        public int? Version { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.CreatedBy)]
        public long CreatedBy { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
        [DynamoDBProperty(EFOConstants.EFODBKeys.UpdatedBy)]
        public long UpdatedBy { get; set; }
    }

    public class LeadFileTemplateEntity
    {
        public LeadFileTemplateEntity()
        {
            Type = EFOConstants.EFOEntityTypes.LEAD_FILE_TEMPLATE;
        }

        [DynamoDBHashKey, DynamoDBProperty(EFOConstants.EFODBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(EFOConstants.EFODBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.FormId)]
        public int? FormId { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.FieldListJson)]
        public string FieldListJson { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.GSI2PK)]
        public string GSI2PK { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.Checksum)]
        public string Checksum { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.Version)]
        public int? Version { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.CreatedBy)]
        public long CreatedBy { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }

        [DynamoDBProperty(EFOConstants.EFODBKeys.UpdatedBy)]
        public long UpdatedBy { get; set; }
    }
}
