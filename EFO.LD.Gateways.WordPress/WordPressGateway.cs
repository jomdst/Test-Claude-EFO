using System.Collections.Generic;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Newtonsoft.Json.Linq;
using Polly;

namespace DSG.Analaytics.Gateways.WordPress
{
    public class WordPressGateway : IWordPressGateway
    {
        private Dictionary<string, string> _authHeaders = new();
        public ICmsSettings SiteSettings { get; set; }
        //private readonly IContentHubManager _contentHubManager;
        public WordPressGateway()
        {
            //_authHeaders = GenerateRequestHeaders();
            //_contentHubManager = contentHubManager;
        }

        //public void PostCompanies(List<Company> companies, int? siteId)
        //{
        //    foreach (var company in companies)
        //    {
        //        try
        //        {
        //            Console.WriteLine($"Check company companyId[{company.Id}]");

        //            //var companyInfo = WordPressGet($"/company?id={company.Id}");HttpUtility.UrlEncode(URL);
        //            var companyInfo = WordPressGet($"/company?name={Uri.EscapeDataString(company.Name.Trim())}");

        //            if (!companyInfo.HasValues)
        //            {
        //                companyInfo = WordPressGet($"/company?search={Uri.EscapeDataString(company.Name.Trim())}");

        //                if (companyInfo.HasValues)
        //                {
        //                    companyInfo = JArray.Parse(companyInfo.ToString());

        //                    if (companyInfo.Count() > 1)
        //                    {
        //                        companyInfo = companyInfo.FirstOrDefault(x =>
        //                        {
        //                            return x["acf"]["name"].ToString().Trim() == company.Name.Trim();
        //                        });
        //                    }
        //                }
        //            }

        //            var payload = new CompanyFieldsModel
        //            {
        //                Acf = new CompanyAcf
        //                {
        //                    Id = company.Id,
        //                    Name = company.Name,
        //                    Email = company.Email,
        //                    Website = company.Website,
        //                    Description = company.Description
        //                },
        //                Status = "publish",
        //                Title = company.Name
        //            };

        //            var serializedPayload = JsonConvert.SerializeObject(payload);

        //            string route = $"/company";
        //            string exceptionMessage;
        //            string successMessage;

        //            if (companyInfo.HasValues)
        //            {
        //                var cmsId = int.Parse(companyInfo[0]["id"].ToString());
        //                company.CmsId = cmsId;

        //                Console.WriteLine($"Company exists: cmsId[{cmsId}] companyId[{company.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}");
        //                Console.WriteLine($"Updating company: cmsId[{cmsId}] companyId[{company.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}");

        //                route += $"/{cmsId}";

        //                exceptionMessage = $"Failed to update company: cmsId[{cmsId}] companyId[{company.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //                successMessage = $"Successful update of company: cmsId[{cmsId}] companyId[{company.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //            }
        //            else
        //            {
        //                Console.WriteLine($"Inserting company: companyId[{company.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}");

        //                exceptionMessage = $"Failed to insert company: companyId[{company.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //                successMessage = $"Successful insert of company: companyId[{company.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //            }

        //            // company payload to dynamodb
        //            var companyDto = new CompanyDto()
        //            {
        //                CompanyId = company.Id,
        //                CompanyName = company.Name,
        //                CompanyEmail = company.Email,
        //                CompanyWebsite = company.Website,
        //                CompanyDescription = company.Description,
        //                ParentId = company.ParentId,
        //                SiteId = siteId.HasValue ? siteId.Value : 0,
        //                CmsId = company.CmsId
        //            };

        //            // check if already existing in dynamodb
        //            var companyDynamodb = _contentHubManager.GetCompanyBySiteIdAndCompanyId(companyDto.SiteId, companyDto.CompanyId).GetAwaiter().GetResult();

        //            if (companyDynamodb == null)
        //            {
        //                // add company in dynamodb with constraints if PK exist throw an conditional request failed
        //                var createCompany = _contentHubManager.CreateCompany(companyDto).GetAwaiter().GetResult();

