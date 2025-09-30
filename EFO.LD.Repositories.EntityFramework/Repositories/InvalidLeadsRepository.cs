using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class InvalidLeadsRepository : BaseRepository<EFOContext>, IInvalidLeadsRepository
    {
        IMapper _mapper;
        private readonly EfoSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public InvalidLeadsRepository(EfoSettings settings)
        {
            _settings = settings;
            _connectionStringReader = CryptographyHelper.Decrypt(settings.AdestraConnectionStringReader, DatabaseConstants.ConnectionStringKey);
            _connectionStringWriter = CryptographyHelper.Decrypt(settings.AdestraConnectionStringWriter, DatabaseConstants.ConnectionStringKey);
            _mapper = AutoMapperLoader.Load();
        }

        public override EFOContext CreateNewReadDataContext()
        {
            return new EFOContext(_connectionStringReader, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public override EFOContext CreateNewWriteDataContext()
        {
            return new EFOContext(_connectionStringWriter, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public PaginatedResultDto<InvalidLeadsBatchJobLogDto> GetInvalidLeadsBatchJobLogs(PaginationDto pagination)
        {
            var response = new PaginatedResultDto<InvalidLeadsBatchJobLogDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidLeadsBatchJobLogs
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(pagination)
                              .Select(s => _mapper.Map<InvalidLeadsBatchJobLogDto>(s));
            });

            return response;
        }

        public InvalidLeadsBatchJobLogDto GetLatestInvalidLeadsBatchJobLog()
        {
            InvalidLeadsBatchJobLogDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidLeadsBatchJobLogs
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderByDescending(ord => ord.Id)
                              .Select(s => _mapper.Map<InvalidLeadsBatchJobLogDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public InvalidLeadsBatchJobLogDto GetInvalidLeadsBatchJobLog(long id)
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
                    foundEntity.CreatedTsStart = dto.CreatedTsStart;
                    foundEntity.CreatedTsEnd = dto.CreatedTsEnd;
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

        public PaginatedResultDto<InvalidLeadDto> GetInvalidLeads(Expression<Func<InvalidLead, bool>> search, PaginationDto pagination)
        {
            var response = new PaginatedResultDto<InvalidLeadDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidLeads
                              .AsNoTracking()
                              .Where(search)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(pagination)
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

        public PaginatedResultDto<InvalidProcessorJobLeadDto> GetInvalidProcessorJobLeads(int campaignId, PaginationDto pagination)
        {
            return GetInvalidProcessorJobLeads(x => x.CampaignId == campaignId && !x.IsDeleted, pagination);
        }

        public PaginatedResultDto<InvalidProcessorJobLeadDto> GetInvalidProcessorJobLeads(int campaignId, long leadId, PaginationDto pagination)
        {
            return GetInvalidProcessorJobLeads(x => x.CampaignId == campaignId && x.LeadId == leadId && !x.IsDeleted, pagination);
        }

        public PaginatedResultDto<InvalidProcessorJobLeadDto> GetInvalidProcessorJobLeads(Expression<Func<InvalidProcessorJobLead, bool>> search, PaginationDto pagination)
        {
            var response = new PaginatedResultDto<InvalidProcessorJobLeadDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidProcessorJobLeads
                              .AsNoTracking()
                              .Where(search)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(pagination)
                              .Select(s => _mapper.Map<InvalidProcessorJobLeadDto>(s));
            });

            return response;
        }

        public InvalidProcessorJobLeadDto GetInvalidProcessorJobLead(long id)
        {
            InvalidProcessorJobLeadDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.InvalidProcessorJobLeads
                              .AsNoTracking()
                              .Where(w => w.Id == id)
                              .Select(s => _mapper.Map<InvalidProcessorJobLeadDto>(s))
                              .FirstOrDefault();
            });

            return response;
        }

        public InvalidProcessorJobLeadDto CreateOrUpdateInvalidProcessorJobLead(InvalidProcessorJobLeadDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;
            InvalidProcessorJobLeadDto response = null;
            var newEntity = _mapper.Map<InvalidProcessorJobLead>(dto);
            newEntity.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                InvalidProcessorJobLead foundEntity = null;

                if (dto.Id > 0)
                {
                    foundEntity = ctx.InvalidProcessorJobLeads
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();
                }

                if (foundEntity == null)
                {
                    ctx.InvalidProcessorJobLeads.Add(newEntity);
                    newEntity.FillCreated(createdBy);
                    newEntity.FillUpdated(createdBy);
                    ctx.SaveChanges();
                    response = _mapper.Map<InvalidProcessorJobLeadDto>(newEntity);
                }
                else
                {
                    foundEntity.ProcessorJobLeadId = dto.ProcessorJobLeadId;
                    foundEntity.CreatedTs = dto.CreatedTs;
                    foundEntity.LeadId = dto.LeadId;
                    foundEntity.CampaignId = dto.CampaignId;
                    foundEntity.Message = dto.Message;
                    foundEntity.ProcessorJobId = dto.ProcessorJobId;
                    foundEntity.CampaignJobLabel = dto.CampaignJobLabel;
                    foundEntity.InvalidLeadsBatchJobLogId = dto.InvalidLeadsBatchJobLogId;
                    foundEntity.IsDeleted = dto.IsDeleted;
                    foundEntity.FillUpdated(createdBy);
                    ctx.InvalidProcessorJobLeads.Update(foundEntity);
                    ctx.SaveChanges();
                    response = _mapper.Map<InvalidProcessorJobLeadDto>(foundEntity);
                }
            });

            return response;
        }

        public int CreateInvalidProcessorJobLead(List<InvalidProcessorJobLeadDto> dto)
        {
            int afftectedRecords = 0;

            UseWriterDataContext(ctx =>
            {
                foreach (var item in dto)
                {
                    long createdBy = item.CreatedBy == 0 ? 1 : item.CreatedBy;
                    var newEntity = _mapper.Map<InvalidProcessorJobLead>(item);
                    newEntity.IsDeleted = false;
                    ctx.InvalidProcessorJobLeads.Add(newEntity);
                    newEntity.FillCreated(createdBy);
                    newEntity.FillUpdated(createdBy);
                    //_mapper.Map<InvalidProcessorJobLeadDto>(newEntity);
                }

                afftectedRecords = ctx.SaveChanges();
            });

            return afftectedRecords;
        }
    }
}
