using Amazon.DynamoDBv2.DataModel;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace EFO.LD.Core.ContentHub
{
    public class CampaignDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Status { get; set; }
        public DateTime EndDate { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }      
    }

    public class WhitePaperDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public string Headline { get; set; }
        public string Synopsis { get; set; }
        public string Description { get; set; }
        public int LocaleId { get; set; }
        public int FileId { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileMineType { get; set; }
        public string Companies { get; set; }
        public string Categories { get; set; }
        public string Tags { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class LandingPageDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public int LandingPageId { get; set; }
        public string Title { get; set; }
        public string FormInfo { get; set; }
        public string LandingPageUrl { get; set; }
        public string Slug { get; set; }
        public int CampaignLinkId { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class SiteDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public int SiteId { get; set; }
        public string SiteName { get; set; }
        public string BaseApiUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class CampaignSyncLogDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public string BatchId { get; set; }
        public int SiteId { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public DateTime ExecutionDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int Status { get; set; }
        public int WhitePaperCount { get; set; }
        public int SyncedWhitePaperCount { get; set; }
        public int SyncedWhitePaperLandingPageCount { get; set; }
        public int FailedWhitePaperCount { get; set; }
        public int FailedWhitePaperLandingPageCount { get; set; }
        public string GSI1PK { get; set; }
        public string GSI2PK { get; set; }
        public string GSI2SK { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperSyncLogSummaryDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public string BatchId { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int WhitePaperId { get; set; }
        public int LandingPageId { get; set; }
        public string Title { get; set; }
        public DateTime ExecutionDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int Status { get; set; }
        public int WhitePaperLandingPageCount { get; set; }
        public int SyncedWhitePaperLandingPageCount { get; set; }
        public int FailedWhitePaperLandingPageCount { get; set; }
        public string WhitePaperLinksJson { get; set; }
        public string GSI1PK { get; set; }
        public string GSI2PK { get; set; }
        public string GSI2SK { get; set; }
        public string GSI3PK { get; set; }
        public string GSI4PK { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperLinkDto
    {
        public int SiteId { get; set; }
        public string Link { get; set; }
    }

    public class WhitePaperSyncLogDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public string BatchId { get; set; }
        public int SiteId { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int WhitePaperId { get; set; }
        public int LandingPageId { get; set; }
        public string Title { get; set; }
        public string WhitePaperLink { get; set; }
        public DateTime ExecutionDate { get; set; }
        public double DurationInSeconds { get; set; }
        public bool IsSuccessful { get; set; }
        public string ErrrorMessage { get; set; }
        public string StackTrace { get; set; }
        public string Remarks { get; set; }
        public string GSI1PK { get; set; }
        public string GSI2PK { get; set; }
        public string GSI2SK { get; set; }
        public string GSI3PK { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class CampaignInfoDto
    {
        private string _syncDate;
        private string _endDate;
        public string PK { get; set; }
        public string SK { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Status { get; set; }
        public string EndDate { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string LastSyncDateTime
        {
            get { return UpdatedOn.ToString(); }
            set { _syncDate = UpdatedOn.ToString(); }
        }
    }

    public class CompanyDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Id { get; set; }
        public string TenantId { get; set; }
        public string Type { get; set; }
        public int SiteId { get; set; }
        public int CompanyId { get; set; }
        public int CmsId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyWebsite { get; set; }
        public string CompanyDescription { get; set; }
        public int ParentId { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int? Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class FormDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public int SiteId { get; set; }
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public int LandingPageId { get; set; }
        public int FormId { get; set; }
        public string FormFields { get; set; }
        public string Url { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class FormlinksDto
    {
        public int SiteId { get; set; }
        public int FormId { get; set; }
        public string Url { get; set; }
    }

    public class LandingPageTroubleshootResponse
    {
        public bool Result { get; set; }
        public string Errors { get; set; }
    }
}