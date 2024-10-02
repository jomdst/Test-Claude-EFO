using EFO.LD.Core.Dto;
using EFO.LD.Core.Models.Base;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IEfoService
    {
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto);
        JToken GetEntries(int timeInSeconds, int? campaignId);
    }
}
