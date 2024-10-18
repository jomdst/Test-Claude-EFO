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
