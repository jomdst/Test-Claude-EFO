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
    public class PermissionRepository : BaseRepository<DSGContext>, IPermissionRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public PermissionRepository(IContentHubSettings settings)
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

        public PermissionDto GetPermissionById(long permissionId)
        {
            PermissionDto perm = null;

            UseReaderDataContext(ctx =>
            {
                var foundPerm = ctx.Permission.AsNoTracking()
                                   .Where(w => w.Id == permissionId && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundPerm != null)
                {
                    perm = _mapper.Map<PermissionDto>(foundPerm);
                }
            });

            return perm;
        }

        public PermissionDto GetPermissionByName(string permissionName)
        {
            PermissionDto perm = null;

            UseReaderDataContext(ctx =>
            {
                var foundPerm = ctx.Permission.AsNoTracking()
                                   .Where(w => w.PermissionName.ToLower() == permissionName.ToLower() && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundPerm != null)
                {
                    perm = _mapper.Map<PermissionDto>(foundPerm);
                }
            });

            return perm;
        }

        public PermissionDto CreatePermission(PermissionDto perm)
        {
            long createdBy = perm.CreatedBy == 0 ? 1 : perm.CreatedBy;
            PermissionDto createdPermission = null;

            var newPermission = _mapper.Map<Permission>(perm);

            UseWriterDataContext(ctx =>
            {
                var foundPerm = ctx.Permission.AsNoTracking()
                                 .Where(u => u.PermissionName.ToLower() == perm.PermissionName.ToLower() && !u.IsDeleted)
                                 .FirstOrDefault();

                // No existing permission
                if (foundPerm == null)
                {
                    ctx.Permission.Add(newPermission);
                    newPermission.FillCreated(createdBy);
                    newPermission.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdPermission = _mapper.Map<PermissionDto>(newPermission);
                }
            });

            return createdPermission;
        }

        public IEnumerable<PermissionDto> GetUserPermissionList(long userId)
        {
            IEnumerable<PermissionDto> permissionList = Enumerable.Empty<PermissionDto>();

            UseReaderDataContext(ctx =>
            {
                permissionList = (from ugm in ctx.UserGroupMapping.AsNoTracking()
                                  join u in ctx.User.AsNoTracking()
                                  on ugm.UserId equals u.Id
                                  join g in ctx.Group.AsNoTracking()
                                  on ugm.GroupdId equals g.Id
                                  join grm in ctx.GroupRoleMapping.AsNoTracking()
                                  on ugm.Id equals grm.UserGroupMappingId
                                  join r in ctx.Role.AsNoTracking()
                                  on grm.RoleId equals r.Id
                                  join rpm in ctx.RolePermissionMapping.AsNoTracking()
                                  on grm.RoleId equals rpm.RoleId
                                  join per in ctx.Permission.AsNoTracking()
                                  on rpm.PermissionId equals per.Id
                                  join prod in ctx.Product.AsNoTracking()
                                  on per.ProductId equals prod.Id

                                  where

                                  u.Id == userId &&
                                  !u.IsDeleted && u.IsActive &&
                                  !g.IsDeleted && g.IsActive &&
                                  !ugm.IsDeleted &&
                                  !grm.IsDeleted &&
                                  !r.IsDeleted && r.IsActive &&
                                  !rpm.IsDeleted &&
                                  !per.IsDeleted && per.IsActive &&
                                  !prod.IsDeleted && prod.IsActive

                                  select new PermissionDto()
                                  {
                                      Id = per.Id,
                                      PermissionName = per.PermissionName,
                                      ProductId = per.ProductId,
                                      IsActive = per.IsActive,
                                      IsDeleted = per.IsDeleted,
                                      CreatedBy = per.CreatedBy,
                                      CreatedOn = per.CreatedOn,
                                      UpdatedBy = per.UpdatedBy,
                                      UpdatedOn = per.UpdatedOn
                                  }).ToList();

            });

            return permissionList;
        }
    }
}
