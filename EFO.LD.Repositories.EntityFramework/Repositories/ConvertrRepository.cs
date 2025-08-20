using Amazon.Runtime;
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
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using LinqKit;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Constants;
using Microsoft.SqlServer.Server;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.LeadFile;
using Microsoft.AspNetCore.Http.HttpResults;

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

        public ConvertrPublisherFieldDto UpdatePublisherField(ConvertrPublisherFieldDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            ConvertrPublisherFieldDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundField = ctx.ConvertrPublisherField
                                    .AsNoTracking()
                                    .Where(w => w.CampaignId == dto.CampaignId && w.FormId == dto.FormId && !w.IsDeleted)
                                    .FirstOrDefault();

                if (foundField != null)
                {
                    foundField.FormName = dto.FormName;
                    foundField.FormFields = dto.FormFields;

                    foundField.FillUpdated(createdBy);

                    ctx.ConvertrPublisherField.Update(foundField);

                    ctx.SaveChanges();

                    response = _mapper.Map<ConvertrPublisherFieldDto>(foundField);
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

        public PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormIdAndRecordStatus(long convertrFileId, int campaignId, int formId, int recordStatus, PaginationDto pagination)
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
                                      .Where(w => w.UploadedConvertrFileId == convertrFileId && w.CampaignId == campaignId && w.FormId == formId && !w.IsDeleted)
                                      .PageQuery(pagination)
                                      .Select(s => _mapper.Map<UploadedConvertrFileRecordsDto>(s));

                        break;

                    default:

                        Console.WriteLine($"Get {(RecordStatusEnum)recordStatus} records of CID[{campaignId}] FormId[{formId}]");

                        response = ctx.UploadedConvertrFileRecords
                                      .AsNoTracking()
                                      .Where(w => w.UploadedConvertrFileId == convertrFileId && w.CampaignId == campaignId && w.FormId == formId && w.RecordStatus == recordStatus && !w.IsDeleted)
                                      .PageQuery(pagination)
                                      .Select(s => _mapper.Map<UploadedConvertrFileRecordsDto>(s));

                        break;
                }

            });

            return response;
        }

        public UploadedFilesRecordCountDetailsDto GetConvertrTotalRecordDetailsCountById(long uploadedConvertrFileId)
        {
            var response = new UploadedFilesRecordCountDetailsDto();

            UseReaderDataContext(ctx =>
            {
                var record = ctx.UploadedConvertrFileRecords
                                .AsNoTracking()
                                .Where(w => w.UploadedConvertrFileId == uploadedConvertrFileId && !w.IsDeleted)
                                .ToList();

                if (record.Any())
                {
                    response.TotalLeadCount = record.Count();
                    response.SuccessfullLeadCount = record.Where(w => w.RecordStatus == (int)RecordStatusEnum.Success).Count();
                    response.FailedLeadCount = record.Where(w => w.RecordStatus == (int)RecordStatusEnum.Failed).Count();
                }

            });

            return response;
        }

        #endregion

        #region SearchUploadedConvertrFiles


        private IQueryable<UploadedConvertrFilesDto> ApplySearchFile(EFOContext ctx, IQueryable<UploadedConvertrFiles> files, IEnumerable<FilterCriteriaDto> criteriaDto)
        {
            var searchResult = _mapper.Map<IEnumerable<UploadedConvertrFilesDto>>(files);

            var whereClause = LinqKit.PredicateBuilder.New<UploadedConvertrFilesDto>();

            foreach (var criteriaItem in criteriaDto)
            {
                // For enumValues

                var searchEnumValue = new List<string>();

                if (criteriaItem.EnumValue.Any())
                {
                    foreach (var enumVal in criteriaItem.EnumValue)
                    {
                        searchEnumValue.Add(enumVal.Text.ToLower());
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(criteriaItem.Value))
                    {
                        criteriaItem.Value = criteriaItem.Value.ToLower();
                    }
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.Id)
                {
                    whereClause = whereClause.Or(w => w.Id != null && w.Id.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.Filename)
                {
                    whereClause = whereClause.Or(w => w.FileName != null && w.FileName.ToLower().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.Label)
                {
                    whereClause = whereClause.Or(w => w.Label != null && w.Label.ToLower().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.Tag)
                {
                    whereClause = whereClause.Or(w => w.Tag != null && w.Tag.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.CampaignId)
                {
                    whereClause = whereClause.Or(w => w.CampaignId != null && w.CampaignId.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.FormId)
                {
                    whereClause = whereClause.Or(w => w.FormId != null && w.FormId.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.Email)
                {
                    whereClause = whereClause.Or(w => w.Email != null && w.Email.ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.UploadedStatus)
                {
                    whereClause = whereClause.Or(w => w.UploadedStatus != null && w.UploadedStatus.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.TotalLeadsCount)
                {
                    whereClause = whereClause.Or(w => w.TotalLeadsCount != null && w.TotalLeadsCount.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.SuccessfulLeadsCount)
                {
                    whereClause = whereClause.Or(w => w.SuccessfulLeadsCount != null && w.SuccessfulLeadsCount.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.SuccessfulLeadsFilename)
                {
                    whereClause = whereClause.Or(w => w.SuccessfulLeadsFileName != null && w.SuccessfulLeadsFileName.ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.FailedLeadsCount)
                {
                    whereClause = whereClause.Or(w => w.FailedLeadsCount != null && w.FailedLeadsCount.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.FailedLeadsFilename)
                {
                    whereClause = whereClause.Or(w => w.FailedLeadsFileName != null && w.FailedLeadsFileName.ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.CreatedBy)
                {
                    whereClause = whereClause.Or(w => w.CreatedBy != null && w.CreatedBy.ToString().ToLower().Contains(criteriaItem.Value));
                }

                if (criteriaItem.FieldCode == UploadedConvertrFileFields.CreatedOn)
                {
                    whereClause = whereClause.Or(w => w.CreatedOn != null && w.CreatedOn.ToString().ToLower().Contains(criteriaItem.Value));
                }
            }

            var result = searchResult.AsQueryable().AsExpandable().Where(whereClause);

            if (result != null && result.Any())
            {
                foreach (var file in result)
                {
                    // presigned Url
                }
            }

            return result;
        }

        public PaginatedResultDto<UploadedConvertrFilesDto> GetUploadedConvertrFiles(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto)
        {
            var searchFile = new List<UploadedConvertrFilesDto>();
            var sortedFile = new List<UploadedConvertrFilesDto>();
            var searchResult = new PaginatedResultDto<UploadedConvertrFilesDto>();

            UseReaderDataContext(ctx =>
            {

                var foundFile = ctx.UploadedConvertrFiles
                                   .AsNoTracking()
                                   .Where(w => !w.IsDeleted)
                                   .ToList();

                // For search filter
                var getSearchFilter = criteriaDto.Where(w => w.Type != nameof(FilterTypeEnum.Array)).Count();

                if (getSearchFilter > 0)
                {
                    searchFile = ApplySearchFile(ctx, foundFile.AsQueryable(), criteriaDto).ToList();
                }

                if (sortColumnDto.Any())
                {
                    if (getSearchFilter > 0)
                    {
                        sortedFile = searchFile.MultipleSort<UploadedConvertrFilesDto>(SortFieldEnum.UploadedConvertrFile, sortColumnDto.ToList()).ToList();
                    }
                    else
                    {
                        var uploadedFile = foundFile.Select(s => _mapper.Map<UploadedConvertrFilesDto>(s)).ToList();
                        sortedFile = uploadedFile.MultipleSort<UploadedConvertrFilesDto>(SortFieldEnum.UploadedConvertrFile, sortColumnDto.ToList()).ToList();
                    }

                    searchResult = sortedFile.AsQueryable().PageQuery(paginationDto);
                }
                else
                {
                    if (getSearchFilter > 0)
                    {
                        searchResult = searchFile.PageQuery(paginationDto).Select(s => _mapper.Map<UploadedConvertrFilesDto>(s));
                    }
                    else
                    {
                        searchResult = foundFile.PageQuery(paginationDto).Select(s => _mapper.Map<UploadedConvertrFilesDto>(s));
                    }
                }

            });

            return searchResult;
        }

        public UploadedConvertrFilesDto UpdateUploadedConvertrFileLabel(UpdateUploadedLabelRequestModel request)
        {

            UploadedConvertrFilesDto response = null;

            UseReaderDataContext(ctx =>
            {
                var uploadedFile = ctx.UploadedConvertrFiles
                                      .AsNoTracking()
                                      .Where(w => w.Id == request.ID && !w.IsDeleted)
                                      .FirstOrDefault();

                if (uploadedFile != null)
                {
                    uploadedFile.Label = request.Label;
                    uploadedFile.FillUpdated(uploadedFile.UpdatedBy);

                    ctx.UploadedConvertrFiles.Update(uploadedFile);
                    ctx.SaveChanges();

                    response = _mapper.Map<UploadedConvertrFilesDto>(uploadedFile);
                }


            });

            return response;
        }

        #endregion

        #region User

        public UserDto GetUserById(long userId)
        {
            UserDto user = null;

            UseReaderDataContext(ctx =>
            {
                var foundUser = ctx.User.AsNoTracking()
                                   .Where(w => w.Id == userId && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundUser != null)
                {
                    user = _mapper.Map<UserDto>(foundUser);
                }
            });

            return user;
        }

        #endregion
    }
}
