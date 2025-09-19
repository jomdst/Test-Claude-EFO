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
        private readonly IEfoService _efoService;
        private readonly EfoSettings _efoSettings;
        private readonly Dictionary<short, Action<LeadAutoUploadPublishingModel>> _actions = new Dictionary<short, Action<LeadAutoUploadPublishingModel>>();

        AmazonSQSClient _client;

        public LeadAutoUploadSchedulerHandler(ILeadAutoUploadService leadAutoUploadService, EfoSettings efoSettings, IEfoService efoService)
        {
            _leadAutoUploadService = leadAutoUploadService;
            _efoService = efoService;
            _efoSettings = efoSettings;
            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);
            _client = new AmazonSQSClient(region);


            _actions.Add((short)LeadAutoUploadActions.Init, CreateInitLeadAutoUploadRecord());
            _actions.Add((short)LeadAutoUploadActions.Publish, Publish());
            _actions.Add((short)LeadAutoUploadActions.LogRecord, LogRecord());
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

                var existingRecord = _leadAutoUploadService.GetRepoAutoUploads(new LeadAutoUploadRequestModel
                {
                    LeadAutoUploadInfo = new LeadAutoUploadDto
                    {
                        CampaignId = message.CampaignId
                    }
                });
                
                //_leadAutoUploadRepository.GetUploadHeaderRecords(x => x.CampaignId == leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId).FirstOrDefault();

                if (existingRecord != null)
                {
                    LogUtils.LogERROR($"Auto lead upload configuration already exists for campaignId [{leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId}]");
                    return;
                }

                var result = _leadAutoUploadService.CreateAutoLeadUpload(leadAutoUploadRequest).GetAwaiter().GetResult();
            };
        }

        private Action<LeadAutoUploadPublishingModel> LogRecord()
        {
            return message =>
            {
                Console.WriteLine("Entered LogRecord");              
                _leadAutoUploadService.LogRecord(message.CampaignId, message.Success, message.Remarks, message.PublishedBy, LeadAutoUploadActions.Publish);
            };
        }

        private Action<LeadAutoUploadPublishingModel> Publish()
        {
            return message =>
            {
                Console.WriteLine("Entered Publish");

                var submissionData = _efoService.GetEfoSubmission(new GetEfoSubmissionRequestModel
                {
                    FormId = message.FormId,
                    CampaignId = message.CampaignId,
                    Email = message.Email
                }).GetAwaiter().GetResult();

                if (submissionData == null)
                {
                    Console.WriteLine($"No submission data found for CampaignId: {message.CampaignId}, FormId: {message.FormId}, Email: {message.Email}");
                    return;
                }
               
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

                Console.WriteLine("Started Checking data");
                if (!_leadAutoUploadService.PublishAutoLeadUpload(leadAutoUploadRequest).GetAwaiter().GetResult())
                {
                    Console.WriteLine("Completed Auto Publish checking but with errors. will not proceed to convertr publisher");
                    return;
                }

                Console.WriteLine("Auto Publish Checks Done. will now procceed to convertr publisher");

                var request = new ConvertrLeadUploadModel
                {
                    Tag = 0,                  
                    ExtractedLead = new EFOSubmissionModel
                    {
                        Id = submissionData.Id,
                        Email = message.Email,
                        CampaignId = message.CampaignId,
                        FormId = message.FormId,
                        MergedDetailsJson = submissionData.MergedDetailsJson
                    },
                    CreatedByUserId = (int)submissionData.CreatedBy,
                    UploadedByEmail = submissionData.Email,
                    CampaignId = message.CampaignId,
                    FormId = message.FormId,
                    Email = message.Email
                };

                var payload = JsonConvert.SerializeObject(request);
               _efoService.PublishSQSMessage(_efoSettings.ConvertrLeadUploadQueue, payload, "Convertr Lead Upload Via LeadAutoUpload worker.");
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
