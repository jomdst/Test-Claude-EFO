using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Models.ContentHub;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Contact;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PostmarkDotNet.Model;
using StackExchange.Redis;
using System.Diagnostics;
using System.Reactive.Concurrency;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Web;
using static Amazon.Lambda.SQSEvents.SQSEvent;
using static System.Net.Mime.MediaTypeNames;

namespace EFO.LD.Handlers.WPSubmission.Handlers
{

    public interface IWPSubmissionHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class WPSubmissionHandler : IWPSubmissionHandler
    {
        private readonly IMapper _mapper;

        AmazonSQSClient _client;
        private readonly EfoSettings _efoSettings;

        private readonly IEfoService _efoService;
        private readonly ISQSPublisher _sqsPublisher;
        private readonly IContactGateway _contactGateway;
        private readonly IWordPressGateway _wordPressGateway;
        private readonly ICampaignRepository _campaignRepository;
        private readonly ICampaignService _campaignService;
        private readonly IAdestraRepository _adestraRepository;

        public WPSubmissionHandler(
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

            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);

            if (!string.IsNullOrWhiteSpace(_efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(_efoSettings.SecretKey) && !string.IsNullOrEmpty(_efoSettings.SessionToken))
            {
                _client = new AmazonSQSClient(_efoSettings.AccessKey, _efoSettings.SecretKey, _efoSettings.SessionToken, region);
            }
            else
            {
                _client = new AmazonSQSClient(region);
            }
        }

