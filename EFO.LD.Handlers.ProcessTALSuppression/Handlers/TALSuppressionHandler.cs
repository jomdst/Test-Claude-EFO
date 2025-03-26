using System.Diagnostics;
using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ProcessTALSuppression.Handlers
{

    public interface ITALSuppressionHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class TALSuppressionHandler : ITALSuppressionHandler
    {
        AmazonSQSClient _client;

        LeadFileSettings _leadFileSettings;
        ITALSuppressionService _talSuppressionService;

        public TALSuppressionHandler(LeadFileSettings leadFileSettings, ITALSuppressionService talSuppressionService) 
        {
            _leadFileSettings = leadFileSettings;
            _talSuppressionService = talSuppressionService;

            var region = RegionEndpoint.GetBySystemName(leadFileSettings.AWSRegion);
            _client = new AmazonSQSClient(region);
        }

        public Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            double durationInSecods;

            try
            {
                var message = JsonConvert.DeserializeObject<TALSuppressionProcessModel>(record.Body);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                Console.WriteLine($"Processing TAL suppression Id [{message.Id}].");

                MetricUtils.TrackDuration(
                    MetricConstants.TALSuppression.PROCESS_TALSUPPRESSION_HANDLER_DURATION,
                    async () =>
                    {
                        var result = _talSuppressionService.ProcessSuppression(message.Id);
                        stopWatch.Stop();
                        durationInSecods = stopWatch.Elapsed.TotalSeconds;
                        Console.WriteLine($"Done processing TAL suppression Id [{message.Id}].");
                    });

                MetricUtils.RecordCounter(
                    MetricConstants.TALSuppression.PROCESS_TALSUPPRESSION_COUNT,
                        additionalInfo: new Dictionary<string, string> {
                            { "Id", message.Id}
                        });

                Console.WriteLine($"Deleting message with TAL suppression Id [{message.Id}]");
                DeleteMessage(record.ReceiptHandle);
                Console.WriteLine($"Deleted message with TAL suppression Id [{message.Id}]");

            }
            catch (Exception ex)
            {
                var messageRequest = new SendMessageRequest(_leadFileSettings.TALSuppressionQueueUrl, JsonConvert.SerializeObject(record));
                _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();

                stopWatch.Stop();

                durationInSecods = stopWatch.Elapsed.TotalSeconds;
                DeleteMessage(record.ReceiptHandle);
                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}].ElapsedInSeconds:[{durationInSecods}].  Exception: {errrorMessage}, StackTrace: {ex.StackTrace}]");

                MetricUtils.RecordCounter(MetricConstants.TALSuppression.PROCESS_TALSUPPRESSION_GENERAL_ERROR_COUNT);
            }
            return Task.CompletedTask;
        }

        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _leadFileSettings.TALSuppressionQueueUrl,
                ReceiptHandle = receiptHandle
            });
        }
    }
}
