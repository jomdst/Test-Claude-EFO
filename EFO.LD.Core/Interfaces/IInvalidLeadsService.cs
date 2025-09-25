using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Convertr;

namespace EFO.LD.Core.Interfaces
{
    public interface IInvalidLeadsService
    {
        InvalidLeadsBatchJobLogModel CreateBatchJobLog();
        InvalidLeadsBatchJobLogModel UpdateBatchJobLog(InvalidLeadsBatchJobLogModel model);
        PaginatedResultModel<InvalidLeadsBatchJobLogModel> GetBatchJobLogs(PaginationDto pagination);
        InvalidLeadsBatchJobLogModel GetLatestInvalidLeadsBatchJobLog();
        InvalidLeadsBatchJobLogModel GetInvalidLeadsBatchJobLog(long id);
        InvalidLeadsBatchJobLogModel SaveProcessorJobLeads();
        PaginatedResultModel<LeadModel> GetLeads(int campaignId);
    }
}
