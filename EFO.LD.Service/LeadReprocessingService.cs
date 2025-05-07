using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.LeadReprocessing;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using GraphQL;
using Stripe;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class LeadReprocessingService : ILeadReprocessingService
    {
        IMapper _mapper;

        EfoSettings _efoSettings;

        private readonly IFileRepository _s3Repository;
        private readonly ILeadReprocessingRepository _leadProcessingRepository;
        public LeadReprocessingService(
            IMapper mapper,
            EfoSettings efoSettings,
            IFileRepository s3Repository,
            ILeadReprocessingRepository leadProcessingRepository
            )
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _s3Repository = s3Repository;
            _leadProcessingRepository = leadProcessingRepository;
        }

        public LeadReprocessingResponseModel GetRecords (LeadReprocessingRequestModel request)
        {
            var response = new LeadReprocessingResponseModel();

            var errorList = new List<string>();

            var lead = _leadProcessingRepository.GetRecord(request.Email, request.CampaignId, request.FormId);

            if (lead != null)
            {
                response.Data.Items = _mapper.Map<LeadReprocessingModel>(lead);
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

        public LeadReprocessingResponseModel AddRecord (LeadReprocessingModel request)
        {
            var response = new LeadReprocessingResponseModel();

            var errorList = new List<string>();

            var dtoMap = _mapper.Map<LeadReprocessingDto>(request);

            if (dtoMap != null)
            {
                dtoMap.IsDeleted = false;
                dtoMap.IsReprocessed = false;

                var lead = _leadProcessingRepository.AddRecord(dtoMap);

                if (lead != null)
                {
                    response.Data.Items = _mapper.Map<LeadReprocessingModel>(lead);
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

        public LeadReprocessingResponseListModel AddRecords (IEnumerable<LeadReprocessingModel> request)
        {
            var response = new LeadReprocessingResponseListModel();

            var errorList = new List<string>();

            var dtoMap = _mapper.Map<IEnumerable<LeadReprocessingDto>>(request);

            if (dtoMap.Any())
            {
                dtoMap.ToList().ForEach(f => 
                {
                    f.IsDeleted = false;
                    f.IsReprocessed = false;
                    f.CreatedBy = 1;
                    f.CreatedOn = DateTime.UtcNow;
                    f.UpdatedBy = 1;
                    f.UpdatedOn = DateTime.UtcNow;
                });

                var leads = _leadProcessingRepository.AddRecords(dtoMap);

                if (leads.Any())
                {
                    response.Data.Items = _mapper.Map<IEnumerable<LeadReprocessingModel>>(leads);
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

        public LeadReprocessingResponseListModel GetUnprocessedLeads (PaginationModel request)
        {
            var response = new LeadReprocessingResponseListModel();
            var errorList = new List<string>();

            var paginationDtoMap = _mapper.Map<PaginationDto>(request);

            var result = _leadProcessingRepository.GetUnprocessedLeads(paginationDtoMap);
            var items = result.Items.Select(s => _mapper.Map<LeadReprocessingModel>(s)).ToList();

            if (items.Any())
            {
                response.Data.Items = items;
                response.Data.Count = items.Count;
                response.Data.TotalCount = result.TotalCount;
            }
            else
            {
                errorList.Add("No result.");
            }

            if (errorList.Any())
            {
                response.Errors = errorList;
                response.Data.Success = false;
            }

            return response;
        }

        public BoolResponseModel FileUpload(FileUploadRequestModel request)
        {
            var response = new BoolResponseModel();
            var errorList = new List<string>();

            try
            {
                var fileName = $"{request.File.FileName}";

                var fileBytes = FileHelper.FileMemoryStreamConverter(request.File);

                if (fileBytes.Length > 0)
                {
                    _s3Repository.UploadFile(request.BucketName, request.FolderDirectory, fileName, fileBytes).GetAwaiter().GetResult();

                    response.Data.Success = true;
                }

            }
            catch(Exception ex)
            {
                errorList.Add($"{ex.Message}");
            }

            if(errorList.Any())
            {
                response.Errors = errorList;
                response.Data.Success = false;
            }

            return response;
        }
    }
}