        //                if (!createCompany.HasErrors)
        //                {
        //                    Console.WriteLine($"Successfully added company in the dynamodb PK: [{createCompany?.Data?.PK}] SK: [{createCompany?.Data?.SK}] CurrentVersion: [{createCompany?.Data?.CurrentVersion}] CompanyId: [{createCompany?.Data?.CompanyId}] CompanyName: [{createCompany?.Data?.CompanyName}] CmsId: [{createCompany?.Data?.CmsId}]");
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"Failed to update company in the dynamodb CompanyId: [{company?.Id}] CompanyName: [{company?.Name}]");
        //                }
        //            }
        //            //else
        //            //{
        //            //    // update wordpress company if exist in the dynamodb
        //            //    if (!route.Contains(company.CmsId.ToString()))
        //            //    {
        //            //        route += $"/{company.CmsId}";
        //            //    }
        //            //}

        //            var response = WordPressPost(route, serializedPayload);

        //            if (!response.HasValues)
        //            {
        //                throw new Exception(exceptionMessage);
        //            }

        //            // most probably there's an error.
        //            if (response["message"] != null)
        //            {
        //                throw new Exception($"Post company error: {exceptionMessage}. {response["message"]}. Payload:{serializedPayload}");
        //            }

        //            Console.WriteLine(successMessage);
        //            company.CmsId = int.Parse(response["id"].ToString());
        //            companyDto.CmsId = company.CmsId;

        //            // update dynamodb company with the cms id 
        //            var updateCompany = _contentHubManager.UpdateCompany(companyDto).GetAwaiter().GetResult();

        //            if (!updateCompany.HasErrors)
        //            {
        //                Console.WriteLine($"Successfully updated company in the dynamodb PK: [{updateCompany?.Data?.PK}] SK: [{updateCompany?.Data?.SK}] CurrentVersion: [{updateCompany?.Data?.CurrentVersion}] CompanyId: [{updateCompany?.Data?.CompanyId}] CompanyName: [{updateCompany?.Data?.CompanyName}] CmsId: [{updateCompany?.Data?.CmsId}]");
        //            }
        //            else
        //            {
        //                Console.WriteLine($"Failed to update company in the dynamodb CompanyId: [{company?.Id}] CompanyName: [{company?.Name}]");
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Failed to process company id [{company.Id}]. exception: {ex.Message}.  Stacktrace: {ex.StackTrace}. SiteUrl:{SiteSettings.BaseApiUrl}");
        //            throw;
        //        }
        //    }
        //}

        //public void PostTags(List<WhitePaperTag> whitePaperTags)
        //{
        //    foreach (var whitePaperTag in whitePaperTags)
        //    {
        //        try
        //        {
        //            Console.WriteLine($"Check tag tagId[{whitePaperTag.Id}]");

        //            var tagInfo = WordPressGet($"/tags?id={whitePaperTag.Id}");

        //            var payload = new WhitePaperTagFieldsModel
        //            {
        //                Acf = new WhitePaperTagAcf
        //                {
        //                    Id = whitePaperTag.Id
        //                },
        //                Name = whitePaperTag.Name
        //            };

        //            var serializedPayload = JsonConvert.SerializeObject(payload);

        //            string route = $"/tags";
        //            string exceptionMessage;
        //            string successMessage;

        //            if (tagInfo.HasValues)
        //            {
        //                var cmsId = int.Parse(tagInfo[0]["id"].ToString());
        //                whitePaperTag.CmsId = cmsId;

        //                Console.WriteLine($"Tag exists: cmsId[{cmsId}] tagId[{whitePaperTag.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}");
        //                Console.WriteLine($"Updating tag: cmsId[{cmsId}] tagId[{whitePaperTag.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}");

        //                route += $"/{cmsId}";

        //                exceptionMessage = $"Failed to update tag: cmsId[{cmsId}] tagId[{whitePaperTag.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //                successMessage = $"Successful update of tag: cmsId[{cmsId}] tagId[{whitePaperTag.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //            }
        //            else
        //            {
        //                Console.WriteLine($"Inserting tag: tagId[{whitePaperTag.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}");

        //                exceptionMessage = $"Failed to insert tag: tagId[{whitePaperTag.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //                successMessage = $"Successful insert of tag: tagId[{whitePaperTag.Id}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //            }

        //            var response = WordPressPost(route, serializedPayload);

        //            if (!response.HasValues)
        //            {
        //                throw new Exception(exceptionMessage);
        //            }

