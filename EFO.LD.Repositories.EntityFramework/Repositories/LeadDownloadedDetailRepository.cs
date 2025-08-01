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
    public class LeadDownloadedDetailRepository : BaseRepository<EFOContext>, ILeadDownloadedDetailRepository
    {
        IMapper _mapper;
        private readonly EfoSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public LeadDownloadedDetailRepository(EfoSettings settings)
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

        public LeadDownloadDetailsDto AddLeadDownloaded(LeadDownloadDetailsDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            var newDetails = _mapper.Map<LeadDownloadDetails>(dto);
            newDetails.IsDeleted = false;

            LeadDownloadDetailsDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundDetails = ctx.LeadDownloadDetails
                                      .AsNoTracking()
                                      .Where(w => 
                                             w.CampaignId == dto.CampaignId && 
                                             w.FormId == dto.FormId && 
                                             w.SiteId == dto.SiteId &&
                                             !w.IsDeleted)
                                      .FirstOrDefault();

                if (foundDetails == null)
                {
                    ctx.LeadDownloadDetails.Add(newDetails);
                    newDetails.FillCreated(createdBy);
                    newDetails.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<LeadDownloadDetailsDto>(newDetails);
                }
            });

            return response;
        }
    }
}
