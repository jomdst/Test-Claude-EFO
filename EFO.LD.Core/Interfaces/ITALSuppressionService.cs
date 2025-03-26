using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;

namespace EFO.LD.Core.Interfaces
{
    public interface ITALSuppressionService
    {
        Task<TALSuppressionModel> GetTALSuppression(string id);
        Task<BaseChangeTrackedResponseModel<TALSuppressionDto>> UpsertTALSuppression(TALSuppressionDto dto);
        Task<TALSuppressionModel> UploadFile(TALFileUploadRequestModel request);
        Task<string> GetDownloadUrl(TALSuppressionRequestModel request);
        Task<bool> PublishSuppression(string id);
        Task<bool> ProcessSuppression(string id);        
    }
}
