using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;

namespace EFO.LD.Core.Interfaces
{
    public interface IInvalidLeadsService
    {
        InvalidLeadsBatchJobLogModel CreateBatchJobLog();
        InvalidLeadsBatchJobLogModel UpdateBatchJobLog(InvalidLeadsBatchJobLogModel model);
        PaginatedResultModel<InvalidLeadsBatchJobLogModel> GetBatchJobLogs(PaginationDto dto);
    }
}
