using System.Threading.Tasks;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using Newtonsoft.Json.Linq;

namespace EFO.LD.Core.Interfaces
{
    public interface IEfoService
    {
        Task<EFOSubmissionModel> GetEfoSubmission(GetEfoSubmissionRequestModel request);
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto);
        Task<PaginatedResultModel<EFOSubmissionModel>> GetSubmissions(EfoSubmissionListRequestModel request);

        Task<LeadFileTemplateModel> GetLeadFileTemplate(GetLeadFileTemplateRequestModel request);
        Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto);

        JToken GetEntries(int timeInSeconds, int? campaignId);
        Task PublishSubmissionEntry(EFOSubmissionEntryModel submissionEntry);

        Task<bool> ProcessLead(int campaignId, int formId, string email);
        Task<LeadFileTemplateModel> ProcessLeadFileTemplate(int campaignId, int formId);
    }
}
