using Amazon.S3;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.AdestraLeadsListHeaderDistributor
{
    public interface ILeadsListHeaderHandler : IHandler
    {
        Task Handle(Func<string, string> resetAlarm);
    }

    public class LeadsListHeaderHandler : ILeadsListHeaderHandler
    {
        IMapper _mapper;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IAdestraService _adestraService;

        public LeadsListHeaderHandler(
            IMapper mapper,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IAdestraService adestraService)
        {
            _mapper = mapper;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _adestraService = adestraService;
        }

        public Task Handle(Func<string, string> resetAlarm)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing adestra lead list header");

            try
            {
                MetricUtils.TrackDuration(
                MetricConstants.AdestraLeadsListHeader.PROCESS_LEADS_LIST_HEADER_DURATION,
                async () =>
                {
                    // Check workspace query in the database
                    var workspace = _adestraService.GetAllWorkspace();

                    int page = 0;
                    int take = 0;
                    int skip = 0;
                    int lastId = 0;
                    int pageResult = 0;

                    bool isSkip = false;

                    if (workspace.Any())
                    {
                        var ids = workspace.Select(s => s.WorkspaceId).ToList();

                        Console.WriteLine($"WorkspaceIds: {string.Join(", ", ids.ToArray())}");

                        take = 250;
                        skip = 0;

                        // Get latest list added in the adestra list
                        var latestRecord = _adestraService.GetLatestAdestraList();

                        if (latestRecord == null)
                        {
                            // start from page 1
                            page = 1;
                        }
                        else
                        {
                            // check if page_result = max result 250
                            if (latestRecord.PageResult < 250)
                            {
                                isSkip = true;
                                page = latestRecord.Page;
                                skip = latestRecord.PageResult;
                            }
                            else
                            {
                                // get latest page from the latest record and pageresult = 250 increase page by 1 to move to the next page
                                page = latestRecord.Page + 1;
                                lastId = latestRecord.LastId;
                            }
                        }

                        Console.WriteLine($"API Call Adestra List");

                        // adestra list filtered by workspaceId and page id
                        var lists = _adestraGateway.GetLeadsListByWorkspaceIds(ids, page);

                        Console.WriteLine($"Adestra List - Page: {page} LastId: {lastId} Take: {take} Skip: {skip}");

                        if (lists.LeadsList.Any())
                        {
                            // set page totalresult
                            pageResult = lists.LeadsList.Count();

                            // use take and skip to skip the previous results that has already been process
                            if (isSkip)
                            {
                                lists.LeadsList.Skip(skip).Take(take);
                            }

                            // filter list with name contains "Leads List"
                            lists.LeadsList = lists.LeadsList.Where(w => w.ListName.ToLower().Contains("leads list")).ToList();

                            // get last id of the filtered lists
                            lastId = lists.LeadsList.Any() ? lists.LeadsList.LastOrDefault().ListId : 0;

                            foreach (var list in lists.LeadsList)
                            {
                                try 
                                {
                                    var leadslistHeader = _mapper.Map<AdestraLeadsListHeaderModel>(list);

                                    // split the campaign_id in the list name "71049 Leads List" get 71049 only
                                    leadslistHeader.CampaignId = int.Parse(list.ListName.Split(' ')[0]);

                                    // check if leads list already exist
                                    var leadsListExist = _adestraService.GetLeadsListHeaderByWorkspaceIdAndCampaignIdAndListId(list.WorkspaceId, leadslistHeader.CampaignId, list.ListId);

                                    if (leadsListExist == null)
                                    {
                                        // save to mysql
                                        var leadsList = _adestraService.AddLeadsListHeader(_mapper.Map<AdestraLeadsListHeaderDto>(leadslistHeader));

                                        if (leadsList != null)
                                        {
                                            var queueUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == leadsList.WorkspaceId).ProcessLeadsListQueueUrl;

                                            var sqsPayload = new ProcessLeadsListModel()
                                            {
                                                LeadsListHeaderId = leadsList.Id,
                                                TableId = leadsList.TableId,
                                                ListId = leadsList.ListId,
                                                WorkspaceId = leadsList.WorkspaceId,
                                                CampaignId = leadsList.CampaignId,
                                                ListName = leadsList.ListName,
                                                ListCount = leadsList.ListCount,
                                                IsReprocessed = false
                                            };

                                            // send to sqs 
                                            _adestraService.SQSQueue(queueUrl, JsonConvert.SerializeObject(sqsPayload)).GetAwaiter().GetResult();

                                            Console.WriteLine($"SQS Payload - LeadsListHeaderId: {leadsList.Id} TableId: {leadsList.TableId} ListId: {leadsList.ListId} ListName: {leadsList.ListName} WorkspaceId: {leadsList.WorkspaceId} CampaignId: {leadsList.CampaignId} LeadsCount: {leadsList.ListCount}");

                                            MetricUtils.RecordCounter(
                                            MetricConstants.AdestraLeadsListHeader.PROCESS_LEADS_LIST_HEADER_COUNT,
                                                additionalInfo: new Dictionary<string, string> {
                                            { "TableId",  leadsList.TableId.ToString()},
                                            { "LeadsListHeaderId", leadsList.Id.ToString()},
                                            { "ListId", leadsList.ListId.ToString()},
                                            { "ListName", leadsList.ListName},
                                            { "WorkspaceId", leadsList.WorkspaceId.ToString()},
                                            { "CampaignId", leadsList.CampaignId.ToString()},
                                            { "LeadCount", leadsList.ListCount.ToString()}
                                                });
                                        }
                                        else
                                        {
                                            Console.WriteLine($"Leads list header error adding header - ListId: {leadslistHeader.ListId} TableId: {leadslistHeader.TableId} ListName: {leadslistHeader.ListName} WorkspaceId: {leadslistHeader.WorkspaceId} CampaignId: {leadslistHeader.CampaignId} LeadsCount: {leadslistHeader.ListCount}");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Leads list header list already exist - ListId: {leadslistHeader.ListId} TableId: {leadslistHeader.TableId} ListName: {leadslistHeader.ListName} WorkspaceId: {leadslistHeader.WorkspaceId} CampaignId: {leadslistHeader.CampaignId} LeadsCount: {leadslistHeader.ListCount}");
                                    }
                                }
                                catch(Exception ex)
                                {
                                    // Continue loop logging this error
                                    Console.WriteLine($"Leads list header Error - ListId: {list.ListId} TableId: {list.TableId} ListName: {list.ListName} WorkspaceId: {list.WorkspaceId} - {ex.Message}");
                                    continue;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Adestra Leads List Header - No Result");
                        }

                        // Add adestra list
                        if (pageResult > 0)
                        {
                            var newList = new AdestraListDto();

                            newList.Page = page;
                            newList.Take = take;
                            newList.Skip = skip;
                            newList.PageResult = pageResult;
                            newList.LastId = lastId;
                            newList.JsonResult = JsonConvert.SerializeObject(lists.LeadsList);

                            var listAdded = _adestraService.AddAdestraList(newList);

                            if (listAdded != null)
                            {
                                // Success log
                                Console.WriteLine($"Successfully added adestra list");
                            }
                            else
                            {
                                // Error log
                                Console.WriteLine($"Failed to add adestra list");
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.AdestraLeadsListHeader.PROCESS_LEADS_LIST_HEADER_ERROR_COUNT);
                Console.WriteLine($"Adestra leads list header - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done processing adestra leads list header - {elapsedTime}");

            return Task.CompletedTask;
        }
    }
}
