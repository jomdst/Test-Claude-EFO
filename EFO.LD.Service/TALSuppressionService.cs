using System;
using System.Threading.Tasks;
using Amazon.SQS.Model;
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Newtonsoft.Json;

namespace EFO.LD.Service
{
    public class TALSuppressionService : ITALSuppressionService
    {
        private readonly ITALSuppressionRepository _talSuppressionRepository;        
        private readonly IFileRepository _fileRepository;
        private readonly IS3Settings _s3Settings;
        private readonly ISQSPublisher _sqsPublisher;
        private readonly IMapper _mapper;
        private readonly LeadFileSettings _leadFileSettings;

        public TALSuppressionService(
            ITALSuppressionRepository talSuppressionRepository,
            IFileRepository fileRepository, 
            IS3Settings s3Settings,
            ISQSPublisher sqsPublisher, 
            IMapper mapper,
            LeadFileSettings leadFileSettings)
        {
            _talSuppressionRepository = talSuppressionRepository;
            _fileRepository = fileRepository;
            _s3Settings = s3Settings;
            _sqsPublisher = sqsPublisher;
            _mapper = mapper;
            _leadFileSettings = leadFileSettings;
        }

        public async Task<TALSuppressionModel> GetTALSuppression(string id)
        {
            try
            {
                var result = await _talSuppressionRepository.GetById(id);

                return _mapper.Map<TALSuppressionModel>(result);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<TALSuppressionDto>> UpsertTALSuppression(TALSuppressionDto dto)
        {
            try
            {
                return await _talSuppressionRepository.Upsert(dto);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }
        
        public async Task<TALSuppressionModel> UploadFile(TALFileUploadRequestModel request)
        {
            try
            {
                LogUtils.LogInfo($"Upload file request");

                var talSuppression = new TALSuppressionDto();

                if (string.IsNullOrWhiteSpace(request.Id))
                {
                    var result = await _talSuppressionRepository.Upsert(talSuppression);
                    talSuppression = result.Data;
                }
                else
                {
                    talSuppression = await _talSuppressionRepository.GetById(request.Id);

                    if (talSuppression == null)
                    {
                        throw new Exception("TAL Suppression record doesn't exist.");
                    }
                }

                switch (request.FileType)
                {
                    case TALSuppressionFileTypeEnum.RawTALFile:
                        talSuppression.TALFileName = request.FileName;
                        break;
                    case TALSuppressionFileTypeEnum.TALFile:
                        talSuppression.TALFileName = request.FileName;
                        break;
                    case TALSuppressionFileTypeEnum.SuppressionFile:
                        talSuppression.SuppressionFileName = request.FileName;
                        break;
                    default:
                        throw new Exception("Invalid TAL Suppression file type.");
                }

                _fileRepository.UploadFile(_s3Settings.TALSuppressionDirectory, GetFilePath(talSuppression, request.FileType), Convert.FromBase64String(request.FileContent)).GetAwaiter().GetResult();

                switch (request.FileType)
                {
                    case TALSuppressionFileTypeEnum.RawTALFile:
                        talSuppression.IsTALFileUploaded = true;
                        break;
                    case TALSuppressionFileTypeEnum.TALFile:
                        break;
                    case TALSuppressionFileTypeEnum.SuppressionFile:
                        talSuppression.IsSuppressionFileUploaded = true;
                        break;
                    default:
                        throw new Exception("Invalid TAL Suppression file type.");
                }

                talSuppression.SuppressionFieldName = request.SuppressionFieldName;
                talSuppression.DomainFieldName = request.DomainFieldName;

                var updatedRecord = await _talSuppressionRepository.Upsert(talSuppression);

                LogUtils.LogInfo($"Upload file done.");

                return _mapper.Map<TALSuppressionModel>(updatedRecord.Data);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<string> GetDownloadUrl(TALSuppressionRequestModel request)
        {
            var talSuppression = await _talSuppressionRepository.GetById(request.Id);

            if (talSuppression == null)
            {
                throw new Exception("TAL Suppression record doesn't exist.");
            }

            string fileName;
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            switch (request.FileType)
            {
                case TALSuppressionFileTypeEnum.RawTALFile:
                    if (!talSuppression.IsTALFileUploaded)
                        throw new Exception("No uploaded TAL file yet.");
                    fileName = talSuppression.TALFileName;
                    break;
                case TALSuppressionFileTypeEnum.TALFile:
                    if (talSuppression.Status != nameof(StatusEnum.Done))
                        throw new Exception("Suppression is not yet applied to TAL file.");
                    fileName = talSuppression.TALFileName;
                    break;
                case TALSuppressionFileTypeEnum.SuppressionFile:
                    if (!talSuppression.IsSuppressionFileUploaded)
                        throw new Exception("No uploaded suppression file yet.");
                    fileName = talSuppression.SuppressionFileName;
                    break;
                default:
                    throw new Exception("Invalid TAL Suppression file type.");
            }

            DateTime expiry = DateTime.UtcNow.AddMinutes(60);
            var response = _fileRepository.GetPreSignedUrl(_s3Settings.TALSuppressionDirectory, GetFilePath(talSuppression, request.FileType), contentType, fileName, expiry);

            return response;
        }

        public async Task<bool> PublishSuppression(string id)
        {
            try
            {
                LogUtils.LogInfo($"Publish suppression request: [{id}]");

                var talSuppression = _talSuppressionRepository.GetById(id).GetAwaiter().GetResult();

                if (talSuppression == null)
                {
                    throw new Exception("TAL Suppression record doesn't exist.");
                }

                if (!talSuppression.IsTALFileUploaded)
                    throw new Exception("No uploaded TAL file yet.");

                var serialized = JsonConvert.SerializeObject(new TALSuppressionProcessModel
                {
                    Id = talSuppression.Id,
                    TALFilePath = GetFilePath(talSuppression, TALSuppressionFileTypeEnum.TALFile),
                    RawTALFilePath = GetFilePath(talSuppression, TALSuppressionFileTypeEnum.RawTALFile),
                    SuppressionFilePath = (!talSuppression.IsSuppressionFileUploaded) ? GetFilePath(talSuppression, TALSuppressionFileTypeEnum.SuppressionFile) : string.Empty,
                    SuppressionFieldName = talSuppression.SuppressionFieldName,
                    DomainFieldName = talSuppression.DomainFieldName
                });

                var request = new SendMessageRequest
                {
                    QueueUrl = _leadFileSettings.LeadFileQueueUrl,
                    MessageBody = serialized
                };

                LogUtils.LogInfo($"Publishing: {serialized}");

                await _sqsPublisher.PublishMessage(request);

                LogUtils.LogInfo($"Successfully published TAL Suppression process entry.");

                return true;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<bool> ProcessSuppression(string id)
        {
            try
            {
                LogUtils.LogInfo($"Apply suppression request: [{id}]");

                var talSuppression = _talSuppressionRepository.GetById(id).GetAwaiter().GetResult();

                if (talSuppression == null)
                {
                    throw new Exception("TAL Suppression record doesn't exist.");
                }

                if (!talSuppression.IsTALFileUploaded)
                    throw new Exception("No uploaded TAL file yet.");

                var serialized = JsonConvert.SerializeObject(new TALSuppressionProcessModel
                {
                    Id = talSuppression.Id,
                    TALFilePath = GetFilePath(talSuppression, TALSuppressionFileTypeEnum.TALFile),
                    RawTALFilePath = GetFilePath(talSuppression, TALSuppressionFileTypeEnum.RawTALFile),
                    SuppressionFilePath = (!talSuppression.IsSuppressionFileUploaded) ? GetFilePath(talSuppression, TALSuppressionFileTypeEnum.SuppressionFile) : string.Empty,
                    SuppressionFieldName = talSuppression.SuppressionFieldName,
                    DomainFieldName = talSuppression.DomainFieldName
                });

                var request = new SendMessageRequest
                {
                    QueueUrl = _leadFileSettings.LeadFileQueueUrl,
                    MessageBody = serialized
                };

                LogUtils.LogInfo($"Publishing: {serialized}");

                await _sqsPublisher.PublishMessage(request);

                LogUtils.LogInfo($"Successfully published TAL Suppression process entry.");

                return true;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        private string GetFilePath(TALSuppressionDto talSuppression, TALSuppressionFileTypeEnum fileType)
        {
            string folder;
            string fileName;

            switch (fileType)
            {
                case TALSuppressionFileTypeEnum.RawTALFile:
                    fileName = talSuppression.TALFileName;
                    folder = "tal_raw";
                    break;
                case TALSuppressionFileTypeEnum.TALFile:
                    if (talSuppression.Status != nameof(StatusEnum.Done))
                        throw new Exception("Suppression is not yet applied to TAL file.");
                    fileName = talSuppression.TALFileName;
                    folder = "tal";
                    break;
                case TALSuppressionFileTypeEnum.SuppressionFile:
                    fileName = talSuppression.SuppressionFileName;
                    folder = "suppression";
                    break;
                default:
                    throw new Exception("Invalid TAL Suppression file type.");
            }

            return $"{talSuppression.Id}/{folder}/{fileName}";
        }
    }
}
