using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using System;

namespace EFO.LD.Service
{
    public class InvalidLeadsService: IInvalidLeadsService
    {
        IMapper _mapper;
        private readonly IConvertrGateway _convertrGateway;
        private readonly IAdestraRepository _adestraRepository;

        public InvalidLeadsService(IConvertrGateway convertrGateway, 
            IAdestraRepository adestraRepository)
        {
            _convertrGateway = convertrGateway;
            _adestraRepository = adestraRepository;
        }

        public InvalidLeadsBatchJobLogModel CreateBatchJobLog()
        {
            return _adestraRepository.CreateOrUpdateInvalidLeadsBatchJobLog(new InvalidLeadsBatchJobLogDto
            {
                StartedAt = DateTime.UtcNow,
                Status = "Started"
            }) is InvalidLeadsBatchJobLogDto dto ? _mapper.Map<InvalidLeadsBatchJobLogModel>(dto) : null;
        }

        public InvalidLeadsBatchJobLogModel UpdateBatchJobLog(InvalidLeadsBatchJobLogModel model)
        {
            var result =  _adestraRepository.CreateOrUpdateInvalidLeadsBatchJobLog(_mapper.Map<InvalidLeadsBatchJobLogDto>(model));

            return result is InvalidLeadsBatchJobLogDto dto ? _mapper.Map<InvalidLeadsBatchJobLogModel>(dto) : null;
        }

        public PaginatedResultModel<InvalidLeadsBatchJobLogModel> GetBatchJobLogs(PaginationDto dto)
        {
            var result = _adestraRepository.GetInvalidLeadsBatchJobLogs(dto);
            return result is PaginatedResultDto<InvalidLeadsBatchJobLogDto> paginatedResult ? new PaginatedResultModel<InvalidLeadsBatchJobLogModel>
            {
                Items = _mapper.Map<InvalidLeadsBatchJobLogModel[]>(paginatedResult.Items),
                TotalCount = paginatedResult.TotalCount,
            } : null;
        }
    }
}
