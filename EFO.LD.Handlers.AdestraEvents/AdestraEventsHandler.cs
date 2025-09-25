using Amazon;
using Amazon.Lambda.Core;
using Amazon.Runtime.Internal.Transform;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Web;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.AdestraEvents
{
    public interface IAdestraEventsHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class AdestraEventsHandler : IAdestraEventsHandler
    {
        private readonly AmazonSQSClient _client;
        private readonly EfoSettings _efoSettings;
        private readonly ICmsSiteListSettings _siteListSettings;
        private readonly IAdestraService _adestraService;
        private readonly IEfoService _efoService;
        private CmsSettings _site;

        public AdestraEventsHandler(
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IEfoService efoService,
            IAdestraService adestraService)
        {
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraService = adestraService;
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

            Console.WriteLine($"Adestra Event Handler started. MesssageId: {record.MessageId}");

            try
            {
                var message = JsonConvert.DeserializeObject<AdestraEventPublishModel>(record.Body);

                _site = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == message.WorkspaceId);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    LogUtils.LogERROR($"Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                eventInfo = $"WorkspaceId: [{message.WorkspaceId}] CampaignId: [{message.CampaignId}] LaunchId: [{message.LaunchId}] Email: [{message.Email}]";

                metaData = new Dictionary<string, string> {
                    { "WorkspaceId", message.WorkspaceId.ToString()},
                    { "CampaignId", message.CampaignId.ToString()},
                    { "LaunchId", message.LaunchId.ToString()},
                    { "Email", message.Email}
                };

                LogUtils.LogInfo($"Processing {eventInfo}");

                MetricUtils.TrackDuration(
                    MetricConstants.AdestraEvent.PROCESS_ADESTRA_EVENT_DURATION,
                    async () =>
                    {

                        var cQsList = new Dictionary<string, string>();

                        var adestraEvents = _adestraService.GetItemClickEventList(message.WorkspaceId, message.CampaignId, message.LaunchId, message.ContactId, message.LeadsListItemId);

                        if (adestraEvents != null && adestraEvents.Any())
                        {
                            int formId = 0;
                            string? cq1Response = string.Empty;
                            string? cq2Response = string.Empty;

                            foreach (var evnt in adestraEvents)
                            {
                                if (!string.IsNullOrWhiteSpace(evnt.LinkUrl))
                                {
                                    var queryString = new Uri(evnt.LinkUrl).Query;

                                    if (queryString.ToLower().Contains("frm="))
                                    {
                                        if (!Int32.TryParse(HttpUtility.ParseQueryString(queryString).Get("frm"), out formId))
                                        {
                                            LogUtils.LogInfo($"Invalid FormId {eventInfo}");
                                        }
                                    }

                                    if (queryString.ToLower().Contains("cq1"))
                                    {
                                        cq1Response = HttpUtility.ParseQueryString(queryString).Get("cq1");
                                    }
                                    else
                                    {
                                        LogUtils.LogInfo($"CQ1 not found {eventInfo}");
                                    }

                                    if (queryString.ToLower().Contains("cq2"))
                                    {
                                        cq2Response = HttpUtility.ParseQueryString(queryString).Get("cq2");
                                    }
                                    else
                                    {
                                        LogUtils.LogInfo($"CQ2 not found {eventInfo}");
                                    }

                                    var queryParams = HttpUtility.ParseQueryString(queryString);

                                    var cQs = queryParams.AllKeys
                                              .Where(key => key.StartsWith("cq", StringComparison.OrdinalIgnoreCase))
                                              .ToDictionary(key => (key.StartsWith("cq") ? $"cq_response{key.Substring(2)}__c" : key), key => queryParams[key]);

                                    if (cQs != null && cQs.Any())
                                    {
                                        foreach(var cq in cQs)
                                        {
                                            if (!cQsList.Any(a => a.Key == cq.Key))
                                            {
                                                cQsList.Add(cq.Key, cq.Value.Replace("_", " "));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        LogUtils.LogInfo($"Custom Question not found {eventInfo}");
                                    }
                                }
                            }

                            // get second touch
                            var secondTouch = _adestraService.GetSecondTouch(message.CampaignId, message.ContactId, message.WorkspaceId);

                            // publish event to process lead queue
                            var entry = new EntryResultModel
                            {
                                WorkspaceId = message.WorkspaceId,
                                CampaignId = message.CampaignId,
                                Email = message.Email,
                                FormId = formId,
                                PublisherCreatedDate = DateTime.Now,
                                AssetDownloaded = "",
                                LinkUrl = adestraEvents.LastOrDefault().LinkUrl,
                                Cq1Response = cq1Response,
                                Cq2Response = cq2Response,
                                SecondTouchAsset = secondTouch != null ? secondTouch.SecondTouchAsset : string.Empty,
                                SecondTouchTimestamp = secondTouch != null ? secondTouch.SecondTouchTimestamp : null,
                                CustomQuestionReponses = cQsList
                            };

                            entry.JsonResult = JsonConvert.SerializeObject(entry);

                            _efoService.PublishSQSMessage(_site.SaveLeadQueueUrl, JsonConvert.SerializeObject(entry), "SaveLead entry");
                        }
                        else
                        {
                            //TODO: decide what to do in this case
                            LogUtils.LogERROR($"Unable to get click event for {eventInfo}.");
                        }

                        LogUtils.LogInfo($"Done Processing  {eventInfo}.");

                        MetricUtils.RecordCounter(MetricConstants.AdestraEvent.PROCESS_ADESTRA_EVENT_PROCESSED, metaData);
                    });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.AdestraEvent.PROCESS_ADESTRA_EVENT_ERROR, metaData);

                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {errrorMessage}, StackTrace: {ex.StackTrace}]");

                // Send to DLQ
                _efoService.PublishSQSMessage(_site.ProcessAdestaEventDLQQueueUrl, JsonConvert.SerializeObject(record.Body), "AdestraEvent DLQ");
            }
            finally
            {
                Console.WriteLine($"Deleting message with {eventInfo}");
                DeleteMessage(record.ReceiptHandle);
                Console.WriteLine($"Deleted message with {eventInfo}");

                stopWatch.Stop();

                double durationInSecods = stopWatch.Elapsed.TotalSeconds;

                LogUtils.LogInfo($"Adestra Event Handler finished. {eventInfo} ElapsedInSeconds: [{durationInSecods}].");
            }

            return Task.CompletedTask;
        }

        private void DeleteMessage(string receiptHandle)
        {
            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _site.ProcessAdestaEventQueueUrl,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Successfully deleted message. ReceiptID: {receiptHandle} from {_site.ProcessAdestaEventQueueUrl}");
        }
    }
}
