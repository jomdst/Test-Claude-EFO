using EFO.LD.Core.Dto;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IEfoSubmissionRepository
    {
        Task<EFOSubmissionDto> GetEfoSubmission(int campaignId, int formId, string email);
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto);

        Task<LeadFileTemplateDto> GetLeadFileTemplate(int campaignId, int formId);
        Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto);
    }
}
