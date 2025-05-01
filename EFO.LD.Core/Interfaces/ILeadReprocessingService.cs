using EFO.LD.Core.Models.LeadReprocessing;
using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadReprocessingService
    {
        LeadReprocessingResponseModel GetRecords(LeadReprocessingRequestModel request);
        LeadReprocessingResponseModel AddRecord(LeadReprocessingModel request);
        LeadReprocessingResponseListModel AddRecords(IEnumerable<LeadReprocessingModel> request);
    }
}
