using Amazon;
using Amazon.Runtime.Internal;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.ContentHub;
using EFO.LD.Core.Models.LeadFile;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Newtonsoft.Json;
using Stripe.Forwarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class LeadFileService : ILeadFile
    {
        private IFileRepository _fileRepository;
        private IS3Settings _s3Settings;
        private IMapper _mapper;
        private ILeadFileDownloadRepository _leadFileDownloadRepository;
        private IEfoService _efoService;
        private AmazonSQSClient _sqsClient;
        private LeadFileSettings _leadFileSettings;

        public LeadFileService(IFileRepository fileRepository, IS3Settings s3Settings,
            ILeadFileDownloadRepository leadFileDownloadRepository, IMapper mapper,
            IEfoService efoService, LeadFileSettings leadFileSettings)
        {
            _fileRepository = fileRepository;
            _s3Settings = s3Settings;
            _leadFileDownloadRepository = leadFileDownloadRepository;
            _mapper = mapper;
            _efoService = efoService;
            _leadFileSettings = leadFileSettings;


            var region = RegionEndpoint.GetBySystemName(_leadFileSettings.AWSRegion);
            _sqsClient = new AmazonSQSClient(region);
        }

        public async Task<LeadFileRequestModel> CreateFile(LeadFileRequestModel leadFileRequest)
        {
            var userfiles = await _leadFileDownloadRepository.GetLeadFilesByUser(leadFileRequest);
            var files = userfiles.Items.Where(x => x.CreatedOn.Date == DateTime.UtcNow.Date).ToList();

            var filename = $"{leadFileRequest.CampaignId}_{leadFileRequest.FormId}_{leadFileRequest.DateStart.ToString("yyyyMMdd")}-{leadFileRequest.DateEnd.ToString("yyyyMMdd")}_{DateTime.UtcNow.ToString("MMddyyyy")}_{files.Count + 1}";
            var fileid = Guid.NewGuid().ToString("N");

            Console.WriteLine($"saving fileInfo to db CID[{leadFileRequest.CampaignId}] formId[{leadFileRequest.FormId}] fileid[{leadFileRequest.Id}]");

            await _leadFileDownloadRepository.Create(new LeadFileDownloadDto
            {
                CreatedBy = leadFileRequest.Username,
                CampaignId = leadFileRequest.CampaignId,
                FormId = leadFileRequest.FormId,
                DateRange = $"{leadFileRequest.DateStart.ToShortDateString()}-{leadFileRequest.DateEnd.ToShortDateString()}",
                S3Filename = leadFileRequest.Id,
                Status = (short)LeadFileEnum.Processing,
                FileName = $"{filename}.csv",
                Extension = "csv",
                ContentType = "text/csv",
                Id = fileid
            });

            leadFileRequest.Id = fileid;
            leadFileRequest.Filename = filename;

            return leadFileRequest;

        }

        public async Task<string> DownloadFile(LeadFileRequestModel request)
        {
            var leadFile = await _leadFileDownloadRepository.GetFormByPk(request.Id);

            if (leadFile == null)
            {
                throw new Exception("File doesn't exist.");
            }
            //var fileInfo = _repo.getFile(id);
            var fileInfo = new FileInfoModel
            {
                Extension = leadFile.Extension,
                Id = leadFile.Id,
                ContentType = leadFile.ContentType,
                FileName = leadFile.FileName
            };

            DateTime expiry = DateTime.UtcNow.AddMinutes(5);
            var response = _fileRepository.GetPreSignedUrl(_s3Settings.LeadFilesDirectory, $"{request.Username}/{fileInfo.Id}",
                fileInfo.ContentType, fileInfo.FileName, expiry);

            if (!string.IsNullOrWhiteSpace(response))
            {
                await _leadFileDownloadRepository.UpdateLeadFile(new LeadFileDownloadDto
                {
                    Id = leadFile.Id,
                    Status = (short)LeadFileEnum.Downloaded,
                });
                Console.WriteLine($"done updating file status CID[{leadFile.CampaignId}] formId[{leadFile.FormId}] fileid[{leadFile.Id}]");
            }

            return response;
        }

        public async Task<LeadFileResponseModel> GenerateLeadFile(LeadFileRequestModel leadFileRequest)
        {
            Console.WriteLine($"updating lead file status to processing CID[{leadFileRequest.CampaignId}] formId[{leadFileRequest.FormId}] fileid[{leadFileRequest.Id}]");
            await _leadFileDownloadRepository.UpdateLeadFile(new LeadFileDownloadDto
            {
                Id = leadFileRequest.Id,
                Status = (short)LeadFileEnum.Processing,
            });

            Console.WriteLine($"constructing lead file CID[{leadFileRequest.CampaignId}] formId[{leadFileRequest.FormId}] fileid[{leadFileRequest.Id}]");
            var leadfiledownload = await _efoService.ExportLeads(leadFileRequest.CampaignId, leadFileRequest.FormId, leadFileRequest.DateStart, leadFileRequest.DateEnd);
            Console.WriteLine($"from exportleads byte size: [{leadfiledownload}]");
            if (leadfiledownload != null && leadfiledownload.Length > 0)
            {
                Console.WriteLine("uploading lead file to s3");
                await _fileRepository.UploadFile($"{_s3Settings.LeadFilesDirectory}/{leadFileRequest.Username}", leadFileRequest.Id, leadfiledownload);
                Console.WriteLine($"done uploading file CID[{leadFileRequest.CampaignId}] formId[{leadFileRequest.FormId}] fileid[{leadFileRequest.Id}] to s3");

                await _leadFileDownloadRepository.UpdateLeadFile(new LeadFileDownloadDto
                {
                    Id = leadFileRequest.Id,
                    Status = (short)LeadFileEnum.ReadyForDownload,
                });
                Console.WriteLine($"done updating file status CID[{leadFileRequest.CampaignId}] formId[{leadFileRequest.FormId}] fileid[{leadFileRequest.Id}]");
            }

            return new LeadFileResponseModel
            {
                Username = leadFileRequest.Username
            };
        }

        public async Task<LeadFileResponseModel> GetLeadFiles(LeadFileRequestModel leadFileRequest)
        {
            var result = await _leadFileDownloadRepository.GetLeadFilesByUser(leadFileRequest);
            return new LeadFileResponseModel
            {
                LeadFileList = result.Items.Select(x => new FileInfoModel
                {
                    CampaignId = x.CampaignId,
                    DateInitiated = x.CreatedOn,
                    ContentType = x.ContentType,
                    Extension = x.Extension,
                    FileName = x.FileName,
                    FormId = x.FormId,
                    Id = x.Id,
                    Label = x.Label,
                    Status = (LeadFileEnum)x.Status
                }).ToList(),
                Username = leadFileRequest.Username

            };
        }

        public async Task<PaginatedResultModel<LeadFileDownloadDto>> GetLeadFileList(LeadFileRequestModel request)
        {
            try
            {
                return await _leadFileDownloadRepository.GetLeadFilesByUser(request);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task UpdateStatus(string Id, LeadFileEnum status)
        {
            await _leadFileDownloadRepository.UpdateLeadFile(new LeadFileDownloadDto
            {
                Id = Id,
                Status = (short)status,
            });
        }

        public async Task<FileInfoModel> UpdateLeadFile(LeadFileDownloadModel request)
        {
            FileInfoModel response = null;

            var dtoMap = _mapper.Map<LeadFileDownloadDto>(request);

            if (dtoMap != null)
            {
                var result = await _leadFileDownloadRepository.UpdateLeadFile(dtoMap);

                if (result.Data != null && !result.HasErrors)
                {
                    response = new FileInfoModel
                    {
                        Id = result.Data.Id,
                        CampaignId = result.Data.CampaignId,
                        FormId = result.Data.FormId,
                        DateInitiated = result.Data.CreatedOn,
                        ContentType = result.Data.ContentType,
                        Extension = result.Data.Extension,
                        FileName = result.Data.FileName,
                        Status = (LeadFileEnum)result.Data.Status,
                        Label = result.Data.Label
                    };
                }
            }

            return response;
        }

        public async Task<FileInfoModel> UpdateExtractedLeadFile(UpdateExtractedLabelRequestModel request)
        {
            FileInfoModel response = null;

            if (request != null)
            {
                var result = await _leadFileDownloadRepository.UpdateLeUpdateExtractedLeadFileadFile(request);

                if (result.Data != null && !result.HasErrors)
                {
                    response = new FileInfoModel
                    {
                        Id = result.Data.Id,
                        CampaignId = result.Data.CampaignId,
                        FormId = result.Data.FormId,
                        DateInitiated = result.Data.CreatedOn,
                        ContentType = result.Data.ContentType,
                        Extension = result.Data.Extension,
                        FileName = result.Data.FileName,
                        Status = (LeadFileEnum)result.Data.Status,
                        Label = result.Data.Label
                    };
                }
            }

            return response;
        }
    }
}
