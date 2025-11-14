using Amazon.SQS.Model;
using DocumentFormat.OpenXml.Office2010.Excel;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.LeadAutoUpload;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class LeadAutoUploadService : ILeadAutoUploadService
    {
        private readonly IConvertrGateway _convertrGateway;
        private readonly ILeadAutoUploadRepository _leadAutoUploadRepository;
        private readonly IEfoSubmissionRepository _efoSubmissionRepository;
        private readonly ISQSPublisher _sqsPublisher;
        private readonly EfoSettings _efoSettings;

        public LeadAutoUploadService(IConvertrGateway convertrGateay, ILeadAutoUploadRepository leadAutoUploadRepository,
               IEfoSubmissionRepository efoSubmissionRepository, ISQSPublisher sqsPublisher, EfoSettings efoSettings)
        {
            _convertrGateway = convertrGateay;
            _leadAutoUploadRepository = leadAutoUploadRepository;
            _efoSubmissionRepository = efoSubmissionRepository;
            _sqsPublisher = sqsPublisher;
            _efoSettings = efoSettings;
        }

        public Task<LeadAutoUploadResponseModel> CreateAutoLeadUpload(LeadAutoUploadRequestModel leadAutoUploadRequest)
        {
            //var existingRecord = _leadAutoUploadRepository.GetUploadHeaderRecords(x => x.CampaignId == leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId).FirstOrDefault();

            //if (existingRecord != null)
            //{
            //    LogUtils.LogERROR($"Auto lead upload configuration already exists for campaignId [{leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId}]");
            //    return Task.FromResult(new LeadAutoUploadResponseModel());
            //}

            var result = _leadAutoUploadRepository.UpsertUploadHeader(leadAutoUploadRequest.LeadAutoUploadInfo);
            this.LogRecord(result.Id, success: true, $"Success", leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, LeadAutoUploadActions.Init);


            return Task.FromResult(new LeadAutoUploadResponseModel
            {
                Errors = new List<string>(),
                Data = new ListResponseData<LeadAutoUploadDto>
                {
                    Items = [result],
                    TotalCount = 1
                }
            });
        }

        public async Task<LeadAutoUploadResponseModel> GetAutoUploads(LeadAutoUploadRequestModel leadAutoUploadRequest)
        {
            //Gets the list of auto uploads from Convertr base on campaign id
            var convertrLeads = _convertrGateway.GetLeadsAutoUpload(leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId);
            var leadAutoUploadDto = new List<LeadAutoUploadDto>();

            foreach (var lead in convertrLeads)
            {
                //now get the leads in queue from EFO dynamo
                var totalLeadsInQueue = await _efoSubmissionRepository.GetLeadsInQueue(new EfoRecordsByCampaignAndFormIdRequestModel
                {
                    CampaignId = lead.CampaignId
                });

                lead.LeadsInQueue = totalLeadsInQueue.TotalCount;

                var leadAutoUploadConfigs = _leadAutoUploadRepository.GetUploadHeaderRecords(x => x.CampaignId == lead.CampaignId).FirstOrDefault();

                if (leadAutoUploadConfigs == null)
                    continue;

                lead.Active = leadAutoUploadConfigs.Active;
                lead.CronSchedule = leadAutoUploadConfigs.CronSchedule;
                lead.PublishedBy = leadAutoUploadConfigs.PublishedBy;
                lead.TotalOrder = leadAutoUploadConfigs.TotalOrder;
                lead.CampaignDomainLimit = leadAutoUploadConfigs.CampaignDomainLimit;
                lead.PublisheEnd = leadAutoUploadConfigs.PublisheEnd;
                lead.PublisheStart = leadAutoUploadConfigs.PublisheStart;
                lead.Failed = leadAutoUploadConfigs.Failed;
                lead.CreatedOn = leadAutoUploadConfigs.CreatedOn;
                lead.UpdatedOn = leadAutoUploadConfigs.UpdatedOn;
                lead.TotalPublished = leadAutoUploadConfigs.TotalPublished;
                lead.Id = leadAutoUploadConfigs.Id;
                lead.LeadAutoUploadRecords = leadAutoUploadConfigs.LeadAutoUploadRecords;

                leadAutoUploadDto.Add(lead);
            }

            return new LeadAutoUploadResponseModel
            {
                Data = new Core.Models.Base.ListResponseData<LeadAutoUploadDto>
                {
                    Items = [.. leadAutoUploadDto],
                    TotalCount = leadAutoUploadDto.Count
                }
            };

            //return Task.FromResult(new LeadAutoUploadResponseModel
            //{
            //    Data = new Core.Models.Base.ListResponseData<LeadAutoUploadDto>
            //    {
            //        Items = [.. convertrLeads],
            //        TotalCount = convertrLeads.Count
            //    }
            //});
        }

        public Task<bool> PublishAutoLeadUpload(LeadAutoUploadRequestModel leadAutoUploadRequest)
        {
            var campaignConfig = _leadAutoUploadRepository.GetUploadHeaderRecords(x => x.CampaignId == leadAutoUploadRequest.ConvertrLeadUpload.CampaignId &&
                 x.Active == true &&
                 x.StartDate <= DateTime.UtcNow && x.EndDate >= DateTime.UtcNow
             ).FirstOrDefault();

            if (campaignConfig == null)
            {
                LogUtils.LogERROR($"No active auto upload configuration found or publish period elapsed. Campaign[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}].");
                return Task.FromResult(false);
            }

            if (leadAutoUploadRequest.ConvertrLeadUpload == null)
            {
                LogUtils.LogERROR($"ConvertrLeadUpload is null. campaignId[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]");
                LogRecord(campaignConfig.Id, false, $"ConvertrLeadUpload is null. campaignId[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]",
                    leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, LeadAutoUploadActions.Publish);
                return Task.FromResult(false);
            }

            if (string.IsNullOrEmpty(leadAutoUploadRequest.ConvertrLeadUpload.Email))
            {
                LogUtils.LogERROR($"Email is null or empty. campaignId[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]");
                LogRecord(campaignConfig.Id, false, $"Email is null or empty. campaignId[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]",
                  leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, LeadAutoUploadActions.Publish);
                return Task.FromResult(false);
            }

            var domainCheck = CheckDomain(leadAutoUploadRequest.ConvertrLeadUpload.Email, campaignConfig.CampaignDomainLimit, campaignConfig.CampaignId);

            if (!domainCheck)
            {
                LogRecord(campaignConfig.Id, false,
                    $"Domain [{leadAutoUploadRequest.ConvertrLeadUpload.Email.Split('@').LastOrDefault()}] limit [{campaignConfig.CampaignDomainLimit}] exceeded for this campaign[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]",
                    leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, LeadAutoUploadActions.Publish);
                return Task.FromResult(false);
            }

            if (leadAutoUploadRequest.ConvertrLeadUpload.FormId == 0)
            {
                LogUtils.LogERROR($"FormId is required. campaignId[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]");
                LogRecord(campaignConfig.Id, false, $"FormId is required. campaignId[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]",
                  leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, LeadAutoUploadActions.Publish);
                return Task.FromResult(false);
            }


            var campaigLeads =  _convertrGateway.GetLeadsAutoUpload(leadAutoUploadRequest.ConvertrLeadUpload.CampaignId).FirstOrDefault();

            //Assuming TotalPublish plus 1 if we consider the current lead to be published
            if (campaigLeads.Valid >= campaignConfig.TotalOrder)
            {
                var errorMsg = $"Exceeded total order[{campaignConfig.TotalOrder}]. totalpublished[{campaignConfig.TotalPublished}]. campaignId[{leadAutoUploadRequest.ConvertrLeadUpload.CampaignId}]";
                LogUtils.LogERROR(errorMsg);
                LogRecord(campaignConfig.Id, false, errorMsg, leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, LeadAutoUploadActions.Publish);

                //Deactivate the auto upload config
                _leadAutoUploadRepository.UpsertUploadHeader(new LeadAutoUploadDto
                {
                    Id = campaignConfig.Id,
                    Active = false,
                    PublishedBy = leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy
                });

                return Task.FromResult(false);
            }


            var payload = JsonConvert.SerializeObject(leadAutoUploadRequest.ConvertrLeadUpload);

            Console.WriteLine($"sending payload cid[{campaignConfig.Id}] to publisher.");
            //PublishSQSMessage(_efoSettings.ConvertrLeadUploadQueue, payload, "Convertr Lead Upload Via API");

            LogRecord(campaignConfig.Id, true, "Success", leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, LeadAutoUploadActions.Publish);

            return Task.FromResult(true);
        }

        public Task<LeadAutoUploadResponseModel> UpdateAutoLeadUpload(LeadAutoUploadRequestModel leadAutoUploadRequest)
        {
            var response = new LeadAutoUploadResponseModel();

            if (leadAutoUploadRequest.LeadAutoUploadInfo == null || leadAutoUploadRequest.LeadAutoUploadInfo.Id <= 0 || leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId <= 0)
                throw new ArgumentNullException("LeadAutoUploadInfo, campaignId or Id is null");

            if (leadAutoUploadRequest.Action == 0)
                throw new ArgumentNullException("Action is required");


            if (leadAutoUploadRequest.Action == LeadAutoUploadActions.Activate)
            {
                leadAutoUploadRequest.LeadAutoUploadInfo.Active = true;
            }

            if (leadAutoUploadRequest.Action == LeadAutoUploadActions.Update)
            {
                if (leadAutoUploadRequest.LeadAutoUploadInfo.CampaignStartDate == null || leadAutoUploadRequest.LeadAutoUploadInfo.CampaignEndDate == null)
                {
                    throw new Exception("CampaignStartDate and CampaignEndDate are required for update action");
                }

            }

            Console.WriteLine($"Updating auto lead upload configuration for " +
                $"Id [{leadAutoUploadRequest.LeadAutoUploadInfo.Id}] " +
                $"CID[{leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId}] " +
                $"with values[{JsonConvert.SerializeObject(leadAutoUploadRequest.LeadAutoUploadInfo)}]");

            System.Diagnostics.Debug.WriteLine($"Updating auto lead upload configuration for " +
                $"Id [{leadAutoUploadRequest.LeadAutoUploadInfo.Id}] " +
                $"CID[{leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId}] " +
                $"with values[{JsonConvert.SerializeObject(leadAutoUploadRequest.LeadAutoUploadInfo)}]");

            try
            {
                ValidatePublishDates(leadAutoUploadRequest);

                var result = _leadAutoUploadRepository.UpsertUploadHeader(leadAutoUploadRequest.LeadAutoUploadInfo);
                LogRecord(leadAutoUploadRequest.LeadAutoUploadInfo.Id, true, "Success", leadAutoUploadRequest.LeadAutoUploadInfo.PublishedBy, leadAutoUploadRequest.Action);

            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex, $"leadAutoUploadId[{leadAutoUploadRequest.LeadAutoUploadInfo.Id}] campaigId[{leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId}]. StackTrace[{ex.StackTrace}]");
                throw;
            }

            return Task.FromResult(response);
        }


        public Task PublishCreateAutoLeadUpload(LeadAutoUploadPublishingModel leadAutoUploadRequest)
        {
            var payload = JsonConvert.SerializeObject(leadAutoUploadRequest);
            PublishSQSMessage(_efoSettings.LeadAutoPublishQueue, payload, "from api");

            return Task.CompletedTask;
        }

        public Task SendQueueAutoLeadUpload(LeadAutoUploadPublishingModel leadAutoUploadRequest)
        {
            var payload = JsonConvert.SerializeObject(leadAutoUploadRequest);
            PublishSQSMessage(_efoSettings.LeadAutoPublishQueue, payload, "from api");

            return Task.CompletedTask;
        }


        public void LogRecord(int campaignId, bool success, string remarks, string updatedBy, LeadAutoUploadActions action)
        {
            var header = _leadAutoUploadRepository.GetUploadHeaderRecords(x => x.CampaignId == campaignId && x.Active == true).FirstOrDefault();

            if (header == null)
            {
                LogUtils.LogERROR($"campaignId[{campaignId}] was not found or not active.");
                return;
            }

            LogRecord(header.Id, success, remarks, updatedBy, action);
        }

        public Task<LeadAutoUploadResponseModel> GetRepoAutoUploads(LeadAutoUploadRequestModel leadAutoUploadRequest)
        {
            var leadAutoUploadConfigs = _leadAutoUploadRepository.GetUploadHeaderRecords(x => x.CampaignId == leadAutoUploadRequest.LeadAutoUploadInfo.CampaignId).FirstOrDefault();

            return Task.FromResult(new LeadAutoUploadResponseModel
            {
                Data = new ListResponseData<LeadAutoUploadDto>
                {
                    Items = leadAutoUploadConfigs != null ? [leadAutoUploadConfigs] : [],
                    TotalCount = leadAutoUploadConfigs != null ? 1 : 0
                }
            });
        }

        #region Private Methods

        private void LogRecord(long id, bool success, string remarks, string updatedBy, LeadAutoUploadActions action)
        {
            _leadAutoUploadRepository.AddUploadRecord(new LeadAutoUploadRecordsDto
            {
                LeadAutoUploadId = id,
                Action = (ushort)action,
                Result = success, //failed
                Remarks = remarks,
                UpdatedByUser = updatedBy,
                CreatedOn = DateTime.UtcNow
            });
        }


        private void ValidatePublishDates(LeadAutoUploadRequestModel leadAutoUploadRequest)
        {
            if (leadAutoUploadRequest.Action == LeadAutoUploadActions.Update)
            {
                if (leadAutoUploadRequest.LeadAutoUploadInfo.PublisheStart != null && leadAutoUploadRequest.LeadAutoUploadInfo.PublisheEnd != null)
                {
                    if (leadAutoUploadRequest.LeadAutoUploadInfo.PublisheStart > leadAutoUploadRequest.LeadAutoUploadInfo.PublisheEnd)
                        throw new Exception("PublisheStart date cannot be greater than PublisheEnd date");

                    //if (leadAutoUploadRequest.LeadAutoUploadInfo.PublisheEnd < DateTime.UtcNow)
                    //    throw new Exception("PublisheEnd date cannot be less than current date");


                    var publishTimeSpan = (DateTime)leadAutoUploadRequest.LeadAutoUploadInfo.PublisheEnd - (DateTime)leadAutoUploadRequest.LeadAutoUploadInfo.PublisheStart;

                    if ((leadAutoUploadRequest.LeadAutoUploadInfo.CampaignStartDate > leadAutoUploadRequest.LeadAutoUploadInfo.PublisheStart) ||
                        (leadAutoUploadRequest.LeadAutoUploadInfo.CampaignEndDate < leadAutoUploadRequest.LeadAutoUploadInfo.PublisheEnd))
                    {
                        throw new Exception("Auto publishing date should be within campaign period");
                    }
                }
            }
        }


        private bool CheckDomain(string email, int limit, int campaignId)
        {

            var domain = email.Split('@').LastOrDefault();

            var result = _leadAutoUploadRepository.GetConvertrFileRecords(x => x.Email.EndsWith($"@{domain}") && x.RecordStatus == 2 && x.CampaignId == campaignId).ToList();
            if (result.Count > limit)
            {
                Console.WriteLine($"Domain {domain} has exceeded the limit of {limit} for cid [{campaignId}]. Current count is {result.Count}.");
                return false;
            }

            Console.WriteLine($"Domain {domain} is within the limit of {limit} for cid [{campaignId}]. Current count is {result.Count}.");
            return true;
        }


        private void PublishSQSMessage(string queueUrl, string payload, string title)
        {
            try
            {
                var req = new SendMessageRequest()
                {
                    QueueUrl = queueUrl,
                    MessageBody = payload
                };

                LogUtils.LogInfo($"Publishing {title}: {payload}");
                _sqsPublisher.PublishMessage(req).GetAwaiter().GetResult();
                LogUtils.LogInfo($"Successfully published {title}.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }


        #endregion
    }
}
