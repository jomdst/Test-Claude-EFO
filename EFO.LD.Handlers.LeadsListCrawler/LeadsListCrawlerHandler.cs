using Amazon;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using PostmarkDotNet.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadsListCrawler
{
    public interface ILeadsListItemsHandler : IHandler
    {
        Task Handle(Func<string, string> resetAlarm);
    }

    public class LeadsListCrawlerHandler : ILeadsListItemsHandler
    {
        IMapper _mapper;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IAdestraService _adestraService;

        public LeadsListCrawlerHandler(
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

            Console.WriteLine($"Initializing leads list crawler");

            int take = 0;
            int skip = 0;
            long lastId = 0;
            int pageResult = 0;

            try
            {
                MetricUtils.TrackDuration(
                MetricConstants.AdestraLeadsListCrawler.PROCESS_LEADS_LIST_CRAWLER_DURATION,
                async () =>
                {

                    // Get latest leads list crawler latest record
                    var latestRecord = _adestraService.GetLatestLeadsListCrawler();

                    var latestLeadsListHeader = _adestraService.GetLatestLeadsListHeader();

                    take = 25;

                    if (latestRecord == null)
                    {
                        // Start from id = 1 take 25 skip 0 if crawler dont exist
                        skip = 0;
                    }
                    else if (latestRecord.LastId == latestLeadsListHeader.Id)
                    {
                        // Start from id = 1 take 25 skip 0 if lastId equals leads list header id
                        skip = 0;
                    }
                    else
                    {

                        if(latestRecord.Skip == 0)
                        {
                            skip = latestRecord.Take;
                        }
                        else
                        {
                            //skip = latestRecord.Take + latestRecord.Skip;
                            skip = Convert.ToInt32(latestRecord.LastId);
                        }
                    }

                    var paginationDto = new PaginationDto()
                    {
                        Take = take,
                        Skip = skip,
                        IncludeTotal = true
                    };

                    Console.WriteLine($"Leads list crawler - LastId: {lastId} Take: {take} Skip: {skip}");

                    var crawler = _adestraService.GetAllLeadsListHeader(paginationDto);

                    if (crawler.Items.Any())
                    {
                        // set page totalresult
                        pageResult = crawler.Items.Count();

                        // get last id 
                        lastId = crawler.Items.LastOrDefault().Id;

                        foreach (var item in crawler.Items)
                        {
                            try
                            {
                                // Get latest updated list details in adestra
                                var leadsList = _adestraGateway.GetLeadsListById(item.ListId);

                                var dbListCount = _adestraService.GetLeadsListItemCount(item.ListId, item.WorkspaceId);

                                // Check if adestra leads count > db leads count means new leads is added in the leads list
                                if (leadsList.ListCount > item.ListCount || leadsList.ListCount > dbListCount)
                                {
                                    Console.WriteLine($"Leads list crawler HeaderId: {item.Id} previous leads count: {item.ListCount} current leads count: {leadsList.ListCount} - ListId: {item.ListId} ListName: {item.ListName} WorkspaceId: {item.WorkspaceId} CampaignId: {item.CampaignId}");

                                    // update list count
                                    item.ListCount = leadsList.ListCount;
                                    var updatedLeadsList = _adestraService.UpdateLeadsListHeader(item);

                                    if (updatedLeadsList == null)
                                    {
                                        Console.WriteLine($"Adestra leads list items error failed to update - HeaderId: {item.Id} ListId: {item.ListId} ListName: {item.ListName} WorkspaceId: {item.WorkspaceId} CampaignId: {item.CampaignId} ListCount: {item.ListCount}");
                                    }

                                    Console.WriteLine($"Leads list crawler new leads added in the list - HeaderId: {item.Id} ListId: {item.ListId} ListName: {item.ListName} WorkspaceId: {item.WorkspaceId} CampaignId: {item.CampaignId} ListCount: {leadsList.ListCount}");

                                    var queueUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == item.WorkspaceId).ProcessLeadsListQueueUrl;

                                    var sqsPayload = new ProcessLeadsListModel()
                                    {
                                        LeadsListHeaderId = item.Id,
                                        TableId = item.TableId,
                                        ListId = item.ListId,
                                        WorkspaceId = item.WorkspaceId,
                                        CampaignId = item.CampaignId,
                                        ListName = item.ListName,
                                        ListCount = item.ListCount,
                                        IsReprocessed = false
                                    };

                                    // send to sqs 
                                    _adestraService.SQSQueue(queueUrl, JsonConvert.SerializeObject(sqsPayload)).GetAwaiter().GetResult();

                                    Console.WriteLine($"SQS Payload - LeadsListHeaderId: {item.Id} TableId: {item.TableId} ListId: {item.ListId} ListName: {item.ListName} WorkspaceId: {item.WorkspaceId} CampaignId: {item.CampaignId} LeadsCount: {item.ListCount}");

                                    MetricUtils.RecordCounter(
                                    MetricConstants.AdestraLeadsListCrawler.PROCESS_LEADS_LIST_CRAWLER_COUNT,
                                        additionalInfo: new Dictionary<string, string> {
                                            { "TableId",  item.TableId.ToString()},
                                            { "LeadsListHeaderId", item.Id.ToString()},
                                            { "ListId", item.ListId.ToString()},
                                            { "ListName", item.ListName},
                                            { "WorkspaceId", item.WorkspaceId.ToString()},
                                            { "CampaignId", item.CampaignId.ToString()},
                                            { "LeadCount", item.ListCount.ToString()}
                                        });
                                }
                                else
                                {
                                    Console.WriteLine($"Leads list crawler skipped no added leads in the list - HeaderId: {item.Id} ListId: {item.ListId} ListName: {item.ListName} WorkspaceId: {item.WorkspaceId} CampaignId: {item.CampaignId} ListCount: {leadsList.ListCount}");
                                }
                            }
                            catch (Exception ex)
                            {
                                // Continue loop logging this error
                                Console.WriteLine($"Leads list crawler - HeaderId: {item.Id} ListId: {item.ListId} ListName: {item.ListName} WorkspaceId: {item.WorkspaceId} CampaignId: {item.CampaignId} - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");
                                continue;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Leads list crawler skipped no result");
                    }

                    // Add leads list crawler
                    if (pageResult > 0)
                    {
                        var newCrawler = new LeadsListCrawlerDto();

                        newCrawler.Take = take;
                        newCrawler.Skip = skip;
                        newCrawler.PageResult = pageResult;
                        newCrawler.LastId = lastId;
                        newCrawler.JsonResult = JsonConvert.SerializeObject(crawler.Items);

                        var crawlerAdded = _adestraService.AddLeadsListCrawler(newCrawler);

                        if (crawlerAdded != null)
                        {
                            // Success log
                            Console.WriteLine($"Successfully added leads list crawler");
                        }
                        else
                        {
                            // Error log
                            Console.WriteLine($"Failed to add leads list crawler");
                        }
                    }

                });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.AdestraLeadsListCrawler.PROCESS_LEADS_LIST_CRAWLER_ERROR_COUNT);
                Console.WriteLine($"Leads list crawler - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done processing leads list crawler - {elapsedTime}");

            return Task.CompletedTask;
        }

    }
}
