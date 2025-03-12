using System.Threading.Tasks;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;

namespace EFO.LD.Core.Interfaces
{
    public interface ITALSuppressionRepository
    {
        Task<TALSuppressionDto> GetById(string id);
        Task<BaseChangeTrackedResponseModel<TALSuppressionDto>> Upsert(TALSuppressionDto dto);
    }
}
