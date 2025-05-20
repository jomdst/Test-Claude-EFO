using System.Diagnostics;
using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraEvents
{
    public interface IAdestraEventsHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class AdestraEventsHandler : IAdestraEventsHandler
    {
        AmazonSQSClient _client;

        EfoSettings _efoSettings;
        IAdestraService _adestraService;

        public AdestraEventsHandler(EfoSettings efoSettings, IAdestraService adestraService)
        {
            _efoSettings = efoSettings;
            _adestraService = adestraService;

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
            double durationInSecods;

            Dictionary<string, string> metaData = new Dictionary<string, string>();
            string eventInfo = string.Empty;

            LogUtils.LogInfo($"Adestra Event Handler started.");

            try
            {
                var listItem = JsonConvert.DeserializeObject<AdestraLeadsListItemModel>(record.Body);

                if (listItem == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    LogUtils.LogERROR($"Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                eventInfo = $"WorkspaceId: [{listItem.WorkspaceId}] CampaignId: [{listItem.CampaignId}] LaunchId: [{listItem.LaunchId}] Email: [{listItem.Email}]";

                metaData = new Dictionary<string, string> {
                    { "WorkspaceId", listItem.WorkspaceId.ToString()},
                    { "CampaignId", listItem.CampaignId.ToString()},
                    { "LaunchId", listItem.LaunchId.ToString()},
                    { "Email", listItem.Email}
                };

                LogUtils.LogInfo($"Processing {eventInfo}");

                MetricUtils.TrackDuration(
                    MetricConstants.AdestraEvent.PROCESS_ADESTRA_EVENT_DURATION,
                    async () =>
                    {
                        var adestraEventModel = _adestraService.GetItemClickEvent(listItem.WorkspaceId, listItem.CampaignId, listItem.LaunchId, listItem.ContactId, listItem.Id);

                        if (adestraEventModel != null)
                        {
                            // publish event to process lead queue
                        }

                        Console.WriteLine($"Done Processing  {eventInfo}.");
                    });

                MetricUtils.RecordCounter(
                    MetricConstants.AdestraEvent.PROCESS_ADESTRA_EVENT_PROCESSED,
                        additionalInfo: new Dictionary<string, string> {
                            { "WorkspaceId", listItem.WorkspaceId.ToString()},
                            { "CampaignId", listItem.CampaignId.ToString()},
                            { "LaunchId", listItem.LaunchId.ToString()},
                            { "Email", listItem.Email},
                        });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.AdestraEvent.PROCESS_ADESTRA_EVENT_ERROR, metaData);

                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {errrorMessage}, StackTrace: {ex.StackTrace}]");
            }
            finally
            {
                Console.WriteLine($"Deleting message with {eventInfo}");
                DeleteMessage(record.ReceiptHandle);
                Console.WriteLine($"Deleted message with {eventInfo}");

                stopWatch.Stop();

                durationInSecods = stopWatch.Elapsed.TotalSeconds;

                LogUtils.LogInfo($"Adestra Event Handler finished. {eventInfo} ElapsedInSeconds: [{durationInSecods}].");
            }
            
            return Task.CompletedTask;
        }

        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _efoSettings.ProcessLeadQueueUrl,
                ReceiptHandle = receiptHandle
            });
        }
    }
}
