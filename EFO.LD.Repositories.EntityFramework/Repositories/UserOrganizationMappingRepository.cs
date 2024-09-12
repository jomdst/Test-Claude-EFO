using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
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
    public class UserOrganizationMappingRepository : BaseRepository<DSGContext>, IUserOrganizationMappingRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public UserOrganizationMappingRepository(IContentHubSettings settings)
        {
            this._settings = settings;
            this._connectionStringReader = CryptographyHelper.Decrypt(settings.ConnectionStringReader, DatabaseConstants.ConnectionStringKey);
            this._connectionStringWriter = CryptographyHelper.Decrypt(settings.ConnectionStringWriter, DatabaseConstants.ConnectionStringKey);
            _mapper = AutoMapperLoader.Load();
        }

        public override DSGContext CreateNewReadDataContext()
        {
            return new DSGContext(this._connectionStringReader, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public override DSGContext CreateNewWriteDataContext()
        {
            return new DSGContext(this._connectionStringWriter, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public UserOrganizationMappingDto CreateUserOrgMapping(UserOrganizationMappingDto userOrgMapping)
        {
            UserOrganizationMappingDto createdUserOrgMapping = null;

            var newUserOrgMapping = _mapper.Map<UserOrganizationMapping>(userOrgMapping);

            UseWriterDataContext(ctx =>
            {
                var foundUserOrgMapping = ctx.UserOrganizationMapping.AsNoTracking()
                                             .Where(w => w.OrgId == userOrgMapping.OrgId && w.UserId == userOrgMapping.UserId && !w.IsDeleted)
                                             .FirstOrDefault();

                // No existing user org mapping
                if (foundUserOrgMapping == null)
                {
                    ctx.UserOrganizationMapping.Add(newUserOrgMapping);
                    ctx.SaveChanges();

                    createdUserOrgMapping = _mapper.Map<UserOrganizationMappingDto>(newUserOrgMapping);
                }
            });

            return createdUserOrgMapping;
        }
    }
}
