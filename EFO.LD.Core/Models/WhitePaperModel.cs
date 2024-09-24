using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace EFO.LD.Core.Models
{

    public class WhitePaperCMSModel
    {
        public int CmsId { get; set; }
        public string WhitePaperLandingPageId { get; set; }
        public int WhitepaperId { get; set; }
        public int LandingPageId { get; set; }
        public string Title { get; set; }
        public string Headline { get; set; }
        public string Description { get; set; }
        public string HtmlContent { get; set; }
        public string LandingPageUrl { get; set; }
        public int CampaignLinkId { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public DateTime CampaignEndDate { get; set; }
        public string FormSlug { get; set; }
        public int LocaleId { get; set; }
        public int FileId { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileContentType { get; set; }
        public List<Company> Companies { get; set; } = new List<Company> { };
        public List<Category> Categories { get; set; } = new List<Category> { };
        public List<WhitePaperTag> Tags { get; set; } = new List<WhitePaperTag> { };
        public List<int> Sites { get; set; } = new List<int>();
        public DateTime PublishDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class LandingPageModel
    {
        public int Id { get; set; }
        public string Title { get; set; }

        [JsonProperty("globalForm")]
        public GlobalForm FormInfo { get; set; } = new GlobalForm { };

        [JsonProperty("landingPageUrl")]
        public string LandingPageUrl { get; set; }

        [JsonProperty("slug")]
        public string Slug { get; set; }

        public int CampaignLinkId { get; set; }
    }

    public class GlobalForm
    {
        public string Name { get; set; }
        public string Slug { get; set; }
        public int Id { get; set; }
    }

    public class CampaignLinkModel
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("destination")]
        public string Destination { get; set; }

        [JsonProperty("campaignLandingPage")]
        public string CampaignLandingPage { get; set; }

        [JsonProperty("trackingLink")]
        public string TrackingLink { get; set; }
    }

    public class WhitePaperModel
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public string CampaignStatus { get; set; }
        public DateTime CampaignEndDate { get; set; }
        public string Headline { get; set; }
        public string Synopsis { get; set; }
        public string Description { get; set; }
        public int LocaleId { get; set; }
        public WhitePaperFile File { get; set; }
        public List<LandingPageModel> LandingPages { get; set; } = new List<LandingPageModel> { };
        public List<Company> Companies { get; set; } = new List<Company> { };
        public List<Category> Categories { get; set; } = new List<Category> { };
        public List<WhitePaperTag> Tags { get; set; } = new List<WhitePaperTag> { };
        public List<int> Sites { get; set; } = new List<int>();
        public string BatchId { get; set; }
        public string AccessToken { get; set; }
        public long ExpiresIn { get; set; }
        public DateTime PublishDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperListingModel
    {
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string CampaignStatus { get; set; }
        public DateTime CampaignEndDate { get; set; }
        public List<LandingPageListingModel> LandingPages { get; set; } = new List<LandingPageListingModel> { };
    }

    public class LandingPageListingModel
    {
        public int LandingPageId { get; set; }
        public string Title { get; set; }
        public string WhitePaperLink { get; set; }
        public string ContentHubWhitePaperLinksJson { get; set; }
        public string DDGLinksJson { get; set; }
        public DateTime? LastSyncDateTime { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperHeaderModel
    {
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int WhitePaperId { get; set; }
        public string Title { get; set; }
    }

    public class Campaign
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Status { get; set; }
        public DateTime EndDate { get; set; }
        public List<int> Sites { get; set; } = new List<int>();
        public string UpdatedBy { get; set; }
    }

    public class WhitePaperFormModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Javascript { get; set; }
    }

    public class Company
    {
        public int Id { get; set; }
        public int CmsId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Description { get; set; }
        public int ParentId { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public int CmsId { get; set; }
        public string Name { get; set; }
    }

    public class WhitePaperTag
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CmsId { get; set; }
    }

    public class WhitePaperFile
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Extension { get; set; }
        public string MimeType { get; set; }
        public string PreSignedUrl { get; set; }
    }

    public class AssetRequestPayload
    {
        [JsonProperty(PropertyName = "file")]
        public string File { get; set; }
    }

    public class AssetPreSignedUrl
    {
        public string PresignedDownloadUrl { get; set; }
    }

    public class DeletedWpModel
    {
        public int WhitePaperId { get; set; }
        public int FeaturedMediaId { get; set; }
        public int SiteId { get; set; }

        /// <summary>
        /// 1-WP, 2-LP
        /// </summary>
        public int Type { get; set; }
    }

    public class FormField
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TypeId { get; set; }
        public string InputLabel { get; set; }
        public int Position { get; set; }
        public int FormId { get; set; }
        public bool Required { get; set; }
        public bool Enabled { get; set; }
        public bool Visible { get; set; }
        public string DefaultValue { get; set; }
        public bool Selected { get; set; }
        public List<ConvertrDictionary> Options { get; set; }
        public List<ConvertrDictionary> Choices { get; set; }
    }

    public class ConvertrDictionary
    {
        [JsonProperty(PropertyName = "key")]
        public string Key { get; set; }

        [JsonProperty(PropertyName = "value")]
        public string Value { get; set; }
    }
}
