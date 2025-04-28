using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using EFO.LD.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadFile
{
    public interface ILeadFileHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }
    public class LeadFileHandler : ILeadFileHandler
    {
        AmazonSQSClient _client;
        EfoSettings _efoSettings;
        LeadFileSettings _leadFileSettings;
        ILeadFile _leadFileService;

        public LeadFileHandler(LeadFileSettings leadFileSettings, EfoSettings efoSettings, ILeadFile leadFileService)
        {
            _leadFileSettings = leadFileSettings;
            _leadFileService = leadFileService;
            _efoSettings = efoSettings;

            var region = RegionEndpoint.GetBySystemName(_leadFileSettings.AWSRegion);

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
            double durationInSecods;
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            var username = string.Empty;

            if (_leadFileService == null)            
                throw new Exception("undefined settings");            

            Console.WriteLine($"Settings : {JsonConvert.SerializeObject(_leadFileService)}");
           
            try
            {
                var message = JsonConvert.DeserializeObject<LeadFileRequestModel>(record.Body);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }
                username = message.Username;
                var result = _leadFileService.GenerateLeadFile(message).GetAwaiter().GetResult();
                stopWatch.Stop();
                durationInSecods = stopWatch.Elapsed.TotalSeconds;
                Console.WriteLine($"DoneProcessing CID[{message.CampaignId}] FormId[{message.FormId}] Username:[{username}]. ElapsedInSeconds:[{durationInSecods}].");

                DeleteMessage(record.ReceiptHandle);
            }
            catch (Exception ex)
            {
                var messageRequest = new SendMessageRequest(_leadFileSettings.LeadFileDlqUrl, record.Body);
                _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();


                DeleteMessage(record.ReceiptHandle);

                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {errrorMessage}, StackTrace: {ex.StackTrace}. Username:[{username}]");
            }
            return Task.CompletedTask;
        }


        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _leadFileSettings.LeadFileQueueUrl,
                ReceiptHandle = receiptHandle
            });
        }
    }
}
