using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.LeadAutoUpload;
using EFO.LD.Core.Models.LeadFile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadAutoUploadService
    {
        Task<LeadAutoUploadResponseModel> CreateAutoLeadUpload(LeadAutoUploadRequestModel leadAutoUploadRequest);
        Task PublishCreateAutoLeadUpload(LeadAutoUploadPublishingModel leadAutoUploadRequest);       

        Task<bool> PublishAutoLeadUpload(LeadAutoUploadRequestModel leadAutoUploadRequest);
        Task SendQueueAutoLeadUpload(LeadAutoUploadPublishingModel leadAutoUploadRequest);

        Task<LeadAutoUploadResponseModel> UpdateAutoLeadUpload(LeadAutoUploadRequestModel leadAutoUploadRequest);

        Task<LeadAutoUploadResponseModel> GetAutoUploads(LeadAutoUploadRequestModel leadAutoUploadRequest);

        Task<LeadAutoUploadResponseModel> GetRepoAutoUploads(LeadAutoUploadRequestModel leadAutoUploadRequest);

        void LogRecord(int campaignId, bool success, string remarks, string updatedBy, LeadAutoUploadActions action);

    }
}
