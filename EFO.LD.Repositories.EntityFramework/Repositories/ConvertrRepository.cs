using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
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
    }
}
