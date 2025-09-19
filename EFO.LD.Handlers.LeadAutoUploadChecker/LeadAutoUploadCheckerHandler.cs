using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.LeadAutoUpload;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadAutoUploadChecker
{
    public interface ILeadAutoUploadCheckerHandler : IHandler
    {
        Task Handle(SQSMessage message, ILambdaContext context);

    }
    public class LeadAutoUploadCheckerHandler : ILeadAutoUploadCheckerHandler
    {
        private readonly ILeadAutoUploadService _leadAutoUploadService;
        private readonly EfoSettings _efoSettings;

        AmazonSQSClient _client;

        public LeadAutoUploadCheckerHandler(ILeadAutoUploadService leadAutoUploadService, EfoSettings efoSettings   )
        {
            _leadAutoUploadService = leadAutoUploadService;
            _efoSettings = efoSettings;
            var region = Amazon.RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);
            _client = new AmazonSQSClient(region);
        }

        public Task Handle(SQSMessage record, ILambdaContext context)
        {
            try
            {
                var message = JsonConvert.DeserializeObject<LeadAutoUploadCheckerModel>(record.Body);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    LogUtils.LogERROR($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                //Gets all active
                var activeUploads = _leadAutoUploadService.GetAutoUploads(new LeadAutoUploadRequestModel
                {
                    LeadAutoUploadInfo = new Core.Dto.LeadAutoUploadDto
                    {
                        CampaignId = 0
                    }
                }).GetAwaiter().GetResult();



            }
            catch (Exception ex)
            {
                LogUtils.LogERROR($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {ex.Message}, StackTrace: {ex.StackTrace}.");


                var messageRequest = new SendMessageRequest(_efoSettings.LeadAutoPublishCheckerDLQ, JsonConvert.SerializeObject(record));
                _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();

                DeleteMessage(record.ReceiptHandle);
                throw;
            }
            return Task.CompletedTask;
        }

        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _efoSettings.LeadAutoPublishCheckerQueue,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Successfully deleted message. ReceiptID: {receiptHandle} from {_efoSettings.LeadAutoPublishCheckerQueue}");
        }
    }
}
