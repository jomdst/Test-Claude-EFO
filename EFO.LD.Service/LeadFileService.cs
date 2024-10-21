using Amazon.S3.Model;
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

        public LeadFileService(IFileRepository fileRepository, IS3Settings s3Settings)
        {
            _fileRepository = fileRepository;
            _s3Settings = s3Settings;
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

        public Task<LeadFileResponseModel> GenerateLeadFile(LeadFileRequestModel leadFileRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<LeadFileResponseModel> GetLeadFiles(LeadFileRequestModel leadFileRequest)
        {


            return new LeadFileResponseModel
            {
                LeadFileList = new List<FileInfoModel>
                 {
                     new FileInfoModel
                     {
                          CampaignId = 1111,
                          DateInitiated = DateTime.Now,
                          FileName = "file1.xlsx",
                          FormId = 12121,
                          Id = Guid.NewGuid().ToString(),
                          Status = LeadFileEnum.Processing
                     },
                     new FileInfoModel
                     {
                          CampaignId = 2222,
                          DateInitiated = DateTime.Now,
                          FileName = "file2.xlsx",
                          FormId = 12121,
                          Id = Guid.NewGuid().ToString(),
                          Status = LeadFileEnum.Processing
                     },
                      new FileInfoModel
                     {
                          CampaignId = 3333,
                          DateInitiated = DateTime.Now,
                          FileName = "file3.xlsx",
                          FormId = 12121,
                          Id = Guid.NewGuid().ToString(),
                          Status = LeadFileEnum.Done
                     }
                 }
            };
        }
    }
}
