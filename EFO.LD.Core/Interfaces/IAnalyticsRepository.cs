using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IAnalyticsRepository
    {
        Task<AuditLogModel> SaveQueryData(AuditLogRequestModel auditLogModel);
    }
}
