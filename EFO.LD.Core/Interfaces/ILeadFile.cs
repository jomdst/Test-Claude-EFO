using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.LeadFile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadFile
    {
        Task<LeadFileResponseModel> GenerateLeadFile(LeadFileRequestModel leadFileRequest);
        Task<LeadFileResponseModel> GetLeadFiles(LeadFileRequestModel leadFileRequest);
        Task<PaginatedResultModel<LeadFileDownloadDto>> GetLeadFileList(LeadFileRequestModel request);
        Task<string> DownloadFile(LeadFileRequestModel request);
        Task UpdateStatus(string Id, LeadFileEnum status);
        Task<LeadFileRequestModel> CreateFile(LeadFileRequestModel leadFileRequest);
        Task<FileInfoModel> UpdateLeadFile(LeadFileDownloadModel dto);
        Task<FileInfoModel> UpdateExtractedLeadFile(UpdateExtractedLabelRequestModel request);
    }
}