        //            // most probably there's an error.
        //            if (response["message"] != null)
        //            {
        //                throw new Exception($"Post tag error: {exceptionMessage}. {response["message"]}. Payload:{serializedPayload}");
        //            }

        //            Console.WriteLine(successMessage);
        //            whitePaperTag.CmsId = int.Parse(response["id"].ToString());
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Failed to process tag:  tagId[{whitePaperTag.Id}]. exception: {ex.Message}.  Stacktrace: {ex.StackTrace}. SiteUrl:{SiteSettings.BaseApiUrl}");
        //            throw;
        //        }
        //    }
        //}

        //public string PostWhitePaper(WhitePaperCMSModel whitePaper, IEnumerable<DeletedWpModel> deletedWpLpList)
        //{
        //    string whitePaperLandingPageId = $"WhitePaperLandingPageId[{whitePaper.WhitePaperLandingPageId}]";

        //    try
        //    {
        //        Console.WriteLine($"Check whitepaper in CMS id [{whitePaper.WhitePaperLandingPageId}]");
        //        var whitePaperCmsInfo = WordPressGet($"/whitepaper?lpwp_id={whitePaper.WhitePaperLandingPageId}");
        //        DeletedWpModel featuredMedia = null;

        //        if (deletedWpLpList != null)
        //        {
        //            featuredMedia = deletedWpLpList.FirstOrDefault(d => d.WhitePaperId == int.Parse(whitePaper.WhitePaperLandingPageId));
        //        }

        //        var payload = new WhitePaperFieldsModel
        //        {
        //            Acf = new WhitePaperAcf
        //            {
        //                WhitePaperLandingPageId = whitePaper.WhitePaperLandingPageId,
        //                WhitepaperId = whitePaper.WhitepaperId,
        //                LandingPageId = whitePaper.LandingPageId,
        //                Company = whitePaper.Companies.Select(x => x.CmsId).Where(c => c != 0).ToList(),
        //                Description = whitePaper.Description,
        //                CampaignEndDate = whitePaper.CampaignEndDate,
        //                CampaignId = whitePaper.CampaignId,
        //                FormSlug = whitePaper.FormSlug,
        //                Headline = whitePaper.Headline,
        //                WhitePaperLandingPageUrl = whitePaper.LandingPageUrl,
        //                CampaignLinkId = whitePaper.CampaignLinkId,
        //                PublicationDate = whitePaper.PublishDate,
        //                Username = whitePaper.UpdatedBy,
        //                LastSyncDate = whitePaper.UpdatedOn
        //            },
        //            Title = whitePaper.Headline,
        //            Excerpt = whitePaper.Description,
        //            Status = "publish",
        //            Category = whitePaper.Categories.Select(x => x.CmsId).Where(c => c != 0).ToList(),
        //            Tags = whitePaper.Tags.Select(x => x.CmsId).ToList(),
        //            //FeaturedMediaId = (featuredMedia is null) ? 0 : featuredMedia.FeaturedMediaId
        //        };

        //        string route = $"/whitepaper";
        //        string exceptionMessage;
        //        string successMessage;

        //        if (whitePaperCmsInfo.HasValues)
        //        {
        //            var cmsId = int.Parse(whitePaperCmsInfo[0]["id"].ToString());

        //            Console.WriteLine($"Whitepaper exists: cmsId[{cmsId}] {whitePaperLandingPageId}");
        //            Console.WriteLine($"Updating whitepaper: cmsId[{cmsId}] {whitePaperLandingPageId}");

        //            route += $"/{cmsId}";

        //            exceptionMessage = $"Failed to update whitepaper: cmsId[{cmsId}] {whitePaperLandingPageId}";
        //            successMessage = $"Successful update of whitepaper: cmsId[{cmsId}] {whitePaperLandingPageId}";

        //            payload.FeaturedMediaId = int.Parse(whitePaperCmsInfo[0]["featured_media"].ToString());
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Inserting CID [{whitePaper.CampaignId}]whitepaper: {whitePaperLandingPageId}. SiteUrl:{SiteSettings.BaseApiUrl}");

