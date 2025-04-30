using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.LeadProcessing;
using EFO.LD.Core.Settings;
using GraphQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class LeadProcessingService : ILeadProcessingService
    {
        IMapper _mapper;

        EfoSettings _efoSettings;

        private readonly IFileRepository _s3Repository;
        private readonly ILeadProcessingRepository _leadProcessingRepository;
        public LeadProcessingService(
            IMapper mapper,
            EfoSettings efoSettings,
            IFileRepository s3Repository,
            ILeadProcessingRepository leadProcessingRepository
            )
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _s3Repository = s3Repository;
            _leadProcessingRepository = leadProcessingRepository;
        }

        public LeadProcessingResponseModel GetRecords (LeadProcessingRequestModel request)
        {
            var response = new LeadProcessingResponseModel();

            var errorList = new List<string>();

            var lead = _leadProcessingRepository.GetRecord(request.Email, request.CampaignId, request.FormId);

            if (lead != null)
            {
                response.Data.Items = _mapper.Map<LeadProcessingModel>(lead);
            }
            else
            {
                errorList.Add("Record dont exist.");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public LeadProcessingResponseModel AddLeadProcessingRecord (LeadProcessingModel request)
        {
            var response = new LeadProcessingResponseModel();

            var errorList = new List<string>();

            var dtoMap = _mapper.Map<LeadProcessingDto>(request);

            if (dtoMap != null)
            {
                dtoMap.IsDeleted = false;
                dtoMap.IsReprocessed = false;

                var lead = _leadProcessingRepository.AddLeadProcessingRecord(dtoMap);

                if (lead != null)
                {
                    response.Data.Items = _mapper.Map<LeadProcessingModel>(lead);
                }
                else
                {
                    errorList.Add("Error adding lead processing record.");
                }
            }
            else
            {
                errorList.Add("Bad Request.");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public LeadProcessingResponseListModel AddLeadProcessingRecords (IEnumerable<LeadProcessingModel> request)
        {
            var response = new LeadProcessingResponseListModel();

            var errorList = new List<string>();

            var dtoMap = _mapper.Map<IEnumerable<LeadProcessingDto>>(request);

            if (dtoMap.Any())
            {
                dtoMap.ToList().ForEach(f => 
                {
                    f.IsDeleted = false;
                    f.IsReprocessed = false;
                    f.CreatedBy = 1;
                    f.UpdatedBy = 1;
                });

                var leads = _leadProcessingRepository.AddLeadProcessingRecords(dtoMap);

                if (leads.Any())
                {
                    response.Data.Items = _mapper.Map<IEnumerable<LeadProcessingModel>>(leads);
                    response.Data.Count = leads.Count();
                    response.Data.TotalCount = leads.Count();
                }
                else
                {
                    errorList.Add("No result.");
                }
            }
            else
            {
                errorList.Add("Bad request.");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }
    }
}
