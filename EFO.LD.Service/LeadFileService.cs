using Amazon.S3.Model;
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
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

        public LeadFileService(IFileRepository fileRepository, IS3Settings s3Settings, 
            ILeadFileDownloadRepository leadFileDownloadRepository, IMapper mapper, IEfoService efoService)
        {
            _fileRepository = fileRepository;
            _s3Settings = s3Settings;
            _leadFileDownloadRepository = leadFileDownloadRepository;
            _mapper = mapper;
            _efoService = efoService;
        }

        public async Task<string> DownloadFile(string id)
        {
            var fileId = id;

            //var fileInfo = _repo.getFile(id);
            var fileInfo = new FileInfoModel
            {
                Extension = "csv",
                Id = "68080-20241003091735-DemandScienceTest",
                ContentType = "text/csv",
                FileName = $"{DateTime.Now.ToString()}.xlsx"
            };

            DateTime expiry = DateTime.UtcNow.AddHours(1);
            var response = _fileRepository.GetPreSignedUrl(_s3Settings.LeadFilesDirectory, $"{fileInfo.Id}.{fileInfo.Extension}",
                fileInfo.ContentType, fileInfo.FileName, expiry);

            return response;
        }

        public async Task<LeadFileResponseModel> GenerateLeadFile(LeadFileRequestModel leadFileRequest)
        {
            var filename = $"{leadFileRequest.DateStart.ToString("yyyyMMdd")}-{leadFileRequest.DateEnd.ToString("yyyyMMdd")}";

            var leadfiledownload = await _efoService.ExportLeads(leadFileRequest.CampaignId, leadFileRequest.FormId, leadFileRequest.DateStart, leadFileRequest.DateEnd);


            var fileid = $"{Guid.NewGuid().ToString()}.csv";
            await _fileRepository.UploadFile($"{_s3Settings.LeadFilesDirectory}/{leadFileRequest.Username}", fileid, UTF8Encoding.UTF8.GetBytes(leadfiledownload));


            Console.WriteLine($"LeadFileExport: [{leadfiledownload}]");

            await _leadFileDownloadRepository.Create(new LeadFileDownloadDto
            {
                CreatedBy = leadFileRequest.Username,
                CampaignId = leadFileRequest.CampaignId,
                FormId = leadFileRequest.FormId,
                DateRange = $"{leadFileRequest.DateStart.ToShortDateString()}-{leadFileRequest.DateEnd.ToShortDateString()}",
                S3Filename = "s3filename",
                Status = (short)LeadFileEnum.Processing,
                FileName = $"{filename}.csv",
                Extension = "csv",
                ContentType = "text/csv"

            });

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
                    Status = (LeadFileEnum)x.Status
                }).ToList(),
                Username = leadFileRequest.Username

            };
        }
    }
}