        //            exceptionMessage = $"Failed to insert CID [{whitePaper.CampaignId}] whitepaper: {whitePaperLandingPageId}. SiteUrl:{SiteSettings.BaseApiUrl}";
        //            successMessage = $"Successful insert of CID [{whitePaper.CampaignId}]whitepaper: {whitePaperLandingPageId}. SiteUrl:{SiteSettings.BaseApiUrl}";
        //        }

        //        var serializedPayload = JsonConvert.SerializeObject(payload);

        //        Console.Write($"Inserting whitepaper payload: {serializedPayload}");
        //        var response = WordPressPost(route, serializedPayload);

        //        if (!response.HasValues)
        //        {
        //            throw new Exception(exceptionMessage);
        //        }

        //        // most probably there's an error.
        //        if (response["message"] != null)
        //        {
        //            throw new Exception($"{exceptionMessage}. {response["message"]}. Payload:{serializedPayload}");
        //        }

        //        Console.WriteLine(successMessage);
        //        Console.WriteLine($"Updated by :[{whitePaper.UpdatedBy}]");
        //        return response["link"].ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Failed to process whitepaper: {whitePaperLandingPageId}. exception: {ex.Message}.  Stacktrace: {ex.StackTrace}. SiteUrl:{SiteSettings.BaseApiUrl}");
        //        throw;
        //    }
        //}

        //public void PostLandingPage(WhitePaperCMSModel whitePaper, IEnumerable<DeletedWpModel> deletedWpLpList)
        //{
        //    string whitePaperLandingPageId = $"WhitePaperLandingPageId[{whitePaper.WhitePaperLandingPageId}]";

        //    try
        //    {
        //        Console.WriteLine($"Check landing page in CMS {whitePaperLandingPageId}");

        //        var landingPageCmsInfo = WordPressGet($"/landing-pages?slug={whitePaper.WhitePaperLandingPageId}");
        //        DeletedWpModel featuredMedia = null;

        //        if (deletedWpLpList != null)
        //        {
        //            featuredMedia = deletedWpLpList.FirstOrDefault(d => d.WhitePaperId == whitePaper.WhitepaperId);
        //        }

        //        var payload = new LandingPageFieldsModel
        //        {
        //            Title = whitePaper.WhitePaperLandingPageId,
        //            Status = "publish",
        //            Acf = new LandingPageAcf
        //            {
        //                WhitepaperId = whitePaper.WhitepaperId,
        //                CampaignId = whitePaper.CampaignId,
        //                HtmlContent = whitePaper.HtmlContent,
        //                FileName = whitePaper.FileName,
        //                FileExtension = whitePaper.FileExtension,
        //                FileContentType = whitePaper.FileContentType

        //            }
        //            //FeaturedMediaId = (featuredMedia is null) ? 0 : featuredMedia.FeaturedMediaId
        //        };


        //        string route = $"/landing-pages";
        //        string exceptionMessage;
        //        string successMessage;

        //        if (landingPageCmsInfo.HasValues)
        //        {
        //            var cmsId = int.Parse(landingPageCmsInfo[0]["id"].ToString());

        //            Console.WriteLine($"Landing page exists: cmsId[{cmsId}] {whitePaperLandingPageId}");
        //            Console.WriteLine($"Updating landing page: cmsId[{cmsId}] {whitePaperLandingPageId}");

        //            route += $"/{cmsId}";

        //            exceptionMessage = $"Failed to update landing page: cmsId[{cmsId}] {whitePaperLandingPageId}";
        //            successMessage = $"Successful update of landing page: cmsId[{cmsId}] {whitePaperLandingPageId}";
        //            payload.FeaturedMediaId = int.Parse(landingPageCmsInfo[0]["featured_media"].ToString());
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Inserting landing page: {whitePaperLandingPageId}. SiteUrl:{SiteSettings.BaseApiUrl}");

        //            exceptionMessage = $"Failed to insert landing page: {whitePaperLandingPageId}. SiteUrl:{SiteSettings.BaseApiUrl}";
        //            successMessage = $"Successful insert of landing page: {whitePaperLandingPageId}. SiteUrl:{SiteSettings.BaseApiUrl}";
        //        }

        //        var serializedPayload = JsonConvert.SerializeObject(payload);
        //        var response = WordPressPost(route, serializedPayload);