        public Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm)
        {
            try
            {
                Stopwatch stopWatch = new Stopwatch();
                stopWatch.Start();

                Console.WriteLine($"Start Time Processing Adestra Submission. MesssageId: {record.MessageId}");

                var message = JsonConvert.DeserializeObject<EntryResultModel>(record.Body);

                if (!message.FormId.HasValue || message.FormId.Value == 0)
                {
                    Console.WriteLine($"Error. Invalid message. FormId: {(message.FormId.HasValue ? message.FormId.Value : 0)}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }
                else
                {

                    var wpSetting = _adestraRepository.GetLatestWPSetting();

                    // check if is convertr is enabled
                    if (wpSetting != null)
                    {
                        // check if convertr is enabled
                        if (wpSetting.IsConvertrEnabled.HasValue && wpSetting.IsConvertrEnabled.Value)
                        {
                            // add asset download if dont exist
                            if (string.IsNullOrEmpty(message.AssetDownloaded))
                            {
                                var payload = new ContentHubListRequestModel()
                                {
                                    CampaignId = message.CampaignId,
                                    Pagination = new Core.Models.Base.PaginationModel()
                                    {
                                        Take = 1000,
                                        Skip = 0
                                    }
                                };

                                var whitePapers = _contactGateway.GetWhitePaperTitleByCampaignId(payload);

                                //item.LinkUrl = "https://sqa.theenterpriseguide.com/whitepaper/keeping-employee-records-everything-you-need-to-know-4";

                                if (whitePapers.Data.Items.Any() && !string.IsNullOrEmpty(message.LinkUrl))
                                {
                                    var url = message.LinkUrl.Split("whitepaper/");

                                    Console.WriteLine($"Current Url: [{message.LinkUrl}]");
                                    Console.WriteLine($"Split Url: [{url[1]}]");

                                    WhitePaperListingModel campaign = null;

                                    foreach (var whitePaper in whitePapers.Data.Items)
                                    {
                                        var title = RemoveSpecialCharacters(whitePaper.Title).ToLower();

                                        var linkUrl = RemoveSpecialCharacters(url[1]).ToLower();

                                        if (linkUrl.Contains(title))
                                        {
                                            campaign = whitePapers.Data.Items.Where(w => w.WhitePaperId == whitePaper.WhitePaperId).FirstOrDefault();
                                            break;
                                        }
                                    }

                                    if (campaign != null)
                                    {
                                        message.AssetDownloaded = campaign.Title;
                                    }

                                    //if (message.FormId.HasValue && message.FormId.Value == 0 && campaign != null)
                                    //{
                                    //    int siteId = 0;

                                    //    if (message.LinkUrl.ToLower().Contains(SiteConstants.ST))
                                    //    {
                                    //        siteId = 1;
                                    //    }

                                    //    if (message.LinkUrl.ToLower().Contains(SiteConstants.EG))
                                    //    {
                                    //        siteId = 2;
                                    //    }

                                    //    if (message.LinkUrl.ToLower().Contains(SiteConstants.TTI))
                                    //    {
                                    //        siteId = 3;
                                    //    }

                                    //    // api call GetLandingPageListing

                                    //    var landingPageListing = new LandingPageListingRequestModel()
                                    //    {
                                    //        SiteId = siteId,
                                    //        CampaignId = message.CampaignId,
                                    //        WhitePaperId = campaign.WhitePaperId,
                                    //        LandingPageId = campaign.LandingPages.Select(s => s.LandingPageId).FirstOrDefault()
                                    //    };

                                    //    var landingPage = _contactGateway.GetLandingPageListing(landingPageListing);

                                    //    if (landingPage != null)
                                    //    {

                                    //        var whitePaperUrl = JsonConvert.DeserializeObject<JToken>(landingPage.DDGLinksJson);

                                    //        var urls = whitePaperUrl.ToObject<List<Formlinks>>();

                                    //        if (urls.Any())
                                    //        {
                                    //            var httpFormId = HttpUtility.ParseQueryString(urls.FirstOrDefault().Url).Get("frm");

                                    //            if (httpFormId != null)
                                    //            {
                                    //                if (httpFormId == urls.FirstOrDefault().FormId.ToString())
                                    //                {
                                    //                    message.FormId = urls.FirstOrDefault().FormId;
                                    //                }
                                    //                else
                                    //                {
                                    //                    message.FormId = Int32.Parse(httpFormId);
                                    //                }
                                    //            }
                                    //            else
                                    //            {
                                    //                message.FormId = urls.FirstOrDefault().FormId;
                                    //            }
                                    //        }
                                    //        else
                                    //        {
                                    //            Console.WriteLine($"No url to parse formid");
                                    //        }

                                    //    }
                                    //}
                                }

                                /**

                                // no formid not yet sync in CH. get formid in convertr thru api call
                                if (message.FormId.HasValue && message.FormId.Value == 0)
                                {
                                    var formIds = _efoService.GetFormIds(message.CampaignId);

                                    if (formIds.Any())
                                    {
                                        // default add
                                        message.FormId = formIds.FirstOrDefault();

                                        if (formIds.Count() > 1)
                                        {
                                            // loop to get multiple form_id except index 0

                                            foreach (var formIdItem in formIds.Skip(1))
                                            {

                                                var multipleFormIdData = new EntryResultModel()
                                                {
                                                    CampaignId = message.CampaignId,
                                                    Email = message.Email,
                                                    AssetDownloaded = message.AssetDownloaded,
                                                    PublisherCreatedDate = message.PublisherCreatedDate,
                                                    LinkUrl = message.LinkUrl,
                                                    FormId = formIdItem
                                                };

                                                multipleFormIdData.JsonResult = JsonConvert.SerializeObject(multipleFormIdData);

                                                // add the duplicate form id with same record
                                                this.ProcessSubmission(multipleFormIdData);
                                            }
                                        }
                                    }
                                } **/
                            }
                        }
                    }

                    this.ProcessSubmission(message);

                    DeleteMessage(record.ReceiptHandle);
                }

                TimeSpan ts = stopWatch.Elapsed;

                stopWatch.Stop();

                // Format and display the TimeSpan value
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

                Console.WriteLine($"Done Processing Adestra Events: {elapsedTime}");

            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
                MetricUtils.RecordCounter(MetricConstants.UNHANDLED_ERROR);
            }

            return Task.CompletedTask;
        }

        private void ProcessSubmission(EntryResultModel message)
        {
            var submissionDto = new EFOSubmissionDto();

            var request = new GetEfoSubmissionRequestModel()
            {
                CampaignId = message.CampaignId,
                Email = message.Email,
                FormId = message.FormId ?? 0,
            };

            var submissionData = _efoService.GetEfoSubmission(request).GetAwaiter().GetResult();

            if (submissionData == null || (submissionData != null && !submissionData.IsProcessed && !(submissionData.IsNotInContactDB ?? false)))
            {
                if (submissionData == null)
                {
                    submissionDto = new EFOSubmissionDto()
                    {
                        CampaignId = message.CampaignId,
                        Email = message.Email,
                        SubmissionJsonResult = message.JsonResult.ToString().Trim(),
                        FormId = message.FormId ?? 0,
                        PublisherCreatedDate = message.PublisherCreatedDate,
                        UpdatedBy = 1,
                        CreatedBy = 1,
                        IsNotInContactDB = false,
                        IsProcessed = false
                    };
                }
                else
                {
                    submissionDto = _mapper.Map<EFOSubmissionDto>(submissionData);
                    submissionDto.SubmissionJsonResult = message.JsonResult.ToString().Trim();
                    submissionDto.PublisherCreatedDate = message.PublisherCreatedDate;
                    submissionDto.FormId = message.FormId ?? 0;
                    submissionDto.CampaignId = message.CampaignId;
                    submissionDto.Email = message.Email;
                    submissionDto.IsProcessed = false;
                    submissionDto.IsNotInContactDB = false;
                }

                var submissionDataPayload = JsonConvert.SerializeObject(submissionDto);

                Console.WriteLine($"Entry Payload: {submissionDataPayload}");

                var submission = _efoService.UpsertSubmission(submissionDto).GetAwaiter().GetResult();

                if (!submission.HasErrors && submission.Data != null)
                {
                    Console.WriteLine($"Successfully Inserted EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                    // TODO: CALL John Wallace API
                    var contactPayload = new EFO.LD.Core.Models.Contact.ContactRequestModel
                    {
                        Email = submission.Data.Email,
                        CampaignId = submission.Data.CampaignId
                    };

                    //var contact = _contactGateway.GetContactByCidAndEmail(contactPayload);

                    var tableExist = _campaignService.TableExists(contactPayload.CampaignId.ToString());

                    if (tableExist.Data.Success)
                    {
                        Console.WriteLine($"Table exist. cid_{submission.Data.CampaignId}");

                        var contact = _campaignService.GetContactByCIDAndEmail(contactPayload.CampaignId.ToString(), contactPayload.Email);

                        if (contact != null && contact.Contact != null)
                        {
                            var contactData = JsonConvert.DeserializeObject<ContactModel>(contact.Contact);

                            submission.Data.ContactJsonResult = contact.Contact;
                            submission.Data.FirstName = contactData.FirstName;
                            submission.Data.LastName = contactData.LastName;
                            submission.Data.Address = contactData.Address;
                            submission.Data.City = contactData.City;
                            submission.Data.Country = contactData.Country;
                            submission.Data.PostCode = contactData.PostCode;
                            submission.Data.Telephone = contactData.Telephone;
                            submission.Data.CompanyName = contactData.CompanyName;
                            submission.Data.CompanySize = contactData.CompanySize;
                            submission.Data.CompanyRevenue = contactData.CompanyRevenue;
                            submission.Data.Industry = contactData.Industry;
                            submission.Data.JobTitle = contactData.JobTitle;
                            submission.Data.JobLevel = contactData.JobLevel;
                            submission.Data.LinkedInUrl = contactData.LinkedInUrl;
                            submission.Data.IsNotInContactDB = false;
                            submission.Data.IsProcessed = false;

                            // Update data of this submission entry

                            var contactDataPayload = JsonConvert.SerializeObject(submission.Data);

                            Console.WriteLine($"Contact Payload: {contactDataPayload}");

                            var updateSubmission = _efoService.UpsertSubmission(submission.Data).GetAwaiter().GetResult();

                            if (updateSubmission.HasErrors)
                            {
                                Console.WriteLine($"Error in updating using contact api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                            }
                            else
                            {
                                Console.WriteLine($"Successfully Updated EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                                // Publish to SQS

                                var payload = new EFOSubmissionEntryModel()
                                {
                                    CampaignId = updateSubmission.Data.CampaignId,
                                    FormId = updateSubmission.Data.FormId,
                                    Email = updateSubmission.Data.Email
                                };

                                _efoService.PublishSubmissionEntry(payload).GetAwaiter().GetResult();

                                Console.WriteLine($"Successfully published efo submission entry CampaignId : {updateSubmission.Data.CampaignId} Email: {updateSubmission.Data.Email} FormId: {submission.Data.FormId}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"No Contact API Result. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                            submission.Data.IsNotInContactDB = true;

                            var updateSubmission = _efoService.UpsertSubmission(submission.Data).GetAwaiter().GetResult();

                            if (updateSubmission.HasErrors)
                            {
                                Console.WriteLine($"Error in updating using contact api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                            }
                            else
                            {
                                Console.WriteLine($"Successfully Updated EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Table dont exist. cid_{submission.Data.CampaignId}");

                        Console.WriteLine($"No Contact API Result. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                        submission.Data.IsNotInContactDB = true;

                        var updateSubmission = _efoService.UpsertSubmission(submission.Data).GetAwaiter().GetResult();

                        if (updateSubmission.HasErrors)
                        {
                            Console.WriteLine($"Error in updating using contact api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                        }
                        else
                        {
                            Console.WriteLine($"Successfully Updated EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Error in updating dynamodb using Wordpress api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                }
            }
            else
            {
                if (submissionData.IsProcessed)
                {
                    Console.WriteLine($"Entry skipped, it was previously processed. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
                }
                if (submissionData.IsNotInContactDB ?? false)
                {
                    Console.WriteLine($"Entry skipped, it is flagged as No Contact API Result. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
                }
                else
                {
                    Console.WriteLine($"Entry skipped. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
                }
            }

            Console.WriteLine($"Campaign entry is processed. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
        }
        private List<EntryResultModel> EntriesParseData(List<JToken> tokens)
        {
            var response = new List<EntryResultModel>();
            foreach(var token in tokens)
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

                                //        foreach(var whitePaper in whitePapers.Data.Items)
                                //        {
                                //            var title = RemoveSpecialCharacters(whitePaper.Title).ToLower();

                                //            var linkUrl = RemoveSpecialCharacters(url[1]).ToLower();

                                //            if(title.Contains(linkUrl))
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

                                //                if(urls.Any())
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

                                //                foreach(var formIdItem in formIds.Skip(1))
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

            if(!string.IsNullOrEmpty(title))
            {
                response = Regex.Replace(title, @"[^a-zA-Z\d]", string.Empty);
            }

            return response;
        }

        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _efoSettings.AdestraQueueUrl,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Successfully deleted message. ReceiptID: {receiptHandle}");
        }
    }
}
