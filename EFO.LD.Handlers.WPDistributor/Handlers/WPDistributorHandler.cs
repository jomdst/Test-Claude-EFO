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
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;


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
        private readonly ILeadReprocessingRepository _leadReprocessingRepository;

        public WPDistributorHandler(
            IMapper mapper,
            EfoSettings efoSettings,
            IEfoService efoService,
            ISQSPublisher sqsPublisher,
            IContactGateway contactGateway,
            IWordPressGateway wordPressGateway,
            ICampaignRepository campaignRepository,
            ICampaignService campaignService,
            IAdestraRepository adestraRepository,
            ILeadReprocessingRepository leadReprocessingRepository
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
            _leadReprocessingRepository = leadReprocessingRepository;
        }

        public Task Handle(Func<string, string> resetAlarm)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            var entries = new List<JToken>();

            var submissionTime = DateTime.Now;

            var results = new List<EntryResultModel>();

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

                if (getLatestWPSettings.IsReprocessedEnabled.HasValue && getLatestWPSettings.IsReprocessedEnabled.Value)
                {
                    var paginationDto = new PaginationDto()
                    {
                        IncludeTotal = true
                    };

                    int fetchSize = getLatestWPSettings.ReprocessedFetchSize.HasValue ? getLatestWPSettings.ReprocessedFetchSize.Value : 25;
                    int maxSize = getLatestWPSettings.ReprocessedMaxSize.HasValue ? getLatestWPSettings.ReprocessedMaxSize.Value : 100;
                    int pagination = 0;
                    int skip = 0;

                    do
                    {
                        skip = fetchSize * pagination;

                        paginationDto.Take = fetchSize;
                        paginationDto.Skip = skip;

                        var reprocessedLeads = _leadReprocessingRepository.GetUnprocessedLeads(paginationDto);

                        if (reprocessedLeads.Items.Any())
                        {
                            results.AddRange(ReprocessedParseData(reprocessedLeads.Items.ToList()));
                        }
                        else
                        {
                            // no  result
                            break;
                        }

                        pagination++;

                    } while (skip <= maxSize);

                }

                if (entries != null)
                {
                    results = this.EntriesParseData(entries);

                    foreach (var entry in results)
                    {
                        if (entry != null)
                        {
                            _efoService.PublishEfoEntry(entry).GetAwaiter().GetResult();

                            Console.WriteLine($"Published : {entry.CampaignId} {entry.FormId} {entry.Email} {entry.JsonResult}");

                            if (entry.IsReprocessedLead.HasValue && !entry.IsReprocessedLead.Value)
                            {
                                Console.WriteLine($"Lead is for reprocessed - {entry.Email} {entry.CampaignId} {entry.FormId}");

                                // update this record set IsReprocessedLead = true
                                var processedLead = _leadReprocessingRepository.ProcessedLead(entry.Email, entry.CampaignId, entry.FormId.Value);

                                if (processedLead != null)
                                {
                                    Console.WriteLine($"{entry.Email} {entry.CampaignId} {entry.FormId} - Set reprocessed lead: True");
                                }
                                else
                                {
                                    Console.WriteLine($"Error Setting reprocessed lead: True {entry.Email} {entry.CampaignId} {entry.FormId}");
                                }
                            }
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

        private List<EntryResultModel> ReprocessedParseData(List<LeadReprocessingDto> leads)
        {
            var response = new List<EntryResultModel>();

            if (leads.Any())
            {
                foreach (var record in leads)
                {
                    var item = new EntryResultModel();

                    item.Email = record.Email;
                    item.CampaignId = record.CampaignId.Value;
                    item.FormId = record.FormId.Value;
                    item.PublisherCreatedDate = record.PublisherCreatedDate;
                    item.LinkUrl = record.LinkUrl;
                    item.Cq1Response = record.Cq1Response;
                    item.Cq2Response = record.Cq2Response;
                    item.IsReprocessedLead = record.IsReprocessed;

                    item.JsonResult = JsonConvert.SerializeObject(item);

                    response.Add(item);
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