        //        if (!response.HasValues)
        //        {
        //            throw new Exception(exceptionMessage);
        //        }

        //        // most probably there's an error.
        //        if (response["message"] != null)
        //        {
        //            throw new Exception($"{exceptionMessage}. {response["message"]}. Payload:{serializedPayload}");
        //        }

        //        Console.WriteLine(successMessage);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Failed to process landing page: {whitePaperLandingPageId}. exception: {ex.Message}.  Stacktrace: {ex.StackTrace}. SiteUrl:{SiteSettings.BaseApiUrl}");
        //        throw;
        //    }
        //}

        //public int PostCategory(int acfId, string name, int parentCMSId)
        //{
        //    Console.WriteLine($"Check category id [{acfId}]");
        //    var categoryInfo = WordPressGet($"/categories?id={acfId}");

        //    var payload = new CategoryFieldsModel
        //    {
        //        Acf = new CategoryAcf
        //        {
        //            Id = acfId
        //        },
        //        Name = name,
        //        Parent = parentCMSId
        //    };

        //    var serializedPayload = JsonConvert.SerializeObject(payload);

        //    string route = $"/categories";
        //    string exceptionMessage;
        //    string successMessage;

        //    if (categoryInfo.HasValues)
        //    {
        //        var cmsId = int.Parse(categoryInfo[0]["id"].ToString());

        //        Console.WriteLine($"Category exists: cmsId[{cmsId}] categoryId[{acfId}]. SiteUrl:{SiteSettings.BaseApiUrl}");
        //        Console.WriteLine($"Updating category: cmsId[{cmsId}] categoryId[{acfId}]. SiteUrl:{SiteSettings.BaseApiUrl}");

        //        route += $"/{cmsId}";

        //        exceptionMessage = $"Failed to update category: cmsId[{cmsId}] categoryId[{acfId}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //        successMessage = $"Successful update of category: cmsId[{cmsId}] categoryId[{acfId}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //    }
        //    else
        //    {
        //        //Insert if not found
        //        Console.WriteLine($"Inserting category: categoryId[{acfId}]. SiteUrl:{SiteSettings.BaseApiUrl}");

        //        exceptionMessage = $"Failed to insert category: categoryId[{acfId}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //        successMessage = $"Successful insert of category: categoryId[{acfId}]. SiteUrl:{SiteSettings.BaseApiUrl}";
        //    }

        //    var response = WordPressPost(route, serializedPayload);

        //    if (!response.HasValues)
        //    {
        //        throw new Exception(exceptionMessage);
        //    }

        //    // most probably there's an error.
        //    if (response["message"] != null)
        //    {
        //        var messegeFrom = (parentCMSId == 0) ? "SubCategory processing" : "Parent Category processing";
        //        throw new Exception($"{messegeFrom} : {exceptionMessage}. {response["message"]}. Payload:{serializedPayload}");
        //    }

        //    Console.WriteLine(successMessage);


        //    //return cmsId
        //    return int.Parse(response["id"].ToString());
        //}

        //private JToken WordPressGet(string route)
        //{
        //    return Policy
        //        .Handle<RestTimeoutException>()
        //        .WithRetryPolicy()
        //        .InvokeResiliently<JToken>(() =>
        //        {
        //            return WebApiHelper.GetRestData2<JToken>(SiteSettings.BaseApiUrl, route, _authHeaders, true);
        //        });
        //}
        //private WebAPIResponseModel<JToken> WordPressGetWithResponseHeaders(string route)
        //{
        //    return Policy
        //        .Handle<RestTimeoutException>()
        //        .WithRetryPolicy()
        //        .InvokeResiliently<WebAPIResponseModel<JToken>>(() =>
        //        {
        //            return WebApiHelper.GetRestDataWithResponseHeaders<JToken>(SiteSettings.BaseApiUrl, route, _authHeaders, true);
        //        });
        //}

        //private JToken WordPressPost(string route, string serializedPayload)
        //{
        //    return Policy
        //        .Handle<RestTimeoutException>()
        //        .WithRetryPolicy()
        //        .InvokeResiliently<JToken>(() =>
        //        {
        //            return WebApiHelper.PostRestJson<JToken>(SiteSettings.BaseApiUrl, route, serializedPayload, _authHeaders);
        //        });
        //}

