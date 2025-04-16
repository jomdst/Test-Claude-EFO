using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.ContentHub;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models;
using EFO.LD.Core.Settings;
using EFO.LD.Gateways.Contact;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using EFO.LD.Core.Enums;

namespace EFO.LD.Handlers.WPDistributor.Handlers
{
    public interface IWPDistributorHandler : IHandler
    {
        Task Handle(Func<string, string> resetAlarm);
    }

    public class WPDistributorHandler : IWPDistributorHandler
    {
        private readonly IMapper _mapper;

        private readonly EfoSettings _efoSettings;

        private readonly IEfoService _efoService;
        private readonly ISQSPublisher _sqsPublisher;
        private readonly IContactGateway _contactGateway;
        private readonly IWordPressGateway _wordPressGateway;
        private readonly ICampaignRepository _campaignRepository;
        private readonly ICampaignService _campaignService;
        private readonly IAdestraRepository _adestraRepository;

        public WPDistributorHandler(
            IMapper mapper,
            EfoSettings efoSettings,
            IEfoService efoService,
            ISQSPublisher sqsPublisher,
            IContactGateway contactGateway,
            IWordPressGateway wordPressGateway,
            ICampaignRepository campaignRepository,
            ICampaignService campaignService,
            IAdestraRepository adestraRepository
            )
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _efoService = efoService;
            _sqsPublisher = sqsPublisher;
            _contactGateway = contactGateway;
            _wordPressGateway = wordPressGateway;
            _campaignRepository = campaignRepository;
            _campaignService = campaignService;
            _adestraRepository = adestraRepository;
        }

        public Task Handle(Func<string, string> resetAlarm)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            var entries = new List<JToken>();

            var submissionTime = DateTime.Now;

            var getLatestWPSettings = _adestraRepository.GetLatestWPSetting();

