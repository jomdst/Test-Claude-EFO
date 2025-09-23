using Amazon.DynamoDBv2.DocumentModel;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Extensions;
using EFO.LD.Repositories.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public partial class AdestraRepository
    {
        public PaginatedResultDto<InvalidLeadsBatchJobLogDto> GetInvalidLeadsBatchJobLogs(PaginationDto dto)
        {
            var response = new PaginatedResultDto<InvalidLeadsBatchJobLogDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidLeadsBatchJobLogs
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(dto)
                              .Select(s => _mapper.Map<InvalidLeadsBatchJobLogDto>(s));

            });

            return response;
        }

        public InvalidLeadsBatchJobLogDto GetInvalidLeadsBatchJobLogDto(long id)
        {
            InvalidLeadsBatchJobLogDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidLeadsBatchJobLogs
                              .AsNoTracking()
                              .Where(w => w.Id == id)
                              .Select(s => _mapper.Map<InvalidLeadsBatchJobLogDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public InvalidLeadsBatchJobLogDto CreateOrUpdateInvalidLeadsBatchJobLog(InvalidLeadsBatchJobLogDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            InvalidLeadsBatchJobLogDto response = null;

            var newEntity = _mapper.Map<InvalidLeadsBatchJobLog>(dto);
            newEntity.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundEntity = ctx.InvalidLeadsBatchJobLogs
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundEntity == null)
                {
                    ctx.InvalidLeadsBatchJobLogs.Add(newEntity);
                    newEntity.FillCreated(createdBy);
                    newEntity.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<InvalidLeadsBatchJobLogDto>(newEntity);
                }
                else
                {
                    foundEntity.StartedAt = dto.StartedAt;
                    foundEntity.CompletedAt = dto.CompletedAt;
                    foundEntity.LeadCount = dto.LeadCount;
                    foundEntity.Status = dto.Status;
                    foundEntity.IsDeleted = dto.IsDeleted;

                    foundEntity.FillUpdated(createdBy);

                    ctx.InvalidLeadsBatchJobLogs.Update(foundEntity);

                    ctx.SaveChanges();

                    response = _mapper.Map<InvalidLeadsBatchJobLogDto>(foundEntity);
                }

            });

            return response;
        }

        public PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(int campaignId, PaginationDto pagination)
        {
            return GetInvalidLeads(x => x.Version == 0 && !x.IsDeleted && x.CampaignId == campaignId, pagination);
        }

        public PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(int campaignId, long leadId, PaginationDto pagination)
        {
            return GetInvalidLeads(x => x.Version == 0 && !x.IsDeleted && x.CampaignId == campaignId && x.LeadId == leadId, pagination);
        }

        public PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(Expression<Func<InvalidLead, bool>> search, PaginationDto dto)
        {
            var response = new PaginatedResultDto<InvalidLeadDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidLeads
                              .AsNoTracking()
                              .Where(search)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(dto)
                              .Select(s => _mapper.Map<InvalidLeadDto>(s));

            });

            return response;
        }

        public InvalidLeadDto GetInvalidLead(long id)
        {
            InvalidLeadDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidLeads
                              .AsNoTracking()
                              .Where(w => w.Id == id)
                              .Select(s => _mapper.Map<InvalidLeadDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public InvalidLeadDto CreateOrUpdateInvalidLead(InvalidLeadDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            InvalidLeadDto response = null;

            var newEntity = _mapper.Map<InvalidLead>(dto);
            newEntity.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundEntity = ctx.InvalidLeads
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted && w.Version == 0)
                                   .FirstOrDefault();

                if (foundEntity == null)
                {
                    // add version 0
                    newEntity.FillCreated(createdBy);
                    newEntity.FillUpdated(createdBy);                    
                    newEntity.Version = 0;
                    newEntity.CurrentVersion = 1;
                    ctx.InvalidLeads.Add(newEntity);

                    // add version 1
                    var firstVersionEntity = _mapper.Map<InvalidLead>(dto);
                    firstVersionEntity.FillCreated(createdBy);
                    firstVersionEntity.FillUpdated(createdBy);
                    firstVersionEntity.IsDeleted = false;
                    firstVersionEntity.Version = 1;
                    firstVersionEntity.CurrentVersion = 1;
                    ctx.InvalidLeads.Add(firstVersionEntity);

                    ctx.SaveChanges();

                    response = _mapper.Map<InvalidLeadDto>(newEntity);
                }
                else
                {
                    foundEntity.LeadId = dto.LeadId;
                    foundEntity.LeadCreatedAt = dto.LeadCreatedAt;
                    foundEntity.Publisher = dto.Publisher;
                    foundEntity.PublisherId = dto.PublisherId;
                    foundEntity.FirstName = dto.FirstName;
                    foundEntity.LastName = dto.LastName;
                    foundEntity.Email = dto.Email;
                    foundEntity.PostCode = dto.PostCode;
                    foundEntity.Advertiser = dto.Advertiser;
                    foundEntity.AdvertiserId = dto.AdvertiserId;
                    foundEntity.CampaignId = dto.CampaignId;
                    foundEntity.CampaignName = dto.CampaignName;
                    foundEntity.QAFlags = dto.QAFlags;
                    foundEntity.InvalidReasons = dto.InvalidReasons;
                    foundEntity.InvalidLeadsBatchJobLogId = dto.InvalidLeadsBatchJobLogId;
                    foundEntity.IsDeleted = dto.IsDeleted;
                    foundEntity.CurrentVersion = foundEntity.CurrentVersion++;
                    foundEntity.IsDeleted = dto.IsDeleted;

                    foundEntity.FillUpdated(createdBy);

                    ctx.InvalidLeads.Update(foundEntity);

                    // create historical version
                    var newVersionEntity = _mapper.Map<InvalidLead>(dto);
                    newVersionEntity.FillCreated(createdBy);
                    newVersionEntity.FillUpdated(createdBy);
                    newVersionEntity.IsDeleted = false;
                    newVersionEntity.Version = foundEntity.CurrentVersion;
                    newVersionEntity.CurrentVersion = foundEntity.CurrentVersion;                    
                    ctx.InvalidLeads.Add(newVersionEntity);

                    ctx.SaveChanges();

                    response = _mapper.Map<InvalidLeadDto>(foundEntity);
                }

            });

            return response;
        }
    }
}
