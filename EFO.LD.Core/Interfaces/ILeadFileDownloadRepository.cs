using System.Threading.Tasks;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.LeadFile;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadFileDownloadRepository
    {
        Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> Create(LeadFileDownloadDto dto);

        Task<PaginatedResultModel<LeadFileDownloadDto>> GetLeadFilesByUser(LeadFileRequestModel request);

        Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> UpdateLeadFile(LeadFileDownloadDto dto);

        Task<LeadFileDownloadDto> GetFormByPk(string pk);

        Task<BaseChangeTrackedResponseModel<LeadFileDownloadDto>> UpdateLeUpdateExtractedLeadFileadFile(UpdateExtractedLabelRequestModel request);
    }

}
