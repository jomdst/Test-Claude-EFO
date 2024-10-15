using Amazon.SQS.Model;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Newtonsoft.Json;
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

        IMapper _mapper;

        private readonly IWordPressGateway _wordPressGateway;
        private readonly IEfoSubmissionRepository _efoSubmissionRepository;
        private readonly ISQSPublisher _sqsPublisher;

        public EfoService(
            EfoSettings efoSettings,
            IMapper mapper,
            IWordPressGateway wordPressGateway,
            IEfoSubmissionRepository efoSubmissionRepository,
            ISQSPublisher sqsPublisher)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _wordPressGateway = wordPressGateway;
            _efoSubmissionRepository = efoSubmissionRepository;
            _sqsPublisher = sqsPublisher;
        }

        public async Task<EFOSubmissionModel> GetEfoSubmission(GetEfoSubmissionRequestModel request)
        {
            try
            {
                var result = await _efoSubmissionRepository.GetEfoSubmission(request.CampaignId, request.FormId, request.Email);

                var response = _mapper.Map<EFOSubmissionModel>(result);

                if (request.IsDeserialized.HasValue && request.IsDeserialized.Value)
                {
                    response.Submission = JsonConvert.DeserializeObject(response.SubmissionJsonResult);
                    response.Contact = JsonConvert.DeserializeObject(response.ContactJsonResult);
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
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

        public async Task<LeadFileTemplateModel> GetLeadFileTemplate(GetLeadFileTemplateRequestModel request)
        {
            try
            {
                var result = await _efoSubmissionRepository.GetLeadFileTemplate(request.CampaignId, request.FormId);

                var response = _mapper.Map<LeadFileTemplateModel>(result);

                if (request.IsDeserialized.HasValue && request.IsDeserialized.Value)
                {
                    response.FieldList = JsonConvert.DeserializeObject(response.FieldListJson);
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto)
        {
            try
            {
                var response = await _efoSubmissionRepository.UpsertLeadFileTemplate(dto);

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

            if (campaignId.HasValue)
            {
                response = _wordPressGateway.WordPressGet(_efoSettings.WordpressUrl, $"/entries?time={timeInSeconds}&campaignid={campaignId.Value}");
            }
            else
            {
                response = _wordPressGateway.WordPressGet(_efoSettings.WordpressUrl, $"/entries?time={timeInSeconds}");
            }

            return response;
        }

        public async Task PublishSubmissionEntry(EFOSubmissionEntryModel submissionEntry)
        {
            try
            {
                var serialized = JsonConvert.SerializeObject(submissionEntry);

                var req = new SendMessageRequest();
                req.QueueUrl = _efoSettings.EfoDataQueueUrl;
                req.MessageBody = serialized;

                LogUtils.LogInfo($"Publishing: {serialized}");
                await _sqsPublisher.PublishMessage(req);

                LogUtils.LogInfo($"Successfully published efo submission entry.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        #region Lead Processing
        private LeadFileTemplateModel ProcessLeadFileTemplate(int campaignId, int formId)
        {
            //get lead file template
            var leadFileTemplate = GetLeadFileTemplate(new GetLeadFileTemplateRequestModel { CampaignId = campaignId, FormId = formId, IsDeserialized = true }).Result;

            if (leadFileTemplate == null)
            {
                // get from convertr
            }

            return leadFileTemplate;
        }

        public bool ProcessLead(int campaignId, int formId, string email)
        {
            //get lead file template
            var leadFileTemplate = ProcessLeadFileTemplate(campaignId, formId);

            //get lead
            var lead = GetEfoSubmission(new GetEfoSubmissionRequestModel { CampaignId = campaignId, FormId=formId, Email = email, IsDeserialized = true });

            //merge

            //update

            return true;
        }
        #endregion
    }
}
