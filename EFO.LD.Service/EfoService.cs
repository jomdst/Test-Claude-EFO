using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class EfoService : IEfoService
    {
        private readonly IEfoSubmissionRepository _efoSubmissionRepository;
        public EfoService(IEfoSubmissionRepository efoSubmissionRepository) 
        {
            _efoSubmissionRepository = efoSubmissionRepository;
        }

        public async Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto)
        {
            try
            {
                var response = await _efoSubmissionRepository.UpsertSubmission(dto);

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }
    }
}
