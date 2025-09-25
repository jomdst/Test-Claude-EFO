using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
using Amazon.SQS.Model;
using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Spreadsheet;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Formidable;
using EFO.LD.Core.Models.LeadAutoUpload;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PostmarkDotNet.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace EFO.LD.Service
{
    public class AdestraService : IAdestraService
    {
        IMapper _mapper;
        private readonly EfoSettings _efoSettings;
        private readonly ICmsSiteListSettings _siteListSettings;
        private readonly IAdestraGateway _adestraGateway;
        private readonly IWordPressGateway _wordPressGateway;
        private readonly IAdestraRepository _adestraRepository;
        private readonly ISQSPublisher _sqsPublisher;

        public AdestraService(
            IMapper mapper,
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IWordPressGateway wordPressGateway,
            IAdestraRepository adestraRepository,
            ISQSPublisher sqsPublisher)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _wordPressGateway = wordPressGateway;
            _adestraRepository = adestraRepository;
            _sqsPublisher = sqsPublisher;
        }

        public AdestraContactResponseModel GetContactByContactId(int contactId)
        {
            var response = new AdestraContactResponseModel();

            var errorList = new List<string>();

            var contact = _adestraGateway.GetContactByContactId(contactId);

            if (contact != null)
            {
                response.Data.Items = contact;
            }
            else
            {
                errorList.Add("No result");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public AdestraSearchResponseModel GetEvents(AdestraEventSearchRequestModel request)
        {
            var response = new AdestraSearchResponseModel();

            var errorList = new List<string>();

            var events = _adestraGateway.GetEvents(request);

            if (events.Events.Any())
            {
                response.Data.Items = events.Events;
                response.Data.Count = events.Events.Count();
            }
            else
            {
                errorList.Add("No result");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public AdestraConfigurationResponseModel GetLatestConfiguration()
        {
            var response = new AdestraConfigurationResponseModel();

            var errorList = new List<string>();

            var adestra = _adestraRepository.GetLatestConfiguration();

            if (adestra != null)
            {
                response.Data.Items = _mapper.Map<AdestraConfigurationModel>(adestra);
            }
            else
            {
                errorList.Add("No result");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public AdestraConfigurationResponseModel CreateConfig(AdestraConfigurationModel request)
        {
            var response = new AdestraConfigurationResponseModel();

            var errorList = new List<string>();

            var dtopMap = _mapper.Map<AdestraConfigurationDto>(request);

            if (dtopMap != null)
            {
                dtopMap.IsDeleted = false;

                var adestra = _adestraRepository.CreateConfiguration(dtopMap);

                if (adestra != null)
                {
                    response.Data.Items = _mapper.Map<AdestraConfigurationModel>(adestra);
                }
                else
                {
                    errorList.Add("Error added configuration");
                }
            }
            else
            {
                errorList.Add("Bad request");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public StringResponseModel SearchCampaignByCampaignId(int campaignId)
        {
            var response = new StringResponseModel();

            var errorList = new List<string>();

            JToken formId = null;

            formId = _wordPressGateway.SearchCampaignByCampaignId(_efoSettings.STWordpressUrl, $"custom/v1/forms/search/?name={campaignId}");

            if (formId != null)
            {
                formId = _wordPressGateway.SearchCampaignByCampaignId(_efoSettings.EGWordpressUrl, $"custom/v1/forms/search/?name={campaignId}");
            }

            if (formId != null)
            {
                response.Data.Result = formId.ToString();
            }
            else
            {
                errorList.Add($"CampaignId: [{campaignId}] dont exist");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public IEnumerable<FormidableFieldModel> GetFormFields(int formId)
        {
            IEnumerable<FormidableFieldModel> response = Enumerable.Empty<FormidableFieldModel>();

            var result = _wordPressGateway.GetFormFields(_efoSettings.STWordpressUrl, $"frm/v2/forms/{formId}/fields");

            if (result == null)
            {
                result = _wordPressGateway.GetFormFields(_efoSettings.EGWordpressUrl, $"frm/v2/forms/{formId}/fields");
            }

            var fields = FormidableFormsHelper.MapFormidableFields(result);

            if (fields.Any())
            {
                response = fields;
            }

            return response;
        }

        public BoolResponseModel PostToWordpress(PostFieldModel request)
        {
            var response = new BoolResponseModel();

            var errorList = new List<string>();

            string sites = SiteConstants.ST;

            var result = _wordPressGateway.GetFormFields(_efoSettings.STWordpressUrl, $"frm/v2/forms/{request.FormId}/fields");

            if (result == null)
            {
                result = _wordPressGateway.GetFormFields(_efoSettings.EGWordpressUrl, $"frm/v2/forms/{request.FormId}/fields");
                sites = SiteConstants.EG;

            }

            var fields = FormidableFormsHelper.MapFormidableFields(result);

            if (fields.Any())
            {

                var payload = PropertyHelper.GetObjectJson(request, Convert.ToInt32(request.FormId));

                if (payload != null)
                {
                    var serializedPayload = JsonConvert.SerializeObject(payload);

                    if (!string.IsNullOrEmpty(serializedPayload))
                    {
                        JToken published = null;

                        if (sites == SiteConstants.ST)
                        {
                            _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 1);
                            _wordPressGateway.GenerateRequestHeaders();
                            published = _wordPressGateway.WordPressPost(_efoSettings.STWordpressUrl, "frm/v2/entries", serializedPayload);
                        }
                        else
                        {
                            _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 2);
                            _wordPressGateway.GenerateRequestHeaders();
                            published = _wordPressGateway.WordPressPost(_efoSettings.EGWordpressUrl, "frm/v2/entries", serializedPayload);
                        }
                    }
                }
            }
            else
            {
                errorList.Add("No result");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public async Task PublishAdestraEntry(AdestraEntryModel adestraEntry)
        {
            try
            {
                var serialized = JsonConvert.SerializeObject(adestraEntry);

                var req = new SendMessageRequest();
                req.QueueUrl = _efoSettings.AdestraQueueUrl;
                req.MessageBody = serialized;

                LogUtils.LogInfo($"Publishing: {serialized}");
                await _sqsPublisher.PublishMessage(req);

                LogUtils.LogInfo($"Successfully published Adestra entry.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task PublishAdestraDLQEntry(AdestraEntryModel adestraEntry)
        {
            try
            {
                var serialized = JsonConvert.SerializeObject(adestraEntry);

                var req = new SendMessageRequest();
                req.QueueUrl = _efoSettings.AdestraDLQUrl;
                req.MessageBody = serialized;

                LogUtils.LogInfo($"Publishing: {serialized}");
                await _sqsPublisher.PublishMessage(req);

                LogUtils.LogInfo($"Successfully published Adestra DLQ entry.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task SQSQueue(string queueUrl, string serializedBody)
        {
            try
            {
                var req = new SendMessageRequest();
                req.QueueUrl = queueUrl;
                req.MessageBody = serializedBody;

                LogUtils.LogInfo($"Publishing: {serializedBody}");
                await _sqsPublisher.PublishMessage(req);

                LogUtils.LogInfo($"Successfully published to {queueUrl}.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public AdestraEventDto GetItemClickEvent(int workspaceId, int campaignId, int launchId, int contactId, long leadsListItemId)
        {
            // get event from adestra
            AdestraEventSearchModel adestraEventSearchModel = FindItemClickEvent(workspaceId, campaignId, launchId, contactId);

            if (adestraEventSearchModel != null)
            {
                // save to adestra events table
                var adestraEventModel = _adestraRepository.CreateOrUpdateAdestraEvent(new AdestraEventDto
                {
                    Id = adestraEventSearchModel.Id,
                    LeadListItemId = leadsListItemId,
                    WorkspaceId = workspaceId,
                    CampaignId = campaignId,
                    LaunchId = adestraEventSearchModel.LaunchId,
                    ContactId = adestraEventSearchModel.ContactId,
                    EventType = adestraEventSearchModel.Type,
                    TimeStamp = adestraEventSearchModel.TimeStamp,
                    LinkUrl = adestraEventSearchModel.LinkUrl,
                    IsDeleted = false
                });

                // update launchid of adestralistitem
                var leadsListItem = _adestraRepository.GetLeadsListItem(leadsListItemId);
                if (leadsListItem != null && leadsListItem.LaunchId != adestraEventSearchModel.LaunchId)
                {
                    leadsListItem.LaunchId = adestraEventSearchModel.LaunchId;
                    _adestraRepository.UpdateLeadsListItem(leadsListItem);
                }
                else
                {
                    LogUtils.LogERROR($"Unable to find and update LeadsListItemId:[{leadsListItemId}]");
                }

                return adestraEventModel;
            }
            else
            {
                LogUtils.LogERROR($"Unable to find click event for WorkspaceId:[{workspaceId}] CampaignId:[{campaignId}], LaunchId:[{launchId}], ContactId:[{contactId}] LeadsListItemId:[{leadsListItemId}]");
            }

            return null;
        }

        public List<AdestraEventDto> GetItemClickEventList(int workspaceId, int campaignId, int launchId, int contactId, long leadsListItemId)
        {
            List<AdestraEventDto> response = new List<AdestraEventDto>();

            // get event from adestra both cq1 and cq2
            List<AdestraEventSearchModel> adestraEventSearchListModel = FindItemClickEventList(workspaceId, campaignId, launchId, contactId);

            if (adestraEventSearchListModel.Any())
            {
                foreach(var evnt in adestraEventSearchListModel)
                {
                    // save to adestra events table
                    var adestraEventModel = _adestraRepository.CreateOrUpdateAdestraEvent(new AdestraEventDto
                    {
                        Id = evnt.Id,
                        LeadListItemId = leadsListItemId,
                        WorkspaceId = workspaceId,
                        CampaignId = campaignId,
                        LaunchId = evnt.LaunchId,
                        ContactId = evnt.ContactId,
                        EventType = evnt.Type,
                        TimeStamp = evnt.TimeStamp,
                        LinkUrl = evnt.LinkUrl,
                        IsDeleted = false
                    });

                    //// update launchid of adestralistitem
                    //var leadsListItem = _adestraRepository.GetLeadsListItem(leadsListItemId);
                    //if (leadsListItem != null)
                    //{
                    //    leadsListItem.LaunchId = adestraEventSearchModel.LaunchId;
                    //    _adestraRepository.UpdateLeadsListItem(leadsListItem);
                    //}
                    //else
                    //{
                    //    LogUtils.LogERROR($"Unable to find and update LeadsListItemId:[{leadsListItemId}]");
                    //}

                    response.Add(adestraEventModel);
                }

                return response;
            }
            else
            {
                LogUtils.LogERROR($"Unable to find click event for WorkspaceId:[{workspaceId}] CampaignId:[{campaignId}], LaunchId:[{launchId}], ContactId:[{contactId}] LeadsListItemId:[{leadsListItemId}]");
            }

            return null;
        }

        private AdestraEventSearchModel FindItemClickEvent(int workspaceId, int campaignId, int launchId, int contactId)
        {
            AdestraEventSearchModel adestraEventSearchModel = null;

            int page = 1;
            string siteUrl = _siteListSettings.Sites.Where(x => x.WorkspaceId == workspaceId).FirstOrDefault().SiteUrl;
            string campaign = $"utm_id={campaignId}";

            do
            {
                // get click events from adestra
                var adestraEventSearchResult = _adestraGateway.GetClickEventsByContactId(contactId, page);

                // find correct click entry based on campaignId
                if (adestraEventSearchResult?.Events?.Count() > 0)
                {
                    adestraEventSearchModel = adestraEventSearchResult
                        .Events.Where(x =>
                            x.LinkUrl.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase) &&
                            x.LinkUrl.Contains(campaign, StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(x => x.TimeStamp).FirstOrDefault();
                }
                else
                {
                    break;
                }

                page++;

            } while (adestraEventSearchModel == null);

            return adestraEventSearchModel;
        }

        private List<AdestraEventSearchModel> FindItemClickEventList(int workspaceId, int campaignId, int launchId, int contactId)
        {
            var adestraEventSearchModel = new List<AdestraEventSearchModel>();

            AdestraEventsSearchModel adestraEventSearchResult = null;

            int page = 1;
            string siteUrl = _siteListSettings.Sites.Where(x => x.WorkspaceId == workspaceId).FirstOrDefault().SiteUrl;
            string campaign = $"utm_id={campaignId}";

            var cqParams = new List<string>();

            // save in the database
            var filterValues = new List<string>()
            {
                "cq1",
                "cq2",
                "cq3",
                "cq4",
                "cq5",
                "cq6",
                "cq7"
            };

            do
            {
                // get click events from adestra
                adestraEventSearchResult = _adestraGateway.GetClickEventsByContactId(contactId, page);

                // find correct click entry based on campaignId
                if (adestraEventSearchResult?.Events?.Count() > 0)
                {
                    var cqEvent = adestraEventSearchResult
                                    .Events.Where(x =>
                                        x.LinkUrl.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase) &&
                                        x.LinkUrl.Contains(campaign, StringComparison.OrdinalIgnoreCase) &&
                                        filterValues.Any(f => x.LinkUrl.Contains(f, StringComparison.OrdinalIgnoreCase)))
                                    .GroupBy(g => g.LaunchId)
                                    .Select(g => g.OrderByDescending(r => r.TimeStamp).First())
                                    .OrderByDescending(ord => ord.TimeStamp)
                                    .ToList();

                    if (cqEvent.Any())
                    {
                        // add cQs linkUrl
                        foreach (var clickEvent in cqEvent)
                        {
                            // parse linkUrl
                            var queryParams = HttpUtility.ParseQueryString(clickEvent.LinkUrl);

                            var allKeys = queryParams.AllKeys.Where(key => key.StartsWith("cq", StringComparison.OrdinalIgnoreCase)).ToList();

                            // check if cq1, cq2, cq3, cq4, etc. already exist if not add new event
                            var keysExist = allKeys.Any(key => cqParams.Any(a => a == key));

                            foreach (var item in allKeys)
                            {
                                var keyExisted = cqParams.Any(key => cqParams.Any(a => a == item));

                                if (!keyExisted)
                                {
                                    cqParams.AddRange(allKeys);
                                    adestraEventSearchModel.Add(clickEvent);
                                }
                            }

                            //if (!keysExist)
                            //{
                            //    cqParams.AddRange(allKeys);
                            //    adestraEventSearchModel.Add(clickEvent);
                            //}
                        }
                    }

                    var noCQs = adestraEventSearchResult
                                    .Events.Where(x =>
                                        x.LinkUrl.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase) &&
                                        x.LinkUrl.Contains(campaign, StringComparison.OrdinalIgnoreCase))
                                    .OrderByDescending(x => x.TimeStamp).FirstOrDefault();

                    if (cqEvent == null && !cqParams.Any() && noCQs != null)
                    {
                        // if no cq1 or cq2 add linkUrl
                        adestraEventSearchModel.Add(noCQs);
                    }

                }
                else
                {
                    break;
                }

                page++;

            } while (adestraEventSearchResult != null);

            return adestraEventSearchModel;
        }

        public AdestraSecondTouchModel GetSecondTouch(int campaignId, int contactId, int workspaceId)
        {
            AdestraSecondTouchModel response = null;

            List<int> secondTouchLaunchIds = new List<int>();

            string siteUrl = _siteListSettings.Sites.Where(x => x.WorkspaceId == workspaceId).FirstOrDefault().SiteUrl;

            // get all adestra campaign related to this campaign id
            var campaign = _adestraGateway.GetCampaignListByClientRef(campaignId);

            if (campaign.Campaigns.Any())
            {

                // filtered campaigns get 2nd touch only
                var secondTouchCampaigns = campaign.Campaigns.Where(w => w.Name.ToLower().Contains("2nd touch")).ToList();

                if(secondTouchCampaigns.Any())
                {
                    // get the adestra campaign ids with 2nd touch
                    var ids = secondTouchCampaigns.Select(w => w.Id).Distinct().ToList();

                    AdestraEventsSearchModel eventLaunches = null;

                    int page = 1;

                    do
                    {
                        // get all 2nd touch launch ids in events of the contactId
                        eventLaunches = _adestraGateway.GetClickEventsByContactId(contactId, page);

                        if (!eventLaunches.Events.Any())
                        {
                            break;
                        }

                        var events = eventLaunches.Events
                                                  .Where(w =>
                                                         w.LinkUrl.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase) ||
                                                         w.LinkUrl.Contains(".pdf")
                                                  )
                                                  .Select(s => s.LaunchId)
                                                  .Distinct()
                                                  .ToList();

                        if (events.Any())
                        {
                            foreach(var cid in ids)
                            {
                                foreach (var lid in events)
                                {
                                    var launches = _adestraGateway.GetLaunchByCampaignIdAndLaunchId(cid, lid);

                                    if (launches != null && launches.Launches.Any())
                                    {
                                        // add all lauchIds into the list
                                        secondTouchLaunchIds.Add(launches.Launches.FirstOrDefault().Id);
                                        Console.WriteLine($"Second Touch Campaign - LaunchId is part of second touch campaign. CampaignId: {cid} LaunchId: {lid}");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Second Touch Campaign - LaunchId don't exist or not part of second touch campaign. CampaignId: {cid} LaunchId: {lid}");
                                    }
                                }
                            }
                        }

                        page++;
                    }
                    while (eventLaunches != null);

                    if (secondTouchLaunchIds.Any())
                    {

                        secondTouchLaunchIds = secondTouchLaunchIds.Distinct().ToList();

                        AdestraEventsSearchModel secondTouchEvents = null;

                        int i = 1;

                        do
                        {
                            secondTouchEvents = _adestraGateway.GetEventsByContactIdAndLaunchIds(contactId, i, secondTouchLaunchIds);

                            if (!secondTouchEvents.Events.Any())
                            {
                                break;
                            }

                            // get the latest link url contains .pdf file which was the downloaded file 
                            var secondTouchTimestamp = secondTouchEvents
                                                      .Events
                                                      .Where(w => w.LinkUrl.ToLower().Contains(".pdf"))
                                                      .Select(s => s.TimeStamp)
                                                      .LastOrDefault();

                            // get the title of last cq2 in the link url
                            var secondTouchAsset = secondTouchEvents
                                                   .Events
                                                   .Where(w => w.LinkUrl.ToLower().Contains("cq2"))
                                                   .Select(s => s.LinkUrl)
                                                   .LastOrDefault();

                            var secondTouchResult = new AdestraSecondTouchModel();

                            // get second touch timestamp
                            if (secondTouchTimestamp != null || secondTouchAsset != null)
                            {
                                var asset = secondTouchAsset?.Split("/?ddg");

                                if (asset != null && asset.Length > 0)
                                {
                                    asset = asset[0]?.Split("whitepaper/");

                                    secondTouchResult.SecondTouchAsset = TransformTitle(asset[1]).Trim();
                                }

                                secondTouchResult.SecondTouchTimestamp = secondTouchTimestamp;

                                response = secondTouchResult;
                            }

                            i++;
                        }
                        while (secondTouchEvents != null);

                    }
                }
            }

            return response;
        }

        private string TransformTitle(string title)
        {
            var response = string.Empty;

            if (!string.IsNullOrEmpty(title))
            {
                // get only these characters 'a' or 'z' or 'A' or 'Z'
                string pattern = @"[^a-zA-Z]"; 
                string replacement = " ";

                response = Regex.Replace(title, pattern, replacement);
            }

            return response;
        }

        public IEnumerable<AdestraWorkspaceDto> GetAllWorkspace()
        {
            return _adestraRepository.GetAllWorkspace();
        }

        #region Adestra Lists

        public AdestraListDto AddAdestraList(AdestraListDto dto)
        {
            return _adestraRepository.AddAdestraList(dto);
        }

        public AdestraListDto GetLatestAdestraList()
        {
            return _adestraRepository.GetLatestAdestraList();
        }

        #endregion

        #region Adestra Leads List Header

        public AdestraLeadsListHeaderDto AddLeadsListHeader(AdestraLeadsListHeaderDto dto)
        {
            return _adestraRepository.AddLeadsListHeader(dto);
        }

        public PaginatedResultDto<AdestraLeadsListHeaderDto> GetAllLeadsListHeader(PaginationDto dto)
        {
            return _adestraRepository.GetAllLeadsListHeader(dto);
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderByWorkspaceIdAndCampaignId(int workspaceId, int campaignId)
        {
            return _adestraRepository.GetLeadsListHeaderByWorkspaceIdAndCampaignId(workspaceId, campaignId);
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderForReprocessLeads(int listId, int workspaceId, int campaignId, string listName)
        {
            return _adestraRepository.GetLeadsListHeaderForReprocessLeads(listId, workspaceId, campaignId, listName);
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderById(long id)
        {
            return _adestraRepository.GetLeadsListHeaderById(id);
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderByListId(int listId)
        {
            return _adestraRepository.GetLeadsListHeaderByListId(listId);
        }

        public AdestraLeadsListHeaderDto UpdateLeadsListHeader(AdestraLeadsListHeaderDto dto)
        {
            return _adestraRepository.UpdateLeadsListHeader(dto);
        }

        public AdestraLeadsListHeaderDto GetLatestLeadsListHeader()
        {
            return _adestraRepository.GetLatestLeadsListHeader();
        }

        public AdestraLeadsListHeaderDto GetLeadsListHeaderByWorkspaceIdAndCampaignIdAndListId(int workspaceId, int campaignId, int listId)
        {
            return _adestraRepository.GetLeadsListHeaderByWorkspaceIdAndCampaignIdAndListId(workspaceId, campaignId, listId);
        }

        #endregion

        #region Adestra Leads List Items

        public AdestraLeadsListItemDto GetLeadsListItem(long id)
        {
            return _adestraRepository.GetLeadsListItem(id);
        }

        public AdestraLeadsListItemDto GetLeadsListItem(int listId, int workspaceId, int campaignId, string email)
        {
            return _adestraRepository.GetLeadsListItem(listId, workspaceId, campaignId, email);
        }

        public AdestraLeadsListItemDto GetLeadsListItem(int listId, int workspaceId, int campaignId, int contactId)
        {
            return _adestraRepository.GetLeadsListItem(listId, workspaceId, campaignId, contactId);
        }

        public AdestraLeadsListItemDto AddLeadsListItem(AdestraLeadsListItemDto dto)
        {
            //TODO: add AutoUpload Heder entry
            var result = _adestraRepository.AddLeadsListItem(dto);

            var serializedPayload = JsonConvert.SerializeObject(new LeadAutoUploadPublishingModel
            { 
                Actions = LeadAutoUploadActions.Init,
                CampaignId = dto.CampaignId,
                PublishedBy = "AdestraService"
            });

            SQSQueue(_efoSettings.LeadAutoPublishQueue, serializedPayload).GetAwaiter().GetResult();

            return result;
        }

        public PaginatedResultDto<AdestraLeadsListItemDto> GetAllLeadsListItems(PaginationDto dto)
        {
            return _adestraRepository.GetAllLeadsListItems(dto);
        }

        public AdestraLeadsListItemDto UpdateLeadsListItem(AdestraLeadsListItemDto dto)
        {
            return _adestraRepository.UpdateLeadsListItem(dto);
        }

        public int GetLeadsListItemCount(int listId, int workspaceId)
        {
            return _adestraRepository.GetLeadsListItemCount(listId, workspaceId);
        }

        #endregion

        #region Leads List Crawler

        public LeadsListCrawlerDto AddLeadsListCrawler(LeadsListCrawlerDto dto)
        {
            return _adestraRepository.AddLeadsListCrawler(dto);
        }

        public LeadsListCrawlerDto GetLatestLeadsListCrawler()
        {
            return _adestraRepository.GetLatestLeadsListCrawler();
        }

        #endregion
    }
}
