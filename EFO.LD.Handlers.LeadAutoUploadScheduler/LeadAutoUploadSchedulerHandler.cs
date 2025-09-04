using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.ConvertrLeadUpload;
using EFO.LD.Core.Models.LeadAutoUpload;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using EFO.LD.Lambda.Base.Settings;
using Newtonsoft.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadAutoUploadScheduler
{
    public interface ILeadAutoUploadSchedulerHandler : IHandler
    {
        Task Handle(SQSMessage message, ILambdaContext context);
    }

    public class LeadAutoUploadSchedulerHandler : ILeadAutoUploadSchedulerHandler
    {

        private readonly ILeadAutoUploadService _leadAutoUploadService;
        private readonly EfoSettings _efoSettings;
        private readonly Dictionary<short, Action<LeadAutoUploadPublishingModel>> _actions = new Dictionary<short, Action<LeadAutoUploadPublishingModel>>();

        AmazonSQSClient _client;      

        public LeadAutoUploadSchedulerHandler(ILeadAutoUploadService leadAutoUploadService, EfoSettings efoSettings)
        {
            _leadAutoUploadService = leadAutoUploadService;
            _efoSettings = efoSettings;
            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);
            _client = new AmazonSQSClient(region);


            _actions.Add(1, CreateInitLeadAutoUploadRecord());
            _actions.Add(4, Publish());
        }

        public Task Handle(SQSMessage record, ILambdaContext context)
        {
            //Either init entry or publish to lead upload queue

            try
            {
                var message = JsonConvert.DeserializeObject<LeadAutoUploadPublishingModel>(record.Body);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    LogUtils.LogERROR($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }


                //Depeding on the action , call the respective method   
                _actions[(short)message.Actions].Invoke(message);

            }
            catch (Exception ex)
            {
                LogUtils.LogERROR($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {ex.Message}, StackTrace: {ex.StackTrace}.");


                var messageRequest = new SendMessageRequest(_efoSettings.LeadAutoPublishDLQ, JsonConvert.SerializeObject(record));
                _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();

                DeleteMessage(record.ReceiptHandle);
            }

            return Task.CompletedTask;
        }

        private Action<LeadAutoUploadPublishingModel> CreateInitLeadAutoUploadRecord()
        {
            return message =>
            {
                Console.WriteLine("Entered CreateInitLeadAutoUploadRecord");
                var leadAutoUploadRequest = new LeadAutoUploadRequestModel()
                {
                    Action = LeadAutoUploadActions.Init,
                    LeadAutoUploadInfo = new LeadAutoUploadDto()
                    {
                        CampaignId = message.CampaignId,
                        PublishedBy = message.PublishedBy
                    }
                };
                var result = _leadAutoUploadService.CreateAutoLeadUpload(leadAutoUploadRequest).GetAwaiter().GetResult();
            };
        }

        private Action<LeadAutoUploadPublishingModel> Publish()
        {
            return message =>
            {
                Console.WriteLine("Entered Publish");

                var leadAutoUploadRequest = new LeadAutoUploadRequestModel
                {
                    Action = LeadAutoUploadActions.Publish,
                    ConvertrLeadUpload = new ConvertrLeadUploadModel
                    {
                        Email = message.Email,
                        CampaignId = message.CampaignId,
                        FormId = message.FormId
                    },
                    LeadAutoUploadInfo = new LeadAutoUploadDto
                    {
                        PublishedBy = message.PublishedBy
                    }
                };

                if (!_leadAutoUploadService.PublishAutoLeadUpload(leadAutoUploadRequest).GetAwaiter().GetResult())
                {
                    Console.WriteLine("Completed Publish but with errors.");
                    return;
                }
                

                Console.WriteLine("Completed Publish. Now sending to convertr publisher queue");


                //TODO : Add to covnertr publisher queue

            };
        }


        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _efoSettings.LeadAutoPublishQueue,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Successfully deleted message. ReceiptID: {receiptHandle} from {_efoSettings.LeadAutoPublishQueue}");
        }
    }
}
