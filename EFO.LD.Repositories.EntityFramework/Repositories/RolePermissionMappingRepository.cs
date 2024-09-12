using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using EFO.LD.Core.Extensions;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class RolePermissionMappingRepository : BaseRepository<DSGContext>, IRolePermissionMappingRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public RolePermissionMappingRepository(IContentHubSettings settings)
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

        public PaginatedResultDto<PermissionDto> GetRolePermissionMappingList(long roleId, PaginationDto paginationDto)
        {
            var response = new PaginatedResultDto<PermissionDto>();

            UseReaderDataContext(ctx =>
            {
                var permissionList = (from r in ctx.Role.AsNoTracking()
                                      join rpm in ctx.RolePermissionMapping.AsNoTracking()
                                      on r.Id equals rpm.RoleId
                                      join per in ctx.Permission.AsNoTracking()
                                      on rpm.PermissionId equals per.Id

                                      where
                                      r.Id == roleId
                                      && r.IsActive && !r.IsDeleted
                                      && !rpm.IsDeleted
                                      && per.IsActive && !per.IsDeleted

                                      select new PermissionDto()
                                      {
                                          Id = r.Id,
                                          PermissionName = per.PermissionName,
                                          IsActive = per.IsActive,
                                          IsDeleted = per.IsDeleted,
                                          CreatedOn = per.CreatedOn,
                                          CreatedBy = per.CreatedBy,
                                          UpdatedBy = per.UpdatedBy,
                                          UpdatedOn = per.UpdatedOn
                                      }).Distinct().ToList();

                response = permissionList.AsQueryable().PageQuery(paginationDto);

            });

            return response;
        }
    }
}
