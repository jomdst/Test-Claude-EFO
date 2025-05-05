using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadReprocessingRepository
    {
        LeadReprocessingDto GetRecord(string email, int campaignId, int formId);
        LeadReprocessingDto AddRecord(LeadReprocessingDto dto);
        IEnumerable<LeadReprocessingDto> AddRecords(IEnumerable<LeadReprocessingDto> dto);
        LeadReprocessingDto UpdateRecord(LeadReprocessingDto dto);
        PaginatedResultDto<LeadReprocessingDto> GetUnprocessedLeads(PaginationDto dto);
        LeadReprocessingDto ProcessedLead(string email, int campaignId, int formId);
    }
}
