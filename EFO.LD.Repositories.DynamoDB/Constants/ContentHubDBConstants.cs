using EFO.LD.Core.Constants;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.DynamoDB.Constants
{
    public static class ContentHubDBConstants
    {
        public sealed class ContentHubDBKeys
        {
            public const string PK = "pk";
            public const string SK = "sk";
            public const string Type = "type";
            public const string TenantId = "tenant_id";
            public const string Id = "id";
            public const string CampaignId = "campaign_id";
            public const string CampaignName = "campaign_name";
            public const string Status = "status";
            public const string EndDate = "end_date";
            public const string WhitePaperId = "white_paper_id";
            public const string Headline = "headline";
            public const string Synopsis = "synopsis";
            public const string Description = "description";
            public const string LocaleId = "locale_id";
            public const string FileId = "file_id";
            public const string FileName = "file_name";
            public const string FileExtension = "file_extension";
            public const string FileMimeType = "file_mime_type";
            public const string Companies = "companies";
            public const string Categories = "categories";
            public const string Tags = "tags";
            public const string LandingPageId = "landing_page_id";
            public const string Title = "title";
            public const string FormInfo = "form_info";
            public const string LandingPageUrl = "landing_page_url";
            public const string Slug = "slug";
            public const string CampaignLinkId = "campaign_link_id";           

            public const string SiteId = "site_id";
            public const string SiteName = "site_name";
            public const string BaseApiUrl = "base_api_url";
            public const string Username = "username";
            public const string Password = "password";

            public const string BatchId = "batch_id";
            public const string ExecutionDate = "execution_date";
            public const string CompletionDate = "completion_date";
            public const string DurationInSeconds = "duration_in_seconds";
            public const string IsSuccessful = "is_successful";
            public const string ErrrorMessage = "error_message";
            public const string StackTrace = "stack_trace";
            public const string Remarks = "remarks";

            public const string WhitePaperCount = "white_paper_count";
            public const string WhitePaperLandingPageCount = "white_paper_landing_page_count";
            public const string SyncedWhitePaperCount = "synced_white_paper_count";
            public const string SyncedWhitePaperLandingPageCount = "synced_white_paper_landing_page_count";
            public const string FailedWhitePaperCount = "failed_white_paper_count";
            public const string FailedWhitePaperLandingPageCount = "failed_white_paper_landing_page_count";
            public const string WhitePaperLinksJson = "white_paper_links_json";
            public const string WhitePaperLink = "white_paper_link";

            // Company
            public const string CompanyId = "company_id";
            public const string CmsId = "cms_id";
            public const string CompanyName = "company_name";
            public const string CompanyEmail = "company_email";
            public const string CompanyWebsite = "company_website";
            public const string CompanyDescription = "company_description";
            public const string ParentId = "parent_id";

            public const string GSI1PK = "gsi1_pk";
            public const string GSI2PK = "gsi2_pk";
            public const string GSI2SK = "gsi2_sk";
            public const string GSI3PK = "gsi3_pk";
            public const string GSI4PK = "gsi4_pk";
            public const string Checksum = "checksum";
            public const string Version = "version";
            public const string CurrentVersion = "current_version";
            public const string CreatedOn = "created_on";
            public const string UpdatedOn = "updated_on";
            public const string UpdatedBy = "updated_by";

            // Form DDG
            public const string FormId = "form_id";
            public const string FormFields = "form_fields";
            public const string Url = "url";

            public static string GetFieldName(int fieldId)
            {
                switch (fieldId)
                {
                    case ContentHubFieldConstants.PK: return PK;
                    case ContentHubFieldConstants.SK: return SK;
                    case ContentHubFieldConstants.Type: return Type;
                    case ContentHubFieldConstants.TenantId: return TenantId;
                    case ContentHubFieldConstants.Id: return Id;
                    case ContentHubFieldConstants.CampaignId: return CampaignId;
                    case ContentHubFieldConstants.CampaignName: return CampaignName;
                    case ContentHubFieldConstants.CompanyId: return CompanyId;
                    case ContentHubFieldConstants.CompanyName: return CompanyName;
                    case ContentHubFieldConstants.Status: return Status;
                    case ContentHubFieldConstants.EndDate: return EndDate;
                    case ContentHubFieldConstants.WhitePaperId: return WhitePaperId;
                    case ContentHubFieldConstants.Companies: return Companies;
                    case ContentHubFieldConstants.Categories: return Categories;
                    case ContentHubFieldConstants.LandingPageId: return LandingPageId;
                    case ContentHubFieldConstants.Title: return Title;
                    case ContentHubFieldConstants.SiteId: return SiteId;
                    case ContentHubFieldConstants.SiteName: return SiteName;
                    case ContentHubFieldConstants.BatchId: return BatchId;
                    case ContentHubFieldConstants.ExecutionDate: return ExecutionDate;
                    case ContentHubFieldConstants.CompletionDate: return CompletionDate;
                    case ContentHubFieldConstants.IsSuccessful: return IsSuccessful;
                    case ContentHubFieldConstants.GSI1PK: return GSI1PK;
                    case ContentHubFieldConstants.GSI2PK: return GSI2PK;
                    case ContentHubFieldConstants.GSI2SK: return GSI2SK;
                    case ContentHubFieldConstants.GSI3PK: return GSI3PK;
                    case ContentHubFieldConstants.GSI4PK: return GSI4PK;
                    case ContentHubFieldConstants.Version: return Version;
                    case ContentHubFieldConstants.CurrentVersion: return CurrentVersion;
                    case ContentHubFieldConstants.CreatedOn: return CreatedOn;
                    case ContentHubFieldConstants.UpdatedOn: return UpdatedOn;
                    default: return String.Empty;
                }
            }
        }

        public sealed class ContentHubDBIndexes
        {
            public const string GSI1 = "gsi1";
            public const string GSI2 = "gsi2";
            public const string GSI3 = "gsi3";
            public const string GSI4 = "gsi4";
        }

        public sealed class ContentHubEntityTypes
        {
            public const string Campaign = "CAMPAIGN";
            public const string WhitePaper = "WHITEPAPER";
            public const string LandingPage = "LANDING_PAGE";
            public const string Site = "SITE";
            public const string CampaignSyncLog = "CAMPAIGN_SYNC_LOG";
            public const string WhitePaperSyncLog = "WHITEPAPER_SYNC_LOG";
            public const string WhitePaperSyncLogSummary = "WHITEPAPER_SYNC_LOG_SUMMARY";
            public const string Company = "COMPANY";
            public const string FormDDG = "FORM_DDG";
        }
    }
}
