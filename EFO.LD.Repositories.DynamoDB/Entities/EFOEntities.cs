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
            Type = EFODBConstants.EFOEntityTypes.SUBMISSION;
        }

        [DynamoDBHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.PK)]
        public string PK { get; set; }
        
        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.SK)]
        public string SK { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Id)]
        public string Id { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.TenantId)]
        public string TenantId { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Type)]
        public string Type { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.CampaignId)]
        public int CampaignId { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Email)]
        public string Email { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.FormId)]
        public int FormId { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.PublisherCreatedDate)]
        public DateTime? PublisherCreatedDate { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.IsNotInContactDB)]
        public bool? IsNotInContactDB { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.IsProcessed)]
        public bool IsProcessed { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.DateProcessed)]
        public DateTime? DateProcessed { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.SubmissionJsonResult)]
        public string SubmissionJsonResult { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.ContactJsonResult)]
        public string ContactJsonResult { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.MergedDetailsJson)]
        public string MergedDetailsJson { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.IsUploadedToConvertr)]
        public bool IsUploadedToConvertr { get; set; } = false;

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Remarks)]
        public string Remarks { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.FirstName)]
        public string FirstName { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.LastName)]
        public string LastName { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Address)]
        public string Address { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.City)]
        public string City { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Country)]
        public string Country { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.PostCode)]
        public string PostCode { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Telephone)]
        public string Telephone { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.CompanyName)]
        public string CompanyName { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.CompanySize)]
        public string CompanySize { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.CompanyRevenue)]
        public string CompanyRevenue { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Industry)]
        public string Industry { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.JobTitle)]
        public string JobTitle { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.JobLevel)]
        public string JobLevel { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.LinkedInUrl)]
        public string LinkedInUrl { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.GSI1PK)]
        public string GSI1PK { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.GSI2PK)]
        public string GSI2PK { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.GSI3PK)]
        public string GSI3PK { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Checksum)]
        public string Checksum { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.Version)]
        public int? Version { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.CreatedBy)]
        public long CreatedBy { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
        
        [DynamoDBProperty(EFODBConstants.EFODBKeys.UpdatedBy)]
        public long UpdatedBy { get; set; }
    }

    public class LeadFileTemplateEntity
    {
        public LeadFileTemplateEntity()
        {
            Type = EFODBConstants.EFOEntityTypes.LEAD_FILE_TEMPLATE;
        }

        [DynamoDBHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.FormId)]
        public int FormId { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.FieldListString)]
        public string FieldListString { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Checksum)]
        public string Checksum { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Version)]
        public int? Version { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
    }

    public class LeadFileDownloadEntity
    {       
        [DynamoDBHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.TenantId)]
        public string TenantId { get; set; }      

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.FormId)]
        public int FormId { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.DateRange)]
        public string DateRange { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Status)]
        public short Status { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.S3FileName)]
        public string S3FileName { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CreatedBy)]
        public string CreatedBy { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Extension)]
        public string Extension { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.ContentType)]
        public string ContentType { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Filename)]
        public string FileName { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
    }

    public class TALSuppressionEntity
    {
        public TALSuppressionEntity()
        {
            Type = EFODBConstants.EFOEntityTypes.TAL_SUPPRESSION;
        }

        [DynamoDBHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(EFODBConstants.EFODBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Status)]
        public string Status { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.TALFileName)]
        public string TALFileName { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.IsTALFileUploaded)]
        public bool IsTALFileUploaded { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.SuppressionFileName)]
        public string SuppressionFileName { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.IsSuppressionFileUploaded)]
        public bool IsSuppressionFileUploaded { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.SuppressionFieldName)]
        public string SuppressionFieldName { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.DomainFieldName)]
        public string DomainFieldName { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.ErrorsJson)]
        public string ErrorsJson { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Checksum)]
        public string Checksum { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.Version)]
        public int? Version { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.CreatedBy)]
        public long CreatedBy { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }

        [DynamoDBProperty(EFODBConstants.EFODBKeys.UpdatedBy)]
        public long UpdatedBy { get; set; }
    }
}
