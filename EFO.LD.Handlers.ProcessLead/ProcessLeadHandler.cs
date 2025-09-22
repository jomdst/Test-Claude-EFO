using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.ConvertrLeadUpload;
using EFO.LD.Core.Models.LeadAutoUpload;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Reflection;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ProcessLead
{
    public interface IProcessLeadHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class ProcessLeadHandler : IProcessLeadHandler
    {
        private readonly AmazonSQSClient _client;
        private readonly EfoSettings _efoSettings;
        private readonly ICmsSiteListSettings _siteListSettings;
        private readonly IEfoService _efoService;
        private CmsSettings _site;

        public ProcessLeadHandler(
            EfoSettings efoSettings,            
            ICmsSiteListSettings siteListSettings,
            IEfoService efoService)
        {
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _efoService = efoService;

            var region = RegionEndpoint.GetBySystemName(efoSettings.AWSRegion);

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
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            Dictionary<string, string> metaData = new Dictionary<string, string>();
            string eventInfo = string.Empty;

            Console.WriteLine($"Process Lead Handler started. MesssageId: {record.MessageId}");

            try
            {
                var message = JsonConvert.DeserializeObject<EFOSubmissionEntryModel>(record.Body);
                _site = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == message.WorkspaceId);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                if (message.FormId == 0)
                {
                    Console.WriteLine($"Error. Invalid message. FormId: {message.FormId}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                eventInfo = $"MesssageId: {record.MessageId} WorkspaceId: [{message.WorkspaceId}] CampaignId: [{message.CampaignId}] FormId: [{message.FormId}] Email: [{message.Email}]";
                metaData = new Dictionary<string, string> {
                    { "WorkspaceId", message.WorkspaceId.ToString()},
                    { "CampaignId", message.CampaignId.ToString()},
                    { "FormId", message.FormId.ToString()},
                    { "Email", message.Email}
                };

                Console.WriteLine($"Processing {eventInfo}");

                MetricUtils.TrackDuration(
                    MetricConstants.ProcessLead.PROCESS_LEAD_HANDLER_DURATION,
                    async () =>
                    {
                        var result = _efoService.ProcessLead(message.CampaignId, message.FormId, message.Email);

                        Console.WriteLine($"Done Processing {eventInfo}. Errors[{!result}].");

                        if (result)
                        {
                            var leadAutoPublish = new LeadAutoUploadPublishingModel
                            {
                                Actions = LeadAutoUploadActions.Publish,
                                CampaignId = message.CampaignId,
                                PublishedBy = "ProcessLeadHandler",
                                Email = message.Email,
                                FormId = message.FormId
                            };
                            var leadAutoPublishPayload = JsonConvert.SerializeObject(leadAutoPublish);
                            //Auto Publishing Trigger , this is ready for publishing
                            _efoService.PublishSQSMessage(_efoSettings.LeadAutoPublishQueue, leadAutoPublishPayload, "Lead Auto Publish Queue");
                        }

                        MetricUtils.RecordCounter(MetricConstants.ProcessLead.PROCESS_LEAD_COUNT, metaData);
                    });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.ProcessLead.PROCESS_LEAD_GENERAL_ERROR_COUNT, metaData);

                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {errrorMessage}, StackTrace: {ex.StackTrace}]");

                // Send to DLQ
                _efoService.PublishSQSMessage(_site.ProcessLeadDLQQueueUrl, record.Body, "ProcessLead DLQ");
            }
            finally
            {
                Console.WriteLine($"Deleting message with {eventInfo}");
                DeleteMessage(record.ReceiptHandle);
                Console.WriteLine($"Deleted message with {eventInfo}");

                stopWatch.Stop();

                double durationInSecods = stopWatch.Elapsed.TotalSeconds;

                LogUtils.LogInfo($"Process Lead Handler finished. {eventInfo} ElapsedInSeconds: [{durationInSecods}].");
            }

            return Task.CompletedTask;
        }

        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _site.ProcessLeadQueueUrl,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Successfully deleted message. ReceiptID: {receiptHandle} from {_site.ProcessLeadQueueUrl}");
        }
    }
}
