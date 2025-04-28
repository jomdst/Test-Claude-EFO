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
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using Newtonsoft.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ProcessLead
{
    public interface IProcessLeadHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class ProcessLeadHandler : IProcessLeadHandler
    {
        AmazonSQSClient _client;

        EfoSettings _efoSettings;
        IEfoService _efoService;
        IAdestraRepository _adestraRepository;

        public ProcessLeadHandler(EfoSettings efoSettings, IEfoService efoService, IAdestraRepository adestraRepository)
        {
            _efoSettings = efoSettings;
            _efoService = efoService;
            _adestraRepository = adestraRepository;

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

            try
            {
                var message = JsonConvert.DeserializeObject<EFOSubmissionEntryModel>(record.Body);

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

                Console.WriteLine($"Processing CampaignId [{message.CampaignId}] FormId [{message.FormId}] Email [{message.Email}]");

                MetricUtils.TrackDuration(
                    MetricConstants.ProcessLead.PROCESS_LEAD_HANDLER_DURATION,
                    async () =>
                    {
                        var result = _efoService.ProcessLead(message.CampaignId, message.FormId, message.Email);
                        stopWatch.Stop();
                        durationInSecods = stopWatch.Elapsed.TotalSeconds;
                        Console.WriteLine($"Done Processing CampaignId [{message.CampaignId}] FormId [{message.FormId}] Email [{message.Email}]. Errors[{!result}]. ElapsedInSeconds:[{durationInSecods}].");
                    });

                MetricUtils.RecordCounter(
                    MetricConstants.ProcessLead.PROCESS_LEAD_COUNT,
                        additionalInfo: new Dictionary<string, string> {
                            { "CampaignId", message.CampaignId.ToString()},
                            { "FormId", message.FormId.ToString()},
                            { "Email", message.Email}
                        });

                Console.WriteLine($"Deleting message with CampaignId [{message.CampaignId}] FormId [{message.FormId}] Email [{message.Email}]");
                DeleteMessage(record.ReceiptHandle);
                Console.WriteLine($"Deleted message with CampaignId [{message.CampaignId}] FormId [{message.FormId}] Email [{message.Email}]");

            }
            catch (Exception ex)
            {
                var messageRequest = new SendMessageRequest(_efoSettings.ProcessLeadQueueUrl, JsonConvert.SerializeObject(record));
                _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();

                stopWatch.Stop();                

                durationInSecods = stopWatch.Elapsed.TotalSeconds;
                DeleteMessage(record.ReceiptHandle);
                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}].ElapsedInSeconds:[{durationInSecods}].  Exception: {errrorMessage}, StackTrace: {ex.StackTrace}]");

                MetricUtils.RecordCounter(MetricConstants.ProcessLead.PROCESS_LEAD_GENERAL_ERROR_COUNT);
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
