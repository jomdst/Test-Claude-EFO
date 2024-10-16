using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IEfoService
    {
        Task<EFOSubmissionModel> GetEfoSubmission(GetEfoSubmissionRequestModel request);
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto);

        Task<LeadFileTemplateModel> GetLeadFileTemplate(GetLeadFileTemplateRequestModel request);
        Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto);


        JToken GetEntries(int timeInSeconds, int? campaignId);
        Task PublishSubmissionEntry(EFOSubmissionEntryModel submissionEntry);

        Task<bool> ProcessLead(int campaignId, int formId, string email);
    }
}
