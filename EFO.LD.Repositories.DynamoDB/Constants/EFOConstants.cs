using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.DynamoDB.Constants
{
    public static class EFOConstants
    {
        public sealed class EFOEntityTypes
        {
            public const string SUBMISSION = "SUBMISSION";
            public const string LEAD_FILE_TEMPLATE = "LEAD_FILE_TEMPLATE";
        }

        public sealed class EFODBKeys
        {
            public const string PK = "pk";
            public const string SK = "sk";
            public const string Type = "type";
            public const string TenantId = "tenant_id";
            public const string Id = "id";
            public const string CampaignId = "campaign_id";
            public const string FormId = "form_id";

            public const string Email = "email";
            public const string PublisherCreatedDate = "publisher_created_date";
            public const string IsProcessed = "is_processed";
            public const string SubmissionJsonResult = "submission_json_result";
            public const string ContactJsonResult = "contact_json_result";
            public const string MergedDetailsJson = "merged_details_json";
            public const string FieldListString = "field_list_string";
            public const string FirstName = "first_name";
            public const string LastName = "last_name";
            public const string Address = "address";
            public const string City = "city";
            public const string Country = "country";
            public const string PostCode = "postcode";
            public const string Telephone = "telephone";
            public const string CompanyName = "company_name";
            public const string CompanySize = "company_size";
            public const string CompanyRevenue = "company_revenue";
            public const string Industry = "industry";
            public const string JobTitle = "job_title";
            public const string JobLevel = "job_level";
            public const string LinkedInUrl = "linkedin_url";
            public const string CompanySizeValidation = "company_size_validation";
            public const string CompanyRevenueValidation = "company_revenue_validation";


            public const string GSI1PK = "gsi1_pk";
            public const string GSI2PK = "gsi2_pk";
            public const string GSI2SK = "gsi2_sk";
            public const string GSI3PK = "gsi3_pk";
            public const string GSI4PK = "gsi4_pk";
            public const string Checksum = "checksum";
            public const string Version = "version";
            public const string CurrentVersion = "current_version";
            public const string CreatedBy = "created_by";
            public const string CreatedOn = "created_on";
            public const string UpdatedOn = "updated_on";
            public const string UpdatedBy = "updated_by";
        }
    }

}