        //private JToken WordPressDelete(string route, string serializedPayload)
        //{
        //    return Policy
        //        .Handle<RestTimeoutException>()
        //        .WithRetryPolicy()
        //        .InvokeResiliently<JToken>(() =>
        //        {
        //            return WebApiHelper.DeleteRestJson<JToken>(SiteSettings.BaseApiUrl, route, serializedPayload, _authHeaders);
        //        });
        //}

        //public IEnumerable<WhitePaperCMSModel> GetWhitePaperLandingPageIdsByCid(int campaignId, string route, int page = 1)
        //{
        //    Console.WriteLine($"Getting whitepapers|landingpage for CID[{campaignId}], route[{route}]. page[{page}]");

        //    //var whitePaperListRaw = WordPressGet($"/{route}?campaign_id={campaignId}");
        //    var whitePaperListRawResponse = WordPressGetWithResponseHeaders($"/{route}?campaign_id={campaignId}&page={page}");
        //    var whitePaperListRaw = whitePaperListRawResponse.Content;

        //    var idList = new List<WhitePaperCMSModel>();

        //    if (!whitePaperListRaw.HasValues)
        //    {
        //        Console.WriteLine($"No whitepapers|landingpage for CID[{campaignId}], route[{route}].");
        //        return new List<WhitePaperCMSModel>();
        //    }

        //    try
        //    {
        //        if (whitePaperListRawResponse.Headers.ContainsKey("X-WP-TotalPages"))
        //        {
        //            var totalPagesResult = 0;
        //            if (int.TryParse(whitePaperListRawResponse.Headers["X-WP-TotalPages"], out totalPagesResult))
        //            {
        //                if (totalPagesResult != page)
        //                {
        //                    page++;
        //                    idList.AddRange(GetWhitePaperLandingPageIdsByCid(campaignId, route, page));
        //                }
        //            }
        //        }

        //        var whitePaperListArray = JArray.Parse(whitePaperListRaw.ToString());

        //        idList.AddRange(whitePaperListArray.ToList().Select(w =>
        //        {
        //            return new WhitePaperCMSModel
        //            {
        //                CmsId = int.Parse(w["id"]?.ToString()),
        //                WhitepaperId = int.Parse(w["acf"]["whitepaper_id"]?.ToString())
        //            };
        //        }));

        //        return idList;

        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Failed to get whitepapers|landingpage for CID[{campaignId}], route[{route}]. {ex.Message}");
        //        return new List<WhitePaperCMSModel>();
        //    }
        //}
        //public IEnumerable<WhitePaperCMSModel> GetWhitePaperLandingPageById(int wpId, string route, int page = 1)
        //{
        //    Console.WriteLine($"Getting whitepapers|landingpage for wpId[{wpId}]. route[{route}]. page[{page}]");

        //    //var whitePaperListRaw = WordPressGet($"/{route}?campaign_id={campaignId}");
        //    var whitePaperListRawResponse = WordPressGetWithResponseHeaders($"/{route}?whitepaper_id={wpId}&page={page}");
        //    var whitePaperListRaw = whitePaperListRawResponse.Content;

        //    var idList = new List<WhitePaperCMSModel>();

        //    if (!whitePaperListRaw.HasValues)
        //    {
        //        Console.WriteLine($"No whitepapers|landingpage for wpId[{wpId}], route[{route}].");
        //        return new List<WhitePaperCMSModel>();
        //    }

        //    try
        //    {
        //        if (whitePaperListRawResponse.Headers.ContainsKey("X-WP-TotalPages"))
        //        {
        //            var totalPagesResult = 0;
        //            if (int.TryParse(whitePaperListRawResponse.Headers["X-WP-TotalPages"], out totalPagesResult))
        //            {
        //                if (totalPagesResult != page)
        //                {
        //                    page++;
        //                    idList.AddRange(GetWhitePaperLandingPageIdsByCid(wpId, route, page));
        //                }
        //            }
        //        }

        //        var whitePaperListArray = JArray.Parse(whitePaperListRaw.ToString());

        //        idList.AddRange(whitePaperListArray.ToList().Select(w =>
        //        {
        //            return new WhitePaperCMSModel
        //            {
        //                CmsId = int.Parse(w["id"]?.ToString()),
        //                WhitepaperId = int.Parse(w["acf"]["whitepaper_id"]?.ToString())
        //            };
        //        }));

