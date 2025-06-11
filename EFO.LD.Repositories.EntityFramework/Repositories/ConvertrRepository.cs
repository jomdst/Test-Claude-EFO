using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Loaders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class ConvertrRepository : BaseRepository<EFOContext>, IConvertrRepository
    {
        IMapper _mapper;
        private readonly EfoSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public ConvertrRepository(EfoSettings settings)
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

        #region ConvertrPublisher

        public ConvertrPublisherFieldDto AddPublisherField(ConvertrPublisherFieldDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            var newField = _mapper.Map<ConvertrPublisherField>(dto);
            newField.IsDeleted = false;

            ConvertrPublisherFieldDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundField = ctx.ConvertrPublisherField
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundField == null)
                {
                    ctx.ConvertrPublisherField.Add(newField);
                    newField.FillCreated(createdBy);
                    newField.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<ConvertrPublisherFieldDto>(newField);
                }
            });

            return response;
        }

        public ConvertrPublisherFieldDto GetPublisherFields(int campaignId, int formId)
        {
            ConvertrPublisherFieldDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.ConvertrPublisherField
                              .AsNoTracking()
                              .Where(w => w.CampaignId == campaignId && w.FormId == formId && !w.IsDeleted)
                              .Select(s => _mapper.Map<ConvertrPublisherFieldDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        #endregion

        #region UploadedConvertrFiles

        public UploadedConvertrFilesDto AddConvertrFile(UploadedConvertrFilesDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            var newFiled = _mapper.Map<UploadedConvertrFiles>(dto);
            newFiled.IsDeleted = false;

            UploadedConvertrFilesDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundFile = ctx.UploadedConvertrFiles
                                    .AsNoTracking()
                                    .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                    .FirstOrDefault();

                if (foundFile == null)
                {
                    ctx.UploadedConvertrFiles.Add(newFiled);
                    newFiled.FillCreated(createdBy);
                    newFiled.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<UploadedConvertrFilesDto>(newFiled);
                }
            });

            return response;
        }

        public UploadedConvertrFilesDto UpdateConvertrFile(UploadedConvertrFilesDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            UploadedConvertrFilesDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundFile = ctx.UploadedConvertrFiles
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundFile != null)
                {
                    foundFile.FileName = dto.FileName;
                    foundFile.Label = dto.Label;
                    foundFile.Tag = dto.Tag;
                    foundFile.UploadedStatus = dto.UploadedStatus;
                    foundFile.TotalLeadsCount = dto.TotalLeadsCount;
                    foundFile.SuccessfulLeadsCount = dto.SuccessfulLeadsCount;
                    foundFile.SuccessfulLeadsFileName = dto.SuccessfulLeadsFileName;
                    foundFile.FailedLeadsCount = dto.FailedLeadsCount;
                    foundFile.FailedLeadsFileName = dto.FailedLeadsFileName;
                    foundFile.IsDeleted = dto.IsDeleted;

                    foundFile.FillUpdated(createdBy);

                    ctx.UploadedConvertrFiles.Update(foundFile);

                    ctx.SaveChanges();

                    response = _mapper.Map<UploadedConvertrFilesDto>(foundFile);
                }
            });

            return response;
        }

        public UploadedConvertrFilesDto GetConvertrFileById(long id)
        {
            UploadedConvertrFilesDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.UploadedConvertrFiles
                              .AsNoTracking()
                              .Where(w => w.Id == id && !w.IsDeleted)
                              .Select(s => _mapper.Map<UploadedConvertrFilesDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public UploadedConvertrFilesDto GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId)
        {
            UploadedConvertrFilesDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.UploadedConvertrFiles
                              .AsNoTracking()
                              .Where(w => w.CampaignId == campaignId && w.FormId == formId && !w.IsDeleted)
                              .Select(s => _mapper.Map<UploadedConvertrFilesDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        #endregion

        #region UploadedConvertrFileRecords

        public UploadedConvertrFileRecordsDto AddConvertrFileRecord(UploadedConvertrFileRecordsDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            var newRecord = _mapper.Map<UploadedConvertrFileRecords>(dto);
            newRecord.IsDeleted = false;

            UploadedConvertrFileRecordsDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundRecord = ctx.UploadedConvertrFileRecords
                                     .AsNoTracking()
                                     .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                     .FirstOrDefault();

                if (foundRecord == null)
                {
                    ctx.UploadedConvertrFileRecords.Add(newRecord);
                    newRecord.FillCreated(createdBy);
                    newRecord.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<UploadedConvertrFileRecordsDto>(newRecord);
                }
            });

            return response;
        }

        public UploadedConvertrFileRecordsDto GetConvertrRecordFileById(long id)
        {
            UploadedConvertrFileRecordsDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.UploadedConvertrFileRecords
                              .AsNoTracking()
                              .Where(w => w.Id == id && !w.IsDeleted)
                              .Select(s => _mapper.Map<UploadedConvertrFileRecordsDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId, PaginationDto pagination)
        {
            var response = new PaginatedResultDto<UploadedConvertrFileRecordsDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.UploadedConvertrFileRecords
                              .AsNoTracking()
                              .Where(w => w.CampaignId == campaignId && w.FormId == formId && !w.IsDeleted)
                              .PageQuery(pagination)
                              .Select(s => _mapper.Map<UploadedConvertrFileRecordsDto>(s));

            });

            return response;
        }

        public PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormIdAndRecordStatus(int campaignId, int formId, int recordStatus, PaginationDto pagination)
        {
            var response = new PaginatedResultDto<UploadedConvertrFileRecordsDto>();

            UseReaderDataContext(ctx =>
            {
                switch (recordStatus)
                {
                    case (int)RecordStatusEnum.All:

                        Console.WriteLine($"Get all records of CID[{campaignId}] FormId[{formId}]");

                        response = ctx.UploadedConvertrFileRecords
                                      .AsNoTracking()
                                      .Where(w => w.CampaignId == campaignId && w.FormId == formId && !w.IsDeleted)
                                      .PageQuery(pagination)
                                      .Select(s => _mapper.Map<UploadedConvertrFileRecordsDto>(s));

                        break;

                    default:

                        Console.WriteLine($"Get {(RecordStatusEnum)recordStatus} records of CID[{campaignId}] FormId[{formId}]");

                        response = ctx.UploadedConvertrFileRecords
                                      .AsNoTracking()
                                      .Where(w => w.CampaignId == campaignId && w.FormId == formId && w.RecordStatus == recordStatus && !w.IsDeleted)
                                      .PageQuery(pagination)
                                      .Select(s => _mapper.Map<UploadedConvertrFileRecordsDto>(s));

                        break;
                }

            });

            return response;
        }

        #endregion
    }
}
