using System.Threading.Tasks;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;

namespace EFO.LD.Core.Interfaces
{
    public interface IEfoSubmissionRepository
    {
        Task<EFOSubmissionDto> GetEfoSubmission(int campaignId, int formId, string email);
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto);
        Task<PaginatedResultModel<EFOSubmissionDto>> GetSubmissions(EfoSubmissionListRequestModel request);
        Task<PaginatedResultModel<EFOSubmissionDto>> GetEfoRecords(EfoRecordsListRequestModel request);
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpdateEfoConvertrUpload(UpdateEfoConvertrUpload request);

        Task<LeadFileTemplateDto> GetLeadFileTemplate(int campaignId, int formId);
        Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto);

        Task DeleteAll();

        Task<PaginatedResultModel<EFOSubmissionDto>> GetRecordsByCampaignAndForm(EfoRecordsByCampaignAndFormIdRequestModel request);

        Task<PaginatedResultModel<EFOSubmissionDto>> GetLeadsInQueue(EfoRecordsByCampaignAndFormIdRequestModel campaignId);
    }
}
