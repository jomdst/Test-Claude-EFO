using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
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
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class LeadProcessingRepository : BaseRepository<EFOContext>, ILeadProcessingRepository
    {
        IMapper _mapper;
        private readonly EfoSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public LeadProcessingRepository(EfoSettings settings)
        {
            this._settings = settings;
            this._connectionStringReader = CryptographyHelper.Decrypt(settings.AdestraConnectionStringReader, DatabaseConstants.ConnectionStringKey);
            this._connectionStringWriter = CryptographyHelper.Decrypt(settings.AdestraConnectionStringWriter, DatabaseConstants.ConnectionStringKey);
            _mapper = AutoMapperLoader.Load();
        }

        public override EFOContext CreateNewReadDataContext()
        {
            return new EFOContext(this._connectionStringReader, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public override EFOContext CreateNewWriteDataContext()
        {
            return new EFOContext(this._connectionStringWriter, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public LeadProcessingDto GetRecord(string email, int campaignId, int formId)
        {
            LeadProcessingDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.LeadProcessing
                              .AsNoTracking()
                              .Where(w => w.Email.ToLower() == email.ToLower() && w.CampaignId == campaignId && w.FormId == formId && !w.IsDeleted)
                              .Select(s => _mapper.Map<LeadProcessingDto>(s))
                              .FirstOrDefault();
                                   


            });

            return response;
        }

        public LeadProcessingDto AddLeadProcessingRecord (LeadProcessingDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;
           
            var newLead = _mapper.Map<LeadProcessing>(dto);

            LeadProcessingDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundLead = ctx.LeadProcessing
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundLead == null)
                {
                    ctx.LeadProcessing.Add(newLead);
                    newLead.FillCreated(createdBy);
                    newLead.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<LeadProcessingDto>(newLead);
                }
            });

            return response;
        }

        public IEnumerable<LeadProcessingDto> AddLeadProcessingRecords(IEnumerable<LeadProcessingDto> dto)
        {
            var newLeads = _mapper.Map<IEnumerable<LeadProcessing>>(dto);

            IEnumerable<LeadProcessingDto> response = Enumerable.Empty<LeadProcessingDto>();

            UseWriterDataContext(ctx =>
            {
                ctx.LeadProcessing.AddRange(newLeads);

                ctx.SaveChanges();

                response = _mapper.Map<IEnumerable<LeadProcessingDto>>(newLeads);

            });

            return response;
        }

        public LeadProcessingDto UpdateLeadProcessingRecord (LeadProcessingDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            LeadProcessingDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundLead = ctx.LeadProcessing
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundLead != null)
                {

                    foundLead.Email = !string.IsNullOrEmpty(dto.Email) ? dto.Email : foundLead.Email;
                    foundLead.CampaignId = dto.CampaignId.HasValue ? dto.CampaignId : foundLead.CampaignId;
                    foundLead.FormId = dto.FormId.HasValue ? dto.FormId : foundLead.FormId;
                    foundLead.Cq1Response = !string.IsNullOrEmpty(dto.Cq1Response) ? dto.Cq1Response : foundLead.Cq1Response;
                    foundLead.Cq2Response = !string.IsNullOrEmpty(dto.Cq2Response) ? dto.Cq2Response : foundLead.Cq2Response;
                    foundLead.PublisherCreatedDate = dto.PublisherCreatedDate.HasValue ? dto.PublisherCreatedDate : foundLead.PublisherCreatedDate;
                    foundLead.LinkUrl = !string.IsNullOrEmpty(dto.LinkUrl) ? dto.LinkUrl : foundLead.LinkUrl;
                    foundLead.IsReprocessed = dto.IsReprocessed.HasValue ? dto.IsReprocessed : foundLead.IsReprocessed;
                    foundLead.IsWordpressRecord = dto.IsWordpressRecord.HasValue ? dto.IsWordpressRecord : foundLead.IsWordpressRecord;
                    foundLead.IsDeleted = dto.IsDeleted;

                    foundLead.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<LeadProcessingDto>(foundLead);
                }
            });

            return response;
        }
    }
}
