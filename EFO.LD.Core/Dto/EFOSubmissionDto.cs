using Amazon.DynamoDBv2.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class EFOSubmissionDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Id { get; set; }
        public string TenantId { get; set; }
        public string Type { get; set; }
        public int CampaignId { get; set; }
        public string Email { get; set; }
        public int FormId { get; set; }
        public DateTime? PublisherCreatedDate { get; set; }
        public bool? IsNotInContactDB { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime? DateProcessed { get; set; }
        public string SubmissionJsonResult { get; set; }
        public string ContactJsonResult { get; set; }
        public string MergedDetailsJson { get; set; }
        public bool IsUploadedToConvertr { get; set; } = false;
        public string Remarks { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostCode { get; set; }
        public string Telephone { get; set; }
        public string CompanyName { get; set; }
        public string CompanySize { get; set; }
        public string CompanyRevenue { get; set; }
        public string Industry { get; set; }
        public string JobTitle { get; set; }
        public string JobLevel { get; set; }
        public string LinkedInUrl { get; set; }
        public string GSI1PK { get; set; }
        public string GSI2PK { get; set; }
        public string GSI3PK { get; set; }
        public string Checksum { get; set; }
        public int? Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public long UpdatedBy { get; set; }
    }

    public class LeadFileTemplateDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Id { get; set; }
        public string TenantId { get; set; }
        public string Type { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string FieldListString { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int? Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
