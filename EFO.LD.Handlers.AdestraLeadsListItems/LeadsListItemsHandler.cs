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
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraLeadsListItems
{
    public interface ILeadsListItemsHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class LeadsListItemsHandler : ILeadsListItemsHandler
    {
        AmazonSQSClient _client;
        EfoSettings _efoSettings;

        IMapper _mapper;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IAdestraService _adestraService;

        public LeadsListItemsHandler(
            EfoSettings efoSettings,
            IMapper mapper,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IAdestraService adestraService)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _adestraService = adestraService;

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
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing adestra leads list items");

            var message = JsonConvert.DeserializeObject<ProcessLeadsListModel>(record.Body);

            var queueUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == message.WorkspaceId).ProcessLeadsListQueueUrl;
            var queueDLQUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == message.WorkspaceId).ProcessLeadsListDLQQueueUrl;

            if (message == null)
            {
                var sqsMessage = JsonConvert.SerializeObject(record);
                Console.WriteLine($"Adestra leads list item error. Invalid message.  {sqsMessage}");
                DeleteMessage(queueUrl, record.ReceiptHandle);
                return Task.CompletedTask;
            }

            try
            {
                MetricUtils.TrackDuration(
                MetricConstants.AdestraLeadsListItems.PROCESS_LEADS_LIST_ITEMS_DURATION,
                async () =>
                {
                    Console.WriteLine($"Items Reprocessed: {message.IsReprocessed}");

                    if (message.IsReprocessed)
                    {
                        // Reprocessed get latest updated list details in adestra
                        var reprocessed = _adestraGateway.GetLeadsListById(message.ListId);

                        if (reprocessed != null)
                        {
                            // check if list exist
                            var leadsList = _adestraService.GetLeadsListHeaderByListId(message.ListId);

                            if (leadsList != null)
                            {
                                Console.WriteLine($"Adestra leads list items - list exist");

                                // update list count
                                leadsList.ListCount = reprocessed.ListCount;
                                var updatedLeadsList = _adestraService.UpdateLeadsListHeader(leadsList);

                                if (updatedLeadsList == null)
                                {
                                    Console.WriteLine($"Adestra leads list items error failed to update - ListId: {leadsList.ListId} ListName: {leadsList.ListName} WorkspaceId: {leadsList.WorkspaceId} CampaignId: {leadsList.CampaignId} ListCount: {leadsList.ListCount}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"Adestra leads list items - list dont exist");
                                // add to the database
                            }

                            message.ListCount = reprocessed.ListCount;
                        }
                    }

                    int page = 1;
                    int counter = 0;

                    if (message.ListCount > 0)
                    {
                        do
                        {
                            var contact = _adestraGateway.GetContactByTableIdAndListId(message.TableId, message.ListId, page);

                            Console.WriteLine($"Adestra leads api call - TableId: {message.TableId} ListId: {message.ListId} Page: {page}");

                            if (contact.contactList.Any())
                            {
                                // TODO: how to get launch_id

                                foreach (var lead in contact.contactList)
                                {
                                    var leadDetails = new AdestraLeadsListItemDto()
                                    {
                                        LeadsListHeaderId = message.LeadsListHeaderId,
                                        ListId = message.ListId,
                                        ContactId = lead.ContactId,
                                        Email = lead.Email,
                                        FirstName = lead.FirstName,
                                        LastName = lead.LastName,
                                        WorkspaceId = message.WorkspaceId,
                                        CampaignId = message.CampaignId,
                                        LaunchId = 0
                                    };

                                    // same email found in ST 70891 Leads List example email lucas.cullen@oneblood.org
                                    // check if email exist switch to check if contact_id exist
                                    var leadItem = _adestraService.GetLeadsListItem(message.ListId, message.WorkspaceId, message.CampaignId, lead.ContactId);

                                    if (leadItem == null)
                                    {
                                        // add to db
                                        leadItem = _adestraService.AddLeadsListItem(leadDetails);

                                        if (leadItem != null)
                                        {
                                            Console.WriteLine($"Adestra leads list lead added - ContactId: {leadItem.ContactId} Email: {lead.Email} ListName: {message.ListName} ListId: {leadItem.ListId} WorkspaceId: {leadItem.WorkspaceId} CampaignId: {leadItem.CampaignId}");

                                            var eventQueueUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == leadItem.WorkspaceId).ProcessAdestaEventQueueUrl;

                                            var sqsPayload = new AdestraEventPublishModel()
                                            {
                                                LeadsListItemId = leadItem.Id,
                                                CampaignId = leadItem.CampaignId,
                                                WorkspaceId = leadItem.WorkspaceId,
                                                ContactId = leadItem.ContactId,
                                                Email = leadItem.Email,
                                                LaunchId = leadItem.LaunchId
                                            };

                                            // send to sqs
                                            _adestraService.SQSQueue(eventQueueUrl, JsonConvert.SerializeObject(sqsPayload)).GetAwaiter().GetResult();

                                            Console.WriteLine($"Adestra leads list item send to event - LeadListItemId: {leadItem.Id} ContactId: {leadItem.ContactId} Email: {lead.Email} ListName: {message.ListName} ListId: {leadItem.ListId} WorkspaceId: {leadItem.WorkspaceId} CampaignId: {leadItem.CampaignId}");

                                        }
                                        else
                                        {
                                            Console.WriteLine($"Adestra leads list item error cant add lead - ContactId: {leadItem.ContactId} Email: {lead.Email} ListName: {message.ListName} ListId: {leadItem.ListId} WorkspaceId: {leadItem.WorkspaceId} CampaignId: {leadItem.CampaignId}");
                                        }

                                    }
                                    else
                                    {
                                        Console.WriteLine($"Adestra leads list item lead exist - ContactId: {leadItem.ContactId} Email: {lead.Email} ListName: {message.ListName} ListId: {leadItem.ListId} WorkspaceId: {leadItem.WorkspaceId} CampaignId: {leadItem.CampaignId}");
                                    
                                        if (message.IsReprocessed)
                                        {
                                            var eventQueueUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == leadItem.WorkspaceId).ProcessAdestaEventQueueUrl;

                                            var sqsPayload = new AdestraEventPublishModel()
                                            {
                                                LeadsListItemId = leadItem.Id,
                                                CampaignId = leadItem.CampaignId,
                                                WorkspaceId = leadItem.WorkspaceId,
                                                ContactId = leadItem.ContactId,
                                                Email = leadItem.Email,
                                                LaunchId = leadItem.LaunchId
                                            };

                                            // send to sqs
                                            _adestraService.SQSQueue(eventQueueUrl, JsonConvert.SerializeObject(sqsPayload)).GetAwaiter().GetResult();

                                            Console.WriteLine($"Adestra leads list item reprocess lead send to event - LeadListItemId: {leadItem.Id} ContactId: {leadItem.ContactId} Email: {lead.Email} ListName: {message.ListName} ListId: {leadItem.ListId} WorkspaceId: {leadItem.WorkspaceId} CampaignId: {leadItem.CampaignId}");

                                        }
                                    }

                                    MetricUtils.RecordCounter(
                                    MetricConstants.AdestraLeadsListItems.PROCESS_LEADS_LIST_ITEMS_COUNT,
                                        additionalInfo: new Dictionary<string, string> {
                                        { "ContactId", leadItem.ContactId.ToString()},
                                        { "Email", leadItem.Email},
                                        { "ListName", message.ListName},
                                        { "ListId", leadItem.ListId.ToString()},
                                        { "WorkspaceId", leadItem.WorkspaceId.ToString()},
                                        { "CampaignId",  leadItem.CampaignId.ToString()}
                                    });

                                    // increase total lead processed
                                    counter++;
                                }
                            }
                            else
                            {
                                // no  result
                                break;
                            }

                            page++;

                        } while (counter <= message.ListCount);
                    }
                    else
                    {
                        Console.WriteLine($"Adestra leads list - No leads to process");
                    }

                    DeleteMessage(queueUrl, record.ReceiptHandle);
                });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.AdestraLeadsListItems.PROCESS_LEADS_LIST_ITEMS_ERROR_COUNT);
                Console.WriteLine($"Adestra leads list items - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");

                // send to DLQ
                _adestraService.SQSQueue(queueDLQUrl, JsonConvert.SerializeObject(record.Body)).GetAwaiter().GetResult();

                DeleteMessage(queueUrl, record.ReceiptHandle);
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done processing adestra leads list items ListId: {message.ListId} ListName: {message.ListName} - {elapsedTime}");

            return Task.CompletedTask;
        }

        private void DeleteMessage(string queueUrl, string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = queueUrl,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Adestra leads list items - Done deleting {receiptHandle} in {queueUrl}");
        }
    }
}