        //        return idList;

        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Failed to get whitepapers|landingpage for wpId[{wpId}], route[{route}]. {ex.Message}");
        //        return new List<WhitePaperCMSModel>();
        //    }
        //}

        //public DeletedWpModel UpdateWhitePaperStatus(int whitePaperId, CmsStatusEnum status, string route, int type)
        //{
        //    var model = new DeletedWpModel();
        //    switch (status)
        //    {
        //        case CmsStatusEnum.Delete:
        //            {
        //                model = DeleteWhitePaper(whitePaperId, route, type);
        //                break;
        //            }
        //        case CmsStatusEnum.Publish:
        //            {

        //                break;
        //            }
        //        default:
        //            break;
        //    }

        //    return model;
        //}
        //public bool CheckLandingPage(WhitePaperCMSModel whitePaper)
        //{
        //    var landingPageCmsInfo = WordPressGet($"/landing-pages?slug={whitePaper.WhitePaperLandingPageId}");
        //    return landingPageCmsInfo.HasValues;
        //}

        //private DeletedWpModel DeleteWhitePaper(int whitePaperId, string route, int type)
        //{
        //    var payload = new WhitePaperUpdateStatusRequestModel
        //    {
        //        Status = "trash"
        //    };
        //    var serializedPayload = JsonConvert.SerializeObject(payload);
        //    var response = WordPressDelete($"{route}/{whitePaperId}", serializedPayload);

        //    if (response == null) { return null; }

        //    if (!response.HasValues)
        //    {
        //        return null;
        //    }

        //    if (response["featured_media"] is null)
        //    {
        //        return null;
        //    }
        //    var featuredMedia = int.Parse(response["featured_media"].ToString());

        //    if (featuredMedia == 0)
        //    {
        //        //if no featuredMedia just return null.
        //        return null;
        //    }

        //    // if type is whitepaper look for lpwp_id
        //    return new DeletedWpModel
        //    {
        //        FeaturedMediaId = int.Parse(response["featured_media"].ToString()),
        //        WhitePaperId = (type == 1) ? int.Parse(response["acf"]["lpwp_id"].ToString()) : int.Parse(response["acf"]["whitepaper_id"].ToString()),
        //        Type = type
        //    };
        //}

        public Dictionary<string, string> GenerateRequestHeaders()
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes($"{SiteSettings.Username}:{SiteSettings.Password}");
            var authToken = System.Convert.ToBase64String(plainTextBytes);
            var cmsHeaders = new Dictionary<string, string>
            {
                { "Authorization", $"Basic {authToken}" }
            };

            _authHeaders = cmsHeaders;
            return cmsHeaders;
        }

        public JToken WordPressGet(string baseapiUrl, string route)
        {
            return Policy
                .Handle<RestTimeoutException>()
                .WithRetryPolicy()
                .InvokeResiliently<JToken>(() =>
                {
                    return WebApiHelper.GetRestDataContent<JToken>(baseapiUrl, route, _authHeaders, true);
                });
        }

        public JToken SearchCampaignByCampaignId(string baseapiUrl, string route)
        {
            return Policy
                .Handle<RestTimeoutException>()
                .WithRetryPolicy()
                .InvokeResiliently<JToken>(() =>
                {
                    return WebApiHelper.GetRestDataContent<JToken>(baseapiUrl, route, _authHeaders, true);
                });
        }

        public JToken GetFormFields(string baseapiUrl, string route)
        {
            return Policy
                .Handle<RestTimeoutException>()
                .WithRetryPolicy()
                .InvokeResiliently<JToken>(() =>
                {
                    return WebApiHelper.GetRestDataContent<JToken>(baseapiUrl, route, _authHeaders, true);
                });
        }

        public JToken WordPressPost(string baseapiUrl, string route, string serializedPayload)
        {
            return Policy
                .Handle<RestTimeoutException>()
                .WithRetryPolicy()
                .InvokeResiliently<JToken>(() =>
                {
                    return WebApiHelper.PostRestJson<JToken>(baseapiUrl, route, serializedPayload, _authHeaders);
                });
        }
    }
}
