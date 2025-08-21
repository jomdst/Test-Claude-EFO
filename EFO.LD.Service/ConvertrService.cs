using Amazon;
using Amazon.EventBridge.Model.Internal.MarshallTransformations;
using Amazon.Runtime.Internal;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.ContentHub;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Models.LeadFile;
using EFO.LD.Core.Models.UploadedConvertr;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json;
using Polly;
using Stripe.Forwarding;
using System;
using System.Collections.Generic;
using System.Data;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EFO.LD.Service
{
    public class ConvertrService : IConvertrService
    {
        AmazonSQSClient _client;

        EfoSettings _efoSettings;
        LeadFileSettings _leadFileSettings;

        IMapper _mapper;
        IS3Settings _s3Settings;

        private readonly IConvertrGateway _convertrGateway;
        private readonly IConvertrRepository _convertrRepository;
        private readonly IAdestraRepository _adestraRepository;
        private readonly IFileRepository _fileRepository;
        private readonly ISQSPublisher _sqsPublisher;

        public ConvertrService(
            EfoSettings efoSettings,
            LeadFileSettings leadFileSettings,
            IMapper mapper,
            IS3Settings s3Settings,
            IConvertrGateway convertrGateway,
            IConvertrRepository convertrRepository,
            IAdestraRepository adestraRepository,
            IFileRepository fileRepository,
            ISQSPublisher sqsPublisher)
        {
            _efoSettings = efoSettings;
            _leadFileSettings = leadFileSettings;
            _s3Settings = s3Settings;
            _mapper = mapper;
            _convertrGateway = convertrGateway;
            _convertrRepository = convertrRepository;
            _adestraRepository = adestraRepository;
            _fileRepository = fileRepository;
            _sqsPublisher = sqsPublisher;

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

        #region ConvertrPublisher

        public ConvertrPublisherFieldDto AddPublisherField(ConvertrPublisherFieldDto dto)
        {
            return _convertrRepository.AddPublisherField(dto);
        }

        public ConvertrPublisherFieldDto UpdatePublisherField(ConvertrPublisherFieldDto dto)
        {
            return _convertrRepository.UpdatePublisherField(dto);
        }

        public ConvertrPublisherFieldDto GetPublisherFields(int campaignId, int formId)
        {
            return _convertrRepository.GetPublisherFields(campaignId, formId);
        }

        public ConvertrPublisherFieldDto GetConvertrFields(int campaignId, int formId)
        {
            ConvertrPublisherFieldDto convertrCampaignFields = null;

            // get wp settings and check if convertr is enabled
            var wpSettings = _adestraRepository.GetLatestWPSetting();

            convertrCampaignFields = this.GetPublisherFields(campaignId, formId);

            // Check if form fields exist in the db
            if (convertrCampaignFields == null && wpSettings != null && wpSettings.IsConvertrEnabled.HasValue && wpSettings.IsConvertrEnabled.Value)
            {
                Console.WriteLine($"No form fields save in the db. CID[{campaignId}] FormId[{formId}]");

                // get form fields in convertr api
                var convertrFormFields = _convertrGateway.GetFields(campaignId, formId);

                if (convertrFormFields == null)
                {
                    Console.WriteLine($"No form fields found for CID[{campaignId}] formId[{formId}] in convertr");
                }
                else
                {
                    Console.WriteLine($"Save new form fields in the database. CID[{campaignId}] formId[{formId}]");

                    var publisherFields = new ConvertrPublisherFieldDto()
                    {
                        CampaignId = campaignId,
                        FormId = convertrFormFields.FirstOrDefault().FormId,
                        FormName = convertrFormFields.FirstOrDefault().FormName,
                        FormFields = JsonConvert.SerializeObject(convertrFormFields.FirstOrDefault().Fields)
                    };

                    convertrCampaignFields = this.AddPublisherField(publisherFields);

                    if (convertrCampaignFields == null)
                    {
                        Console.WriteLine($"Failed to save fields found for CID[{campaignId}] formId[{formId}] in convertr");
                    }
                    else
                    {
                        Console.WriteLine($"Successfully save fields to db found for CID[{campaignId}] formId[{formId}] in convertr");
                    }

                }
            }

            return convertrCampaignFields;
        }

        private bool UpdateConvertrFields(int campaignId, int formId)
        {
            var response = false;

            ConvertrPublisherFieldDto convertrCampaignFields = null;

            var convertrFields = this.GetPublisherFields(campaignId, formId);

            // get wp settings and check if convertr is enabled
            var wpSettings = _adestraRepository.GetLatestWPSetting();

            if (convertrFields != null && wpSettings != null && wpSettings.IsConvertrEnabled.HasValue && wpSettings.IsConvertrEnabled.Value)
            {
                Console.WriteLine($"update fields save in the db. CID[{campaignId}] FormId[{formId}]");

                // get form fields in convertr api
                var convertrFormFields = _convertrGateway.GetFields(campaignId, formId);

                if (convertrFormFields == null)
                {
                    Console.WriteLine($"No form fields found for CID[{campaignId}] formId[{formId}] in convertr");
                }
                else
                {
                    Console.WriteLine($"Save new form fields in the database. CID[{campaignId}] formId[{formId}]");

                    convertrFields.FormName = convertrFormFields.FirstOrDefault().FormName;
                    convertrFields.FormFields = JsonConvert.SerializeObject(convertrFormFields.FirstOrDefault().Fields);

                    convertrCampaignFields = this.UpdatePublisherField(convertrFields);

                    if (convertrCampaignFields == null)
                    {
                        Console.WriteLine($"Failed to update fields found for CID[{campaignId}] formId[{formId}] in convertr");
                    }
                    else
                    {
                        Console.WriteLine($"Successfully updated fields to db found for CID[{campaignId}] formId[{formId}] in convertr");

                        response = true;
                    }
                }
            }

            return response;
        }

        #endregion

        #region UploadedConvertrFiles

        public UploadedConvertrFilesDto AddConvertrFile(UploadedConvertrFilesDto dto)
        {
            return _convertrRepository.AddConvertrFile(dto);
        }

        public UploadedConvertrFilesDto UpdateConvertrFile(UploadedConvertrFilesDto dto)
        {
            return _convertrRepository.UpdateConvertrFile(dto);
        }

        public UploadedConvertrFilesDto GetConvertrFileById(long id)
        {
            return _convertrRepository.GetConvertrFileById(id);
        }

        public UploadedConvertrFilesDto GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId)
        {
            return _convertrRepository.GetConvertrFileByCampaignIdAndFormId(campaignId, formId);
        }

        #endregion

        #region UploadedConvertrFileRecords

        public UploadedConvertrFileRecordsDto AddConvertrFileRecord(UploadedConvertrFileRecordsDto dto)
        {
            return _convertrRepository.AddConvertrFileRecord(dto);
        }

        public UploadedConvertrFileRecordsDto GetConvertrRecordFileById(long id)
        {
            return _convertrRepository.GetConvertrRecordFileById(id);
        }

        public PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId, PaginationDto pagination)
        {
            return _convertrRepository.GetConvertrFileByCampaignIdAndFormId(campaignId, formId, pagination);
        }

        #endregion

        #region GenerateUploadedConvertrFile

        public async Task<bool> ExtractUploadedFile(long convertrFileId, int campaignId, int formId, int recordStatus)
        {
            bool response = false;

            PaginatedResultDto<UploadedConvertrFileRecordsDto> leads = null;

            var leadItems = new List<UploadedConvertrFileRecordsDto>();

            string fileName = string.Empty;

            RecordStatusEnum recStatus = (RecordStatusEnum)recordStatus;

            var convertrFile = _convertrRepository.GetConvertrFileById(convertrFileId);

            if (convertrFile != null)
            {
                int pagesize = 250;
                int currentPage = 0;

                var pagination = new PaginationDto()
                {
                    Take = pagesize,
                    Skip = 0,
                    IncludeTotal = true
                };

                do
                {
                    pagination.Skip = pagesize * currentPage;

                    leads = _convertrRepository.GetConvertrFileByCampaignIdAndFormIdAndRecordStatus(convertrFile.Id, campaignId, formId, recordStatus, pagination);

                    if (!leads.Items.Any())
                    {
                        break;
                    }

                    leadItems.AddRange(leads.Items);

                    currentPage++;

                } while (leads != null);


                var exportedLeads = new StringBuilder();
                var headers = new List<string>();

                if (leadItems.Any())
                {

                    int count = 1;

                    foreach (var lead in leadItems)
                    {
                        var jsonKeyValue = JsonConvert.DeserializeObject<Dictionary<string, string>>(lead.JsonResult);

                        if (lead.RecordStatus == (int)RecordStatusEnum.Failed)
                        {
                            jsonKeyValue.Add("form[remarks]", lead.Remarks);
                        }

                        if (count == 1)
                        {
                            foreach (var field in jsonKeyValue)
                            {
                                string originalKey = field.Key;
                                string cleanedKey = originalKey.Substring(5, originalKey.Length - 6); // Removes "form[" and "]"
                                Console.WriteLine($"Headers: {cleanedKey}");

                                headers.Add(CSVHelper.SafelyEncodeToCsvField(cleanedKey));
                            }

                            exportedLeads.AppendLine(string.Join(",", headers));
                        }

                        if (!string.IsNullOrWhiteSpace(lead.JsonResult))
                        {
                            var row = new List<string>();

                            foreach (var field in jsonKeyValue)
                            {
                                row.Add(CSVHelper.SafelyEncodeToCsvField($"{field.Value}"));
                            }

                            exportedLeads.AppendLine(string.Join(",", row));
                        }

                        count++;
                    }

                    if (exportedLeads != null && !string.IsNullOrWhiteSpace(exportedLeads.ToString()))
                    {
                        Guid guid = Guid.NewGuid();
                        string guidString = guid.ToString();

                        fileName = $"{campaignId}_{formId}_{convertrFileId.ToString()}_{recStatus.ToString()}_{guidString}.csv";

                        await _fileRepository.UploadFile($"{_s3Settings.LeadFilesDirectory}", fileName, UTF8Encoding.UTF8.GetBytes(exportedLeads.ToString()));
                    }
                }

                switch (recStatus)
                {
                    case RecordStatusEnum.Success:

                        convertrFile.SuccessfulLeadsFileName = fileName;

                        break;

                    case RecordStatusEnum.Failed:

                        convertrFile.FailedLeadsFileName = fileName;

                        break;
                }

                var updateConvertrFile = _convertrRepository.UpdateConvertrFile(convertrFile);

                if (updateConvertrFile != null)
                {
                    response = true;
                }
            }

            return response;
        }

        public BoolResponseModel UploadExtractedFile(PublisherModel publisherModel)
        {
            var response = new BoolResponseModel();

            try
            {
                var req = new SendMessageRequest()
                {
                    QueueUrl = _leadFileSettings.UploadedConvertFileQueue,
                    MessageBody = JsonConvert.SerializeObject(publisherModel)
                };

                _sqsPublisher.PublishMessage(req).GetAwaiter().GetResult();
                LogUtils.LogInfo($"Successfully published CID[{publisherModel.CampaignId}] FormId[{publisherModel.FormId}].");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }

            return response;
        }

        #endregion

        #region DownloadedUploadedConvertrFile

        public async Task<string> DownloadConvertrFile(GenerateUploadedConvertrFileModel request)
        {
            string fileName = string.Empty;

            var convertrFile = _convertrRepository.GetConvertrFileById(request.UploadedFileId);

            if (convertrFile == null)
            {
                throw new Exception("File doesn't exist.");
            }

            if (request.RecordStatus == (int)RecordStatusEnum.Success && !string.IsNullOrWhiteSpace(convertrFile.SuccessfulLeadsFileName))
            {
                fileName = convertrFile.SuccessfulLeadsFileName;
            }

            if (request.RecordStatus == (int)RecordStatusEnum.Failed && !string.IsNullOrWhiteSpace(convertrFile.FailedLeadsFileName))
            {
                fileName = convertrFile.FailedLeadsFileName;
            }

            if (request.RecordStatus == (int)RecordStatusEnum.All && !string.IsNullOrWhiteSpace(convertrFile.FileName))
            {
                fileName = convertrFile.FileName;
            }

            DateTime expiry = DateTime.UtcNow.AddMinutes(30);
            var response = _fileRepository.GetPreSignedUrl(_s3Settings.LeadFilesDirectory, fileName, "csv", fileName, expiry);

            return response;
        }

        public async Task<BoolResponseModel> UploadConvertFile(UploadFileRequestModel request)
        {
            var response = new BoolResponseModel();
            var errorList = new List<string>();

            string sqsPayload = string.Empty;

            var publisherModel = new PublisherModel()
            {
                CreatedByUserId = request.CreatedByUserId,
                CampaignId = request.CampaignId,
                FormId = request.FormId
            };

            // Get the fields in db
            var convertrFields = this.GetPublisherFields(request.CampaignId, request.FormId);

            if (convertrFields != null)
            {
                // update if existing
                var updateFields = UpdateConvertrFields(request.CampaignId, request.FormId);

                if (!updateFields)
                {
                    errorList.Add("Error updated convertr fields.");
                }
            }
            else
            {
                // add if not existing
                var addFields = GetConvertrFields(request.CampaignId, request.FormId);

                if (addFields == null)
                {
                    errorList.Add("Error adding convertr fields.");
                }
            }

            if (request.Tag == (int)TagEnum.CustomFile)
            {
                if (request.File != null)
                {
                    // save file to s3

                    var fileName = $"{request.File.FileName}";

                    var fileBytes = FileHelper.FileMemoryStreamConverter(request.File);

                    if (fileBytes.Length > 0)
                    {
                        _fileRepository.UploadFile(_s3Settings.LeadFilesDirectory, fileName, fileBytes).GetAwaiter().GetResult();

                        response.Data.Success = true;

                        publisherModel.Tag = (int)TagEnum.CustomFile;
                        publisherModel.FileName = fileName;
                    }
                }
                else
                {
                    errorList.Add("File is empty.");
                }
            }
            else
            {
                publisherModel.Tag = (int)TagEnum.Extracted;
                publisherModel.FileName = request.FileName;
            }

            if (publisherModel != null)
            {
                sqsPayload = JsonConvert.SerializeObject(publisherModel);

                var messageRequest = new SendMessageRequest(_efoSettings.ConvertrPublisherQueue, sqsPayload);
                _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();
            }
                
            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        #endregion

        #region GetUploadedFileList

        public void PublishSQSMessage(string queueUrl, string payload, string title)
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

        public UserDto GetUserById(long userId)
        {
            UserDto user = null;

            user = _convertrRepository.GetUserById(userId);

            return user;
        }

        public UploadedConvertrFileListResponseModel GetUploadedConvertrFiles(UploadedConvertrFileListRequestModel request)
        {
            var response = new UploadedConvertrFileListResponseModel();
            var errorList = new List<string>();

            var paginationDto = _mapper.Map<PaginationDto>((request.Pagination != null && !request.Pagination.IsEmpty()) ? request.Pagination : PaginationModel.Default);
            var criteriaDto = request.FilterCriteria?.Select(s => _mapper.Map<FilterCriteriaDto>(s));
            var sortColumnDto = request.Sort?.Select(s => _mapper.Map<SortColumnDto>(s));

            var result = _convertrRepository.GetUploadedConvertrFiles(paginationDto, criteriaDto, sortColumnDto);

            if (result != null && result.Items.Any())
            {
                foreach (var item in result.Items)
                {
                    // get totalrecordcount, successfullrecordcount, failedrecordcount
                    var recordCount = _convertrRepository.GetConvertrTotalRecordDetailsCountById(item.Id);

                    if (item.TotalLeadsCount > 0 && recordCount != null && recordCount.TotalLeadCount == item.TotalLeadsCount)
                    {
                        // update status
                        item.UploadedStatus = (int)UploadedStatusEnum.Done;
                       
                        if (recordCount.SuccessfullLeadCount > 0 && string.IsNullOrWhiteSpace(item.SuccessfulLeadsFileName))
                        {
                            // send to sqs to generate lead file for successfull upload to convertr
                            var successGeneratedFile = new GenerateUploadedConvertrFileModel()
                            {
                                UploadedFileId = item.Id,
                                RecordStatus = (int)RecordStatusEnum.Success
                            };

                            this.PublishSQSMessage(_leadFileSettings.UploadedConvertFileQueue, JsonConvert.SerializeObject(successGeneratedFile), $"Generated successful lead CID[{item.CampaignId}] FormId[{item.FormId}]");
                        }

                        if (recordCount.FailedLeadCount > 0 && string.IsNullOrWhiteSpace(item.FailedLeadsFileName))
                        {
                            var failedGeneratedFile = new GenerateUploadedConvertrFileModel()
                            {
                                UploadedFileId = item.Id,
                                RecordStatus = (int)RecordStatusEnum.Failed
                            };

                            this.PublishSQSMessage(_leadFileSettings.UploadedConvertFileQueue, JsonConvert.SerializeObject(failedGeneratedFile), $"Generated failed lead CID[{item.CampaignId}] FormId[{item.FormId}]");
                        }

                    }

                    item.SuccessfulLeadsCount = recordCount.SuccessfullLeadCount;
                    item.FailedLeadsCount = recordCount.FailedLeadCount;

                    var updateStatus = _convertrRepository.UpdateConvertrFile(item);
                }
            }

            var items = result.Items.Select(s => _mapper.Map<UploadedConvertrFilesModel>(s)).ToList();

            if (items.Any())
            {
                response.Data.Items = items;
                response.Data.Count = items.Count;
                response.Data.TotalCount = result.TotalCount;
            }
            else
            {
                errorList.Add("No results");
            }

            if (errorList.Any())
            {
                response.Errors = errorList;
                response.Data.Success = false;
            }

            return response;
        }

        public UploadedConvertrFilesDto UpdateUploadedConvertrFileLabel(UpdateUploadedLabelRequestModel request)
        {
            return _convertrRepository.UpdateUploadedConvertrFileLabel(request);
        }
        #endregion
    }
}
