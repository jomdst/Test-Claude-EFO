using Amazon.DynamoDBv2.DataModel;
using EFO.LD.Repositories.DynamoDB.Constants;
using System;

namespace EFO.LD.Repositories.DynamoDB.Entities
{
    public class CampaignEntity
    {
        public CampaignEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.Campaign;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignName)]
        public string CampaignName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyId)]
        public int CompanyId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyName)]
        public string CompanyName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Status)]
        public string Status { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.EndDate)]
        public DateTime EndDate { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Checksum)]
        public string Checksum { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Version)]
        public int Version { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedBy)]
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperEntity
    {
        public WhitePaperEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.WhitePaper;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperId)]
        public int WhitePaperId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Headline)]
        public string Headline { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Synopsis)]
        public string Synopsis { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Description)]
        public string Description { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.LocaleId)]
        public int LocaleId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FileId)]
        public int FileId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FileName)]
        public string FileName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FileExtension)]
        public string FileExtension { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FileMimeType)]
        public string FileMineType { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Companies)]
        public string Companies { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Categories)]
        public string Categories { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Tags)]
        public string Tags { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Checksum)]
        public string Checksum { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Version)]
        public int Version { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
    }

    public class LandingPageEntity
    {
        public LandingPageEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.LandingPage;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperId)]
        public int WhitePaperId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.LandingPageId)]
        public int LandingPageId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Title)]
        public string Title { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FormInfo)]
        public string FormInfo { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.LandingPageUrl)]
        public string LandingPageUrl { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Slug)]
        public string Slug { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignLinkId)]
        public int CampaignLinkId { get; set; }
        
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Checksum)]
        public string Checksum { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Version)]
        public int Version { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
    }

    public class SiteEntity
    {
        public SiteEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.Site;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SiteId)]
        public int SiteId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SiteName)]
        public string SiteName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.BaseApiUrl)]
        public string BaseApiUrl { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Username)]
        public string Username { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Password)]
        public string Password { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Checksum)]
        public string Checksum { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Version)]
        public int Version { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
    }

    public class CampaignSyncLogEntity
    {
        public CampaignSyncLogEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.CampaignSyncLog;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.BatchId)]
        public string BatchId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SiteId)]
        public int SiteId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignName)]
        public string CampaignName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyId)]
        public int CompanyId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyName)]
        public string CompanyName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.ExecutionDate)]
        public DateTime ExecutionDate { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompletionDate)]
        public DateTime? CompletionDate { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Status)]
        public int Status { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperCount)]
        public int WhitePaperCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SyncedWhitePaperCount)]
        public int SyncedWhitePaperCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SyncedWhitePaperLandingPageCount)]
        public int SyncedWhitePaperLandingPageCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FailedWhitePaperCount)]
        public int FailedWhitePaperCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FailedWhitePaperLandingPageCount)]
        public int FailedWhitePaperLandingPageCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI2PK)]
        public string GSI2PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI2SK)]
        public string GSI2SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedBy)]
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperSyncLogSummaryEntity
    {
        public WhitePaperSyncLogSummaryEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.WhitePaperSyncLogSummary;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }
        
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.BatchId)]
        public string BatchId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SiteId)]
        public int SiteId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignName)]
        public string CampaignName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyId)]
        public int CompanyId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyName)]
        public string CompanyName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperId)]
        public int WhitePaperId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.LandingPageId)]
        public int LandingPageId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Title)]
        public string Title { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.ExecutionDate)]
        public DateTime ExecutionDate { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompletionDate)]
        public DateTime? CompletionDate { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Status)]
        public int Status { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperLandingPageCount)]
        public int WhitePaperLandingPageCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SyncedWhitePaperLandingPageCount)]
        public int SyncedWhitePaperLandingPageCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FailedWhitePaperLandingPageCount)]
        public int FailedWhitePaperLandingPageCount { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperLinksJson)]
        public string WhitePaperLinksJson { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI2PK)]
        public string GSI2PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI2SK)]
        public string GSI2SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI3PK)]
        public string GSI3PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI4PK)]
        public string GSI4PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedBy)]
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperSyncLogEntity
    {
        public WhitePaperSyncLogEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.WhitePaperSyncLog;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }

        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.BatchId)]
        public string BatchId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SiteId)]
        public int SiteId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignId)]
        public int CampaignId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignName)]
        public string CampaignName { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperId)]
        public int WhitePaperId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.LandingPageId)]
        public int LandingPageId { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Title)]
        public string Title { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperLink)]
        public string WhitePaperLink { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.ExecutionDate)]
        public DateTime ExecutionDate { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.DurationInSeconds)]
        public double DurationInSeconds { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.IsSuccessful)]
        public bool IsSuccessful { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.ErrrorMessage)]
        public string ErrrorMessage { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.StackTrace)]
        public string StackTrace { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Remarks)]
        public string Remarks { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI2PK)]
        public string GSI2PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI2SK)]
        public string GSI2SK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI3PK)]
        public string GSI3PK { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }

        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedBy)]
        public string UpdatedBy { get; set; }
    }

    public class CompanyEntity
    {
        public CompanyEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.Company;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }
        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SiteId)]
        public int SiteId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyId)]
        public int CompanyId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CmsId)]
        public int CmsId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyName)]
        public string CompanyName { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyEmail)]
        public string CompanyEmail { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyWebsite)]
        public string CompanyWebsite { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CompanyDescription)]
        public string CompanyDescription { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.ParentId)]
        public int ParentId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Checksum)]
        public string Checksum { get; set; }
        [DynamoDBVersion]
        public int? Version { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CurrentVersion)]
        public int CurrentVersion { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
    }

    public class FormEntity
    {
        public FormEntity()
        {
            Type = ContentHubDBConstants.ContentHubEntityTypes.FormDDG;
        }

        [DynamoDBHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.PK)]
        public string PK { get; set; }
        [DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey, DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SK)]
        public string SK { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Type)]
        public string Type { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.TenantId)]
        public string TenantId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Id)]
        public string Id { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.SiteId)]
        public int SiteId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CampaignId)]
        public int CampaignId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.WhitePaperId)]
        public int WhitePaperId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.LandingPageId)]
        public int LandingPageId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FormId)]
        public int FormId { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.FormFields)]
        public string FormFields { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Url)]
        public string Url { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.GSI1PK)]
        public string GSI1PK { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.Checksum)]
        public string Checksum { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.CreatedOn)]
        public DateTime CreatedOn { get; set; }
        [DynamoDBProperty(ContentHubDBConstants.ContentHubDBKeys.UpdatedOn)]
        public DateTime UpdatedOn { get; set; }
    }
}
