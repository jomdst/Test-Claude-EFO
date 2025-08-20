using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models.LeadFile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IConvertrRepository
    {
        ConvertrPublisherFieldDto AddPublisherField(ConvertrPublisherFieldDto dto);
        ConvertrPublisherFieldDto UpdatePublisherField(ConvertrPublisherFieldDto dto);
        ConvertrPublisherFieldDto GetPublisherFields(int campaignId, int formId);

        UploadedConvertrFilesDto AddConvertrFile(UploadedConvertrFilesDto dto);
        UploadedConvertrFilesDto UpdateConvertrFile(UploadedConvertrFilesDto dto);
        UploadedConvertrFilesDto GetConvertrFileById(long id);
        UploadedConvertrFilesDto GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId);

        UploadedConvertrFileRecordsDto AddConvertrFileRecord(UploadedConvertrFileRecordsDto dto);
        UploadedConvertrFileRecordsDto GetConvertrRecordFileById(long id);
        PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId, PaginationDto pagination);
        PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormIdAndRecordStatus(long convertrFileId, int campaignId, int formId, int recordStatus, PaginationDto pagination);
        UploadedFilesRecordCountDetailsDto GetConvertrTotalRecordDetailsCountById(long uploadedConvertrFileId);

        PaginatedResultDto<UploadedConvertrFilesDto> GetUploadedConvertrFiles(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto);

        UploadedConvertrFilesDto UpdateUploadedConvertrFileLabel(UpdateUploadedLabelRequestModel request);

        UserDto GetUserById(long userId);
    }
}
