using EFO.LD.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadProcessingRepository
    {
        LeadProcessingDto GetRecord(string email, int campaignId, int formId);
        LeadProcessingDto AddLeadProcessingRecord(LeadProcessingDto dto);
        IEnumerable<LeadProcessingDto> AddLeadProcessingRecords(IEnumerable<LeadProcessingDto> dto);
        LeadProcessingDto UpdateLeadProcessingRecord(LeadProcessingDto dto);
    }
}
