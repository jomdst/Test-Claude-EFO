using Amazon;
using Amazon.Lambda.APIGatewayEvents;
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
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Converters;
using PostmarkDotNet.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;
using EFO.LD.Core.Models.ReprocessLeads;

namespace EFO.LD.Handlers.ReprocessLeads
{
    public interface ILeadsListItemsHandler : IHandler
    {
        APIGatewayProxyResponse Handle(APIGatewayProxyRequest request, ILambdaContext context);
    }

    public class ReprocessLeadsHandler : ILeadsListItemsHandler
    {
        IMapper _mapper;
        ICmsSiteListSettings _siteListSettings;
        IAdestraService _adestraService;
        IReprocessLeadsService _reprocessLeadsService;

        private readonly JsonSerializerSettings _jsonSettings;

        public ReprocessLeadsHandler(
            IMapper mapper,
            ICmsSiteListSettings siteListSettings,
            IAdestraService adestraService,
            IReprocessLeadsService reprocessLeadsService)
        {
            _mapper = mapper;
            _siteListSettings = siteListSettings;
            _adestraService = adestraService;
            _reprocessLeadsService = reprocessLeadsService;

            _jsonSettings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Converters = new List<JsonConverter> { new StringEnumConverter() }
            };

        }

        const int HTTP_OK = 200;
        const int HTTP_NOTFOUND = 404;
        const int HTTP_UNAUTHORIZED = 401;
        const int HTTP_FORBIDDEN = 403;
        const int HTTP_UNPROCESSIBLE_ENTITY = 422;
        const int HTTP_BAD_REQUEST = 400;

        const string CONTENTTYPE_JSON = "application/json";

        public virtual APIGatewayProxyResponse Handle(APIGatewayProxyRequest request, ILambdaContext context)
        {
            var response = new APIGatewayProxyResponse();

            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing reprocess leads");

            var model = JsonConvert.DeserializeObject<ReprocessLeadsRequestModel>(request.Body);

            if (model == null)
            {
                var message = JsonConvert.SerializeObject(request);
                Console.WriteLine($"Reprocess leads error. Invalid request. {message}");
                response.StatusCode = HTTP_BAD_REQUEST;
            }

            try
            {
                MetricUtils.TrackDuration(
                MetricConstants.ReprocessLeads.REPROCESS_LEADS_COUNT_DURATION,
                async () =>
                {
                    // get list in the leads list header
                    var list = _adestraService.GetLeadsListHeaderForReprocessLeads(model.ListId, model.WorkspaceId, model.CampaignId, model.ListName);

                    if (list != null)
                    {
                        var reprocessLeadsModel = new ReprocessLeadsModel()
                        {
                            LeadsListHeaderId = list.Id,
                            TableId = list.TableId,
                            WorkspaceId = list.WorkspaceId,
                            CampaignId = list.CampaignId,
                            ListId = list.ListId,
                            ListName = list.ListName,
                            ListCount = list.ListCount
                        };

                        // save reprocess leads that has been processed in the db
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
                            MetricConstants.ReprocessLeads.REPROCESS_LEADS_COUNT,
                                additionalInfo: new Dictionary<string, string> {
                                            { "TableId",  sqsPayload.TableId.ToString()},
                                            { "LeadsListHeaderId", sqsPayload.LeadsListHeaderId.ToString()},
                                            { "ListId", sqsPayload.ListId.ToString()},
                                            { "ListName", sqsPayload.ListName},
                                            { "WorkspaceId", sqsPayload.WorkspaceId.ToString()},
                                            { "CampaignId", sqsPayload.CampaignId.ToString()},
                                            { "LeadCount", sqsPayload.ListCount.ToString()}
                                });

                            SetContentBody(response, reprocessLeads, CONTENTTYPE_JSON);
                            response.StatusCode = HTTP_OK;
                        }
                        else
                        {
                            Console.WriteLine($"Reprocess leads failed to add - WorkspaceId : {reprocessLeads.WorkspaceId} CampaignId: {reprocessLeads.CampaignId} ListId: {reprocessLeads.ListId} ListName: {reprocessLeads.ListName}");
                            response.StatusCode = HTTP_BAD_REQUEST;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Reprocess leads list don't exist. WorkspaceId: {model.WorkspaceId} CampaignId: {model.CampaignId}");
                        response.StatusCode = HTTP_NOTFOUND;
                    }
                });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.ReprocessLeads.REPROCESS_LEADS_COUNT_ERROR_COUNT);
                Console.WriteLine($"Reprocess leads - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");

                response.StatusCode = HTTP_UNPROCESSIBLE_ENTITY;
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done reprocessing leads - {elapsedTime}");

            return response;
        }

        private void SetContentBody(APIGatewayProxyResponse response, object content, string contentType)
        {
            response.Body = JsonConvert.SerializeObject(content, _jsonSettings);
            response.Headers = new Dictionary<string, string>
                               {
                                    { "Content-Type", contentType }
                               };
        }

    }
}
