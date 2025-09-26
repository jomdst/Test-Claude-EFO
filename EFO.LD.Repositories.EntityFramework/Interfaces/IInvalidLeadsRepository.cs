using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface IInvalidLeadsRepository : IBaseRepository<EFOContext>
    {
        PaginatedResultDto<InvalidLeadsBatchJobLogDto> GetInvalidLeadsBatchJobLogs(PaginationDto pagination);
        InvalidLeadsBatchJobLogDto GetLatestInvalidLeadsBatchJobLog();
        InvalidLeadsBatchJobLogDto GetInvalidLeadsBatchJobLog(long id);
        InvalidLeadsBatchJobLogDto CreateOrUpdateInvalidLeadsBatchJobLog(InvalidLeadsBatchJobLogDto dto);
        PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(int campaignId, PaginationDto pagination);
        PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(int campaignId, long leadId, PaginationDto pagination);
        PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(Expression<Func<InvalidLead, bool>> search, PaginationDto dto);
        InvalidLeadDto GetInvalidLead(long id);
        InvalidLeadDto CreateOrUpdateInvalidLead(InvalidLeadDto dto);
        PaginatedResultDto<InvalidProcessorJobLeadDto> GetInvalidProcessorJobLeads(int campaignId, PaginationDto pagination);
        PaginatedResultDto<InvalidProcessorJobLeadDto> GetInvalidProcessorJobLeads(int campaignId, long leadId, PaginationDto pagination);
        PaginatedResultDto<InvalidProcessorJobLeadDto> GetInvalidProcessorJobLeads(Expression<Func<InvalidProcessorJobLead, bool>> search, PaginationDto dto);
        InvalidProcessorJobLeadDto GetInvalidProcessorJobLead(long id);
        InvalidProcessorJobLeadDto CreateOrUpdateInvalidProcessorJobLead(InvalidProcessorJobLeadDto dto);
        int CreateInvalidProcessorJobLead(List<InvalidProcessorJobLeadDto> dto);
    }
}
