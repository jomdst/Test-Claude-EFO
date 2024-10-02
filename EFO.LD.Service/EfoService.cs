using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class EfoService : IEfoService
    {
        EfoSettings _efoSettings;

        private readonly IWordPressGateway _wordPressGateway;
        private readonly IEfoSubmissionRepository _efoSubmissionRepository;

        public EfoService(
            EfoSettings efoSettings,
            IWordPressGateway wordPressGateway,
            IEfoSubmissionRepository efoSubmissionRepository) 
        {
            _efoSettings = efoSettings;
            _wordPressGateway = wordPressGateway;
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

        public JToken GetEntries(int timeInSeconds, int? campaignId)
        {
            JToken response = null;

            if(campaignId.HasValue)
            {
                response = _wordPressGateway.WordPressGet(_efoSettings.WordpressUrl, $"/entries?time={timeInSeconds}&campaignid={campaignId.Value}");
            }
            else
            {
                response = _wordPressGateway.WordPressGet(_efoSettings.WordpressUrl, $"/entries?time={timeInSeconds}");
            }

            return response;
        }
    }
}
