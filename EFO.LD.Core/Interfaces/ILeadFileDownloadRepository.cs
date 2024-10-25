using System.Threading.Tasks;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadFileDownloadRepository
    {
        Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> Create(LeadFileDownloadDto dto);

        Task<PaginatedResultModel<LeadFileDownloadDto>> GetLeadFilesByUser(LeadFileRequestModel request);

        Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> UpdateLeadFile(LeadFileDownloadDto dto);

        Task<LeadFileDownloadDto> GetFormByPk(string pk);
    }
}
