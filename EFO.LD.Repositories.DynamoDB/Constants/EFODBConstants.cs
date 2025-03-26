using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Constants;

namespace EFO.LD.Repositories.DynamoDB.Constants
{
    public static class EFODBConstants
    {
        public sealed class EFODBKeys
        {
            public const string PK = "pk";
            public const string SK = "sk";
            public const string Type = "type";
            public const string TenantId = "tenant_id";
            public const string Id = "id";
            public const string SiteId = "site_id";
            public const string CampaignId = "campaign_id";
            public const string FormId = "form_id";

            public const string Email = "email";
            public const string PublisherCreatedDate = "publisher_created_date";
            public const string IsNotInContactDB = "is_not_in_contact_db";
            public const string IsProcessed = "is_processed";
            public const string DateProcessed = "date_processed";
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

            public const string IsUploadedToConvertr = "is_uploaded_to_convertr";
            public const string Remarks = "remarks";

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

            public const string Status = "status";
            public const string S3FileName = "s3_filename";
            public const string DateRange = "date_range";
            public const string Extension = "extension";
            public const string ContentType = "content_type";
            public const string Filename = "filename";

            public const string TALFileName = "tal_filename";            
            public const string SuppressionFileName = "suppression_filename";
            public const string SuppressionFieldName = "suppression_field_name";
            public const string DomainFieldName = "domain_field_name";
            public const string IsTALFileUploaded = "is_tal_file_uploaded";
            public const string IsSuppressionFileUploaded = "is_suppression_file_uploaded";
            public const string ErrorsJson = "errors_json";

            public static string GetFieldName(int fieldId)
            {
                switch (fieldId)
                {
                    case EfoFieldConstants.PK: return PK;
                    case EfoFieldConstants.SK: return SK;
                    case EfoFieldConstants.Type: return Type;
                    case EfoFieldConstants.TenantId: return TenantId;
                    case EfoFieldConstants.Id: return Id;
                    case EfoFieldConstants.SiteId: return SiteId;
                    case EfoFieldConstants.CampaignId: return CampaignId;
                    case EfoFieldConstants.FormId: return FormId;
                    case EfoFieldConstants.Email: return Email;
                    case EfoFieldConstants.PublisherCreatedDate: return PublisherCreatedDate;
                    case EfoFieldConstants.IsNotInContactDB: return IsNotInContactDB;
                    case EfoFieldConstants.IsProcessed: return IsProcessed;
                    case EfoFieldConstants.DateProcessed: return DateProcessed;
                    case EfoFieldConstants.SubmissionJsonResult: return SubmissionJsonResult;
                    case EfoFieldConstants.ContactJsonResult: return ContactJsonResult;
                    case EfoFieldConstants.MergedDetailsJson: return MergedDetailsJson;
                    case EfoFieldConstants.GSI1PK: return GSI1PK;
                    case EfoFieldConstants.GSI2PK: return GSI2PK;
                    case EfoFieldConstants.GSI2SK: return GSI2SK;
                    case EfoFieldConstants.GSI3PK: return GSI3PK;
                    case EfoFieldConstants.GSI4PK: return GSI4PK;
                    case EfoFieldConstants.Version: return Version;
                    case EfoFieldConstants.CurrentVersion: return CurrentVersion;
                    case EfoFieldConstants.IsUploadedToConvertr: return IsUploadedToConvertr;
                    case EfoFieldConstants.Remarks : return Remarks;
                    case EfoFieldConstants.CreatedOn: return CreatedOn;
                    case EfoFieldConstants.UpdatedOn: return UpdatedOn;
                    default: return String.Empty;
                }
            }
        }

        public sealed class EFOEntityTypes
        {
            public const string SUBMISSION = "SUBMISSION";
            public const string LEAD_FILE_TEMPLATE = "LEAD_FILE_TEMPLATE";
            public const string TAL_SUPPRESSION = "TAL_SUPPRESSION";
        }

        public sealed class EFODBIndexes
        {
            public const string GSI1 = "gsi1";
            public const string GSI2 = "gsi2";
            public const string GSI3 = "gsi3";
            public const string GSI4 = "gsi4";
        }
    }
}
