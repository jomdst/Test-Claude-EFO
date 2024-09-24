using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IContentHubFormsRepository
    {
        Task<FormDto> GetFormByPk(string pk);
        Task<FormDto> GetDDG(int siteId, int campaignId, int whitePaperId, int landingPageId);
        Task<PaginatedResultModel<FormDto>> GetForms(FormListRequestModel request);
        Task<BaseChangeTrackedResponseModel<FormDto>> CreateForm(FormDto dto);
        Task<BaseChangeTrackedResponseModel<FormDto>> UpdateForm(FormDto dto);
    }
}
