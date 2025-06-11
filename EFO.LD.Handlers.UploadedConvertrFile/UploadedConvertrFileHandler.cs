using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.UploadedConvertr;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using EFO.LD.Service;
using Newtonsoft.Json;
using PostmarkDotNet.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.UploadedConvertrFile
{
    public interface IUploadedConvertrFileHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }
    public class UploadedConvertrFileHandler : IUploadedConvertrFileHandler
    {
        AmazonSQSClient _client;
        
        EfoSettings _efoSettings;
        LeadFileSettings _leadFileSettings;
        private readonly IEfoService _efoService;
        private readonly IConvertrService _convertrService;

        public UploadedConvertrFileHandler(
            LeadFileSettings leadFileSettings, 
            EfoSettings efoSettings, 
            IEfoService efoService,
            IConvertrService convertrService)
        {
            _efoSettings = efoSettings;
            _leadFileSettings = leadFileSettings;
            _efoService = efoService;
            _convertrService = convertrService;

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

            Console.WriteLine($"Initializing uploaded convertr file.");

            try
            {
                var message = JsonConvert.DeserializeObject<GenerateUploadedConvertrFileModel>(record.Body);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                var convertrFile = _convertrService.GetConvertrFileById(message.UploadedFileId);

                if (convertrFile != null)
                {
                    Console.WriteLine($"Uploaded convertr file - Successfully retrieved: Convertr file dont exist UploadedConvertrFileId[{convertrFile.Id}] CID[{convertrFile.CampaignId}] FormId[{convertrFile.FormId}]");

                    var result = _convertrService.ExtractUploadedFile(convertrFile.Id, convertrFile.CampaignId, convertrFile.FormId, message.RecordStatus).GetAwaiter().GetResult();
                
                    if (result)
                    {
                        Console.WriteLine($"Uploaded convertr file - Successfully generated file: UploadedConvertrFileId[{convertrFile.Id}] CID[{convertrFile.CampaignId}] FormId[{convertrFile.FormId}]");
                    }
                    else
                    {
                        Console.WriteLine($"Uploaded convertr file - Failed to generated file: UploadedConvertrFileId[{convertrFile.Id}] CID[{convertrFile.CampaignId}] FormId[{convertrFile.FormId}]");
                    }
                }
                else
                {
                    Console.WriteLine($"Uploaded convertr file - Error: Convertr file dont exist UploadedConvertrFileId[{message.UploadedFileId}]");
                }

                DeleteMessage(record.ReceiptHandle);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Uploaded convertr file - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");

                // Send to DLQ
                _efoService.PublishSQSMessage(_leadFileSettings.UploadedConvertFileDLQ, JsonConvert.SerializeObject(record.Body), "UploadedFileHandler DLQ");

                DeleteMessage(record.ReceiptHandle);
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            
            Console.WriteLine($"Done processing uploaded convertr file - {elapsedTime}");

            return Task.CompletedTask;
        }

        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _leadFileSettings.UploadedConvertFileQueue,
                ReceiptHandle = receiptHandle
            });
        }
    }
}