            if (getLatestWPSettings != null)
            {
                var timeInSeconds = getLatestWPSettings.EntryPayloadInSeconds.Value;

                var campaignId = getLatestWPSettings.CampaignId;

                Console.WriteLine($"Check if theres a Submission Entry: {submissionTime} Trigger EntryPayloadInSeconds: {_efoSettings.EntryPayloadInSeconds}");

                if(getLatestWPSettings.STEnabled.HasValue && getLatestWPSettings.STEnabled.Value)
                {
                    var submissionDataST = _efoService.GetEntries((int)SitesEnum.ST, timeInSeconds, campaignId);

                    if (submissionDataST != null)
                    {
                        entries.Add(submissionDataST);

                        Console.WriteLine($"Submission Data for ST {submissionDataST}");
                    }
                    else
                    {
                        Console.WriteLine($"No Submission for ST. This time {submissionTime}");
                    }
                }

                if (getLatestWPSettings.EGEnabled.HasValue && getLatestWPSettings.EGEnabled.Value)
                {
                    var submissionDataEG = _efoService.GetEntries((int)SitesEnum.EG, timeInSeconds, campaignId);

                    if (submissionDataEG != null)
                    {
                        entries.Add(submissionDataEG);

                        Console.WriteLine($"Submission Data for EG {submissionDataEG}");
                    }
                    else
                    {
                        Console.WriteLine($"No Submission for EG. This time {submissionTime}");
                    }
                }

                if (getLatestWPSettings.TTIEnabled.HasValue && getLatestWPSettings.TTIEnabled.Value)
                {
                    var submissionDataTTI = _efoService.GetEntries((int)SitesEnum.TTI, timeInSeconds, campaignId);

                    if (submissionDataTTI != null)
                    {
                        entries.Add(submissionDataTTI);

                        Console.WriteLine($"Submission Data for TTI {submissionDataTTI}");
                    }
                    else
                    {
                        Console.WriteLine($"No Submission for TTI. This time {submissionTime}");
                    }
                }

                if (entries != null)
                {
                    var results = this.EntriesParseData(entries);

                    foreach (var entry in results)
                    {
                        if (entry != null)
                        {
                            _efoService.PublishEfoEntry(entry).GetAwaiter().GetResult();

                            Console.WriteLine($"Published : {entry.CampaignId} {entry.FormId} {entry.Email} {entry.JsonResult}");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("No WPSettings");
            }

            TimeSpan ts = stopWatch.Elapsed;

            stopWatch.Stop();

            // Format and display the TimeSpan value
            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done Processing All wordpress result: {elapsedTime}");

            return Task.CompletedTask;
        }

        private List<EntryResultModel> EntriesParseData(List<JToken> tokens)
        {
            var response = new List<EntryResultModel>();

            foreach (var token in tokens)
            {
                var values = token.ToList();

                foreach (var innerValues in values)
                {
                    var fieldValues = innerValues.ToList();

                    int campaignId = Int32.Parse(innerValues.Path);

                    foreach (var field in fieldValues)
                    {

                        var items = field.ToObject<List<EntryResultModel>>();

                        if (items.Any())
                        {

                            foreach (var item in items)
                            {
                                item.CampaignId = campaignId;

                                if (!item.PublisherCreatedDate.HasValue)
                                {
                                    item.PublisherCreatedDate = DateTime.UtcNow;
                                }

                                // add asset download if dont exist
                                //if (string.IsNullOrEmpty(item.AssetDownloaded))
                                //{
                                //    var payload = new ContentHubListRequestModel()
                                //    {
                                //        CampaignId = item.CampaignId,
                                //        Pagination = new Core.Models.Base.PaginationModel()
                                //        {
                                //            Take = 1000,
                                //            Skip = 0
                                //        }
                                //    };

                                //    var whitePapers = _contactGateway.GetWhitePaperTitleByCampaignId(payload);

                                //    //item.LinkUrl = "https://sqa.theenterpriseguide.com/whitepaper/keeping-employee-records-everything-you-need-to-know-4";

                                //    if (whitePapers.Data.Items.Any() && !string.IsNullOrEmpty(item.LinkUrl))
                                //    {
                                //        var url = item.LinkUrl.Split("whitepaper/");

                                //        Console.WriteLine($"Current Url: [{item.LinkUrl}]");
                                //        Console.WriteLine($"Split Url: [{url[1]}]");

                                //        WhitePaperListingModel campaign = null;

                                //        foreach (var whitePaper in whitePapers.Data.Items)
                                //        {
                                //            var title = RemoveSpecialCharacters(whitePaper.Title).ToLower();

                                //            var linkUrl = RemoveSpecialCharacters(url[1]).ToLower();

                                //            if (title.Contains(linkUrl))
                                //            {
                                //                campaign = whitePapers.Data.Items.Where(w => w.WhitePaperId == whitePaper.WhitePaperId).FirstOrDefault();
                                //                break;
                                //            }
                                //        }

                                //        if (campaign != null)
                                //        {
                                //            item.AssetDownloaded = campaign.Title;
                                //        }

                                //        if (item.FormId.HasValue && item.FormId.Value == 0 && campaign != null)
                                //        {
                                //            int siteId = 0;

                                //            if (item.LinkUrl.ToLower().Contains(SiteConstants.ST))
                                //            {
                                //                siteId = 1;
                                //            }

                                //            if (item.LinkUrl.ToLower().Contains(SiteConstants.EG))
                                //            {
                                //                siteId = 2;
                                //            }

                                //            if (item.LinkUrl.ToLower().Contains(SiteConstants.TTI))
                                //            {
                                //                siteId = 3;
                                //            }

                                //            // api call GetLandingPageListing

                                //            var landingPageListing = new LandingPageListingRequestModel()
                                //            {
                                //                SiteId = siteId,
                                //                CampaignId = item.CampaignId,
                                //                WhitePaperId = campaign.WhitePaperId,
                                //                LandingPageId = campaign.LandingPages.Select(s => s.LandingPageId).FirstOrDefault()
                                //            };

                                //            var landingPage = _contactGateway.GetLandingPageListing(landingPageListing);

                                //            if (landingPage != null)
                                //            {

                                //                var whitePaperUrl = JsonConvert.DeserializeObject<JToken>(landingPage.DDGLinksJson);

                                //                var urls = whitePaperUrl.ToObject<List<Formlinks>>();

                                //                if (urls.Any())
                                //                {
                                //                    var httpFormId = HttpUtility.ParseQueryString(urls.FirstOrDefault().Url).Get("frm");

                                //                    if (httpFormId != null)
                                //                    {
                                //                        if (httpFormId == urls.FirstOrDefault().FormId.ToString())
                                //                        {
                                //                            item.FormId = urls.FirstOrDefault().FormId;
                                //                        }
                                //                        else
                                //                        {
                                //                            item.FormId = Int32.Parse(httpFormId);
                                //                        }
                                //                    }
                                //                    else
                                //                    {
                                //                        item.FormId = urls.FirstOrDefault().FormId;
                                //                    }
                                //                }
                                //                else
                                //                {
                                //                    Console.WriteLine($"No url to parse formid");
                                //                }

                                //            }
                                //        }
                                //    }

                                //    // no formid not yet sync in CH. get formid in convertr thru api call
                                //    if (item.FormId.HasValue && item.FormId.Value == 0)
                                //    {
                                //        var formIds = _efoService.GetFormIds(item.CampaignId);

                                //        if (formIds.Any())
                                //        {
                                //            // default add
                                //            item.FormId = formIds.FirstOrDefault();

                                //            if (formIds.Count() > 1)
                                //            {
                                //                // loop to get multiple form_id except index 0

                                //                foreach (var formIdItem in formIds.Skip(1))
                                //                {

                                //                    var multipleFormIdData = new EntryResultModel()
                                //                    {
                                //                        CampaignId = item.CampaignId,
                                //                        Email = item.Email,
                                //                        AssetDownloaded = item.AssetDownloaded,
                                //                        PublisherCreatedDate = item.PublisherCreatedDate,
                                //                        LinkUrl = item.LinkUrl,
                                //                        FormId = formIdItem
                                //                    };

                                //                    multipleFormIdData.JsonResult = JsonConvert.SerializeObject(multipleFormIdData);

                                //                    // add the duplicate form id with same record
                                //                    response.Add(multipleFormIdData);
                                //                }
                                //            }
                                //        }
                                //    }
                                //}

                                item.JsonResult = JsonConvert.SerializeObject(item);
                            }

                            response.AddRange(items);
                        }
                    }
                }
            }

            return response;
        }

        private string RemoveSpecialCharacters(string title)
        {
            var response = string.Empty;

            if (!string.IsNullOrEmpty(title))
            {
                response = Regex.Replace(title, @"[^a-zA-Z\d]", string.Empty);
            }

            return response;
        }

    }
}
