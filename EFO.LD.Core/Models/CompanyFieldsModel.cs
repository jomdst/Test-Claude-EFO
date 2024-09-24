using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Models
{
    public class CompanyFieldsModel
    {
        [JsonProperty("acf")]
        public CompanyAcf Acf { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class CompanyAcf
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("postal")]
        public string Postal { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("telephone")]
        public string Telephone { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

    }

    public class CategoryFieldsModel
    {
        [JsonProperty("acf")]
        public CategoryAcf Acf { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("parent")]
        public int Parent { get; set; }
    }

    public class CategoryAcf
    {
        [JsonProperty("id")]
        public int Id { get; set; }
    }

    public class WhitePaperTagFieldsModel
    {
        [JsonProperty("acf")]
        public WhitePaperTagAcf Acf { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

    }

    public class WhitePaperTagAcf
    {
        [JsonProperty("id")]
        public int Id { get; set; }
    }


    public class WhitePaperFieldsModel
    {
        [JsonProperty("acf")]
        public WhitePaperAcf Acf { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("excerpt")]
        public string Excerpt { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("categories")]
        public List<int> Category { get; set; } = new List<int>();

        [JsonProperty("tags")]
        public List<int> Tags { get; set; } = new List<int>();

        [JsonProperty("featured_media")]
        public int FeaturedMediaId { get; set; }
    }

    public class WhitePaperAcf
    {
        [JsonProperty("lpwp_id")]
        public string WhitePaperLandingPageId { get; set; }

        [JsonProperty("whitepaper_id")]
        public int WhitepaperId { get; set; }

        [JsonProperty("landing_page_id")]
        public int LandingPageId { get; set; }

        [JsonProperty("company")]
        public List<int> Company { get; set; } = new List<int>();

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("form_slug")]
        public string FormSlug { get; set; }

        [JsonProperty("campaign_id")]
        public int CampaignId { get; set; }

        [JsonProperty("campaign_end_date")]
        public DateTime CampaignEndDate { get; set; }

        [JsonProperty("headline")]
        public string Headline { get; set; }

        [JsonProperty("whitepaper_landing_page_url")]
        public string WhitePaperLandingPageUrl { get; set; }

        [JsonProperty("click_id")]
        public int CampaignLinkId { get; set; }

        [JsonProperty("publication_date")]
        public DateTime PublicationDate { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("last_synced_date")]
        public DateTime LastSyncDate { get; set; }
    }

    public class LandingPageFieldsModel
    {
        [JsonProperty("acf")]
        public LandingPageAcf Acf { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("featured_media")]
        public int FeaturedMediaId{ get; set; }
    }

    public class LandingPageAcf
    {
        [JsonProperty("whitepaper_id")]
        public int WhitepaperId { get; set; }

        [JsonProperty("campaign_id")]
        public int CampaignId { get; set; }

        [JsonProperty("html_contents")]
        public string HtmlContent { get; set; }

        [JsonProperty("whitepaper_file_name")]
        public string FileName { get; set; }

        [JsonProperty("whitepaper_file_extension")]
        public string FileExtension { get; set; }

        [JsonProperty("whitepaper_file_content_type")]
        public string FileContentType { get; set; }
    }
    public class WhitePaperUpdateStatusRequestModel
    {
        [JsonProperty("status")]
        public string Status { get; set; }
    }
}
