using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Models.LeadFile;
using EFO.LD.Core.Models.UploadedConvertr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IConvertrService
    {
        ConvertrPublisherFieldDto AddPublisherField(ConvertrPublisherFieldDto dto);
        ConvertrPublisherFieldDto UpdatePublisherField(ConvertrPublisherFieldDto dto);
        ConvertrPublisherFieldDto GetPublisherFields(int campaignId, int formId);
        ConvertrPublisherFieldDto GetConvertrFields(int campaignId, int formId);

        UploadedConvertrFilesDto AddConvertrFile(UploadedConvertrFilesDto dto);
        UploadedConvertrFilesDto UpdateConvertrFile(UploadedConvertrFilesDto dto);
        UploadedConvertrFilesDto GetConvertrFileById(long id);
        UploadedConvertrFilesDto GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId);

        UploadedConvertrFileRecordsDto AddConvertrFileRecord(UploadedConvertrFileRecordsDto dto);
        UploadedConvertrFileRecordsDto GetConvertrRecordFileById(long id);
        PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId, PaginationDto pagination);

        Task<bool> ExtractUploadedFile(long convertrFileId, int campaignId, int formId, int recordStatus);

        BoolResponseModel UploadExtractedFile(PublisherModel publisherModel);

        Task<string> DownloadConvertrFile(GenerateUploadedConvertrFileModel request);
        Task<BoolResponseModel> UploadConvertFile(UploadFileRequestModel request);

        void PublishSQSMessage(string queueUrl, string payload, string title);
        UserDto GetUserById(long userId);
        UploadedConvertrFileListResponseModel GetUploadedConvertrFiles(UploadedConvertrFileListRequestModel request);

        UploadedConvertrFilesDto UpdateUploadedConvertrFileLabel(UpdateUploadedLabelRequestModel request);
    }
}
