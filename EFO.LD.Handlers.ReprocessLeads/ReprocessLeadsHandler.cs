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
using EFO.LD.Core.Models;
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

namespace EFO.LD.Handlers.ReprocessLeads
{
    public interface ILeadsListItemsHandler : IHandler
    {
        Task Handle(Func<string, string> resetAlarm);
    }

    public class ReprocessLeadsHandler : ILeadsListItemsHandler
    {
        AmazonSQSClient _client;
        IMapper _mapper;
        EfoSettings _efoSettings;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IAdestraRepository _adestraRepository;
        IAdestraService _adestraService;
        IReprocessLeadsService _reprocessLeadsService;

        public ReprocessLeadsHandler(
            IMapper mapper,
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IAdestraRepository adestraRepository,
            IAdestraService adestraService,
            IReprocessLeadsService reprocessLeadsService)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _adestraRepository = adestraRepository;
            _adestraService = adestraService;
            _reprocessLeadsService = reprocessLeadsService;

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

        public Task Handle(Func<string, string> resetAlarm)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing reprocess leads");

            try
            {
                MetricUtils.TrackDuration(
                MetricConstants.ReprocessLeads.REPROCESS_LEADS_COUNT_DURATION,
                async () =>
                {

                    var reprocessLeadsModel = new ReprocessLeadsModel()
                    {
                        LeadsListHeaderId = 10,
                        TableId = 1,
                        WorkspaceId = 27,
                        CampaignId = 12345,
                        ListId = 1,
                        ListName = "Test List",
                        ListCount = 10
                    };

                    var reprocessLeads = _reprocessLeadsService.AddReprocessLeads(reprocessLeadsModel);

                    if (reprocessLeads != null)
                    {
                        Console.WriteLine($"Reprocess leads successfully to add - WorkspaceId : {reprocessLeads.WorkspaceId} CampaignId: {reprocessLeads.CampaignId} ListId: {reprocessLeads.ListId} ListName: {reprocessLeads.ListName}");

                        var queueUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == reprocessLeads.WorkspaceId).ProcessLeadsListQueueUrl;

                        // send to sqs

                        var sqsPayload = new ProcessLeadsListModel()
                        {
                            LeadsListHeaderId = reprocessLeads.LeadsListHeaderId,
                            TableId = reprocessLeads.TableId,
                            ListId = reprocessLeads.ListId,
                            WorkspaceId = reprocessLeads.WorkspaceId,
                            CampaignId = reprocessLeads.CampaignId,
                            ListName = reprocessLeads.ListName,
                            ListCount = reprocessLeads.ListCount,
                            IsReprocessed = true
                        };

                        // send to sqs 
                        _adestraService.SQSQueue(queueUrl, JsonConvert.SerializeObject(sqsPayload)).GetAwaiter().GetResult();

                        Console.WriteLine($"SQS Payload - LeadsListHeaderId: {sqsPayload.LeadsListHeaderId} TableId: {sqsPayload.TableId} ListId: {sqsPayload.ListId} ListName: {sqsPayload.ListName} WorkspaceId: {sqsPayload.WorkspaceId} CampaignId: {sqsPayload.CampaignId} LeadsCount: {sqsPayload.ListCount}");

                        MetricUtils.RecordCounter(
                        MetricConstants.AdestraLeadsListHeader.PROCESS_LEADS_LIST_HEADER_COUNT,
                            additionalInfo: new Dictionary<string, string> {
                                            { "TableId",  sqsPayload.TableId.ToString()},
                                            { "LeadsListHeaderId", sqsPayload.LeadsListHeaderId.ToString()},
                                            { "ListId", sqsPayload.ListId.ToString()},
                                            { "ListName", sqsPayload.ListName},
                                            { "WorkspaceId", sqsPayload.WorkspaceId.ToString()},
                                            { "CampaignId", sqsPayload.CampaignId.ToString()},
                                            { "LeadCount", sqsPayload.ListCount.ToString()}
                            });
                    }
                    else
                    {
                        Console.WriteLine($"Reprocess leads failed to add - WorkspaceId : {reprocessLeads.WorkspaceId} CampaignId: {reprocessLeads.CampaignId} ListId: {reprocessLeads.ListId} ListName: {reprocessLeads.ListName}");
                    }

                });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.ReprocessLeads.REPROCESS_LEADS_COUNT_ERROR_COUNT);
                Console.WriteLine($"Reprocess leads - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done reprocessing leads - {elapsedTime}");

            return Task.CompletedTask;
        }

    }
}
