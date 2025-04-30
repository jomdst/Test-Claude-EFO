using EFO.LD.Core.Models.LeadProcessing;
using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadProcessingService
    {
        LeadProcessingResponseModel GetRecords(LeadProcessingRequestModel request);
        LeadProcessingResponseModel AddLeadProcessingRecord(LeadProcessingModel request);
        LeadProcessingResponseListModel AddLeadProcessingRecords(IEnumerable<LeadProcessingModel> request);
    }
}
