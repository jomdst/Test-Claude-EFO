using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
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
    public class LeadAutoUploadRepository : BaseRepository<EFOContext>, ILeadAutoUploadRepository
    {
        IMapper _mapper;
        private readonly EfoSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public LeadAutoUploadRepository(EfoSettings settings)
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

        public LeadAutoUploadDto UpsertUploadHeader(LeadAutoUploadDto dto)
        {
            var newLeadAutoUpload = _mapper.Map<LeadAutoUpload>(dto);

            UseWriterDataContext(ctx =>
            {
                var foundLead = ctx.LeadAutoUpload
                                   .AsNoTracking()
                                   //.Where(w => w.Id == dto.Id && w.CampaignId == dto.CampaignId)
                                   .Where(w => w.Id == dto.Id)
                                   .FirstOrDefault();


                if (foundLead == null)
                {
                    newLeadAutoUpload.CreatedOn = DateTime.UtcNow;
                    newLeadAutoUpload.Active = false;

                    ctx.LeadAutoUpload.Add(newLeadAutoUpload);
                    ctx.SaveChanges();

                    dto = _mapper.Map<LeadAutoUploadDto>(newLeadAutoUpload);
                    return;
                }

                //foreach (var property in dto.ModifiedProperties)
                //{
                //    var entry = ctx.Entry(foundLead);
                //    entry.Property(property).IsModified = true;
                //    entry.Property(property).CurrentValue =
                //        dto.GetType().GetProperty(property)?.GetValue(dto);
                //}

                foundLead.UpdatedOn = DateTime.UtcNow;
                foundLead.PublishedBy = dto.PublishedBy;

                if (dto.CampaignDomainLimit != 0)
                    foundLead.CampaignDomainLimit = dto.CampaignDomainLimit;
                //foundLead.CronSchedule = dto.CronSchedule;

                if (dto.PublisheEnd.HasValue)
                {
                    foundLead.EndDate = dto.PublisheEnd;
                }

                if (dto.PublisheStart.HasValue)
                    foundLead.StartDate = dto.PublisheStart;

                if (dto.TotalOrder != 0)
                    foundLead.TotalOrder = dto.TotalOrder;

                if (dto.Active != null && dto.Active != foundLead.Active)
                    foundLead.Active = (bool)dto.Active;

                ctx.LeadAutoUpload.Update(foundLead);

                ctx.SaveChanges();

                dto = _mapper.Map<LeadAutoUploadDto>(foundLead);
            });

            return dto;

        }

        public void AddUploadRecord(LeadAutoUploadRecordsDto dto)
        {
            var newLeadAutoUploadRecord = _mapper.Map<LeadAutoUploadRecords>(dto);

            UseWriterDataContext(ctx =>
            {
                newLeadAutoUploadRecord.Action = dto.Action;
                newLeadAutoUploadRecord.CreatedOn = DateTime.UtcNow;
                newLeadAutoUploadRecord.UpdatedByUser = dto.UpdatedByUser;
                newLeadAutoUploadRecord.TotalPublished = dto.TotalPublished;
                newLeadAutoUploadRecord.TotalOrder = dto.TotalOrder;
                newLeadAutoUploadRecord.Result = dto.Result;
                newLeadAutoUploadRecord.Remarks = dto.Remarks;

                ctx.LeadAutoUploadRecords.Add(newLeadAutoUploadRecord);
                ctx.SaveChanges();
            });
        }

        public LeadAutoUploadDto GetUpload(int id)
        {
            throw new NotImplementedException();
        }

        public List<LeadAutoUploadRecordsDto> GetUploadRecords(Expression<Func<LeadAutoUploadRecords, bool>> exppression)
        {

            var listResult = new List<LeadAutoUploadRecordsDto>();


            UseWriterDataContext(ctx =>
            {
                listResult = [.. ctx.LeadAutoUploadRecords.Where(exppression).Include(l => l.LeadAutoUpload).ToList().Select(l =>
                {
                    return _mapper.Map<LeadAutoUploadRecordsDto>(l);
                })];

            });

            return listResult;
        }

        public List<LeadAutoUploadDto> GetUploadHeaderRecords(Expression<Func<LeadAutoUpload, bool>> exppression)
        {
            var listResult = new List<LeadAutoUploadDto>();

            UseWriterDataContext(ctx =>
            {
                listResult = [.. ctx.LeadAutoUpload.Where(exppression).Include(l => l.LeadAutoUploadRecords).ToList().Select(l =>
                {
                    var failed = l.LeadAutoUploadRecords.Where(lr => lr.Action == 4 && lr.Result == false ).Count();
                    var totalPublished = l.LeadAutoUploadRecords.Where(lr => lr.Action == 4 && lr.Result == true).Count();
                   
                    var leadUploadDto = _mapper.Map<LeadAutoUploadDto>(l);
                    leadUploadDto.Failed = failed;
                    leadUploadDto.TotalPublished = totalPublished;

                    return leadUploadDto;
                })];

            });

            return listResult;
        }

        public List<UploadedConvertrFileRecordsDto> GetConvertrFileRecords(Expression<Func<UploadedConvertrFileRecords, bool>> exppression)
        {
            var listResult = new List<UploadedConvertrFileRecordsDto>();


            UseWriterDataContext(ctx =>
            {
                listResult = [.. ctx.UploadedConvertrFileRecords
                    .Where(exppression).ToList()
                    .Select(l =>
                        {
                            return _mapper.Map<UploadedConvertrFileRecordsDto>(l);
                        })];

            });

            return listResult;
        }
    }
}
