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
    public class UserGroupMappingRepository : BaseRepository<DSGContext>, IUserGroupMappingRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public UserGroupMappingRepository(IContentHubSettings settings)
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

        public UserGroupMappingDto GetUserGroupMappingById(long id)
        {
            UserGroupMappingDto userGroupMapping = null;

            UseReaderDataContext(ctx =>
            {
                var foundUserGroupMapping = ctx.UserGroupMapping.AsNoTracking()
                                               .Where(w => w.Id == id && !w.IsDeleted)
                                               .FirstOrDefault();

                if (foundUserGroupMapping != null)
                {
                    userGroupMapping = _mapper.Map<UserGroupMappingDto>(foundUserGroupMapping);
                }
            });

            return userGroupMapping;
        }

        public IEnumerable<UserGroupMappingDto> GetUserListUserGroupMappingByUserId(long userId)
        {
            IEnumerable<UserGroupMappingDto> userListUserGroupMapping = Enumerable.Empty<UserGroupMappingDto>();

            UseReaderDataContext(ctx =>
            {
                var foundUserGroupMapping = ctx.UserGroupMapping.AsNoTracking()
                                               .Where(w => w.UserId == userId && !w.IsDeleted)
                                               .ToList();

                if (foundUserGroupMapping != null && foundUserGroupMapping.Count > 0)
                {
                    userListUserGroupMapping = _mapper.Map<IEnumerable<UserGroupMappingDto>>(foundUserGroupMapping);
                }
            });

            return userListUserGroupMapping;
        }

        public UserGroupMappingDto CreateUserGroupMapping(UserGroupMappingDto userGroupMapping)
        {
            UserGroupMappingDto createdUserGroupMapping = null;

            var newUserGroupMapping = _mapper.Map<UserGroupMapping>(userGroupMapping);

            UseWriterDataContext(ctx =>
            {
                var foundUserGroupMapping = ctx.UserGroupMapping.AsNoTracking()
                                             .Where(w => w.GroupdId == userGroupMapping.GroupdId && w.UserId == userGroupMapping.UserId && !w.IsDeleted)
                                             .FirstOrDefault();

                // No existing user group mapping
                if (foundUserGroupMapping == null)
                {
                    ctx.UserGroupMapping.Add(newUserGroupMapping);
                    ctx.SaveChanges();

                    createdUserGroupMapping = _mapper.Map<UserGroupMappingDto>(newUserGroupMapping);
                }
            });

            return createdUserGroupMapping;
        }

        public UserGroupMappingDto GetUserGroupMappingByUserAndGroupId(long userId, long groupId)
        {
            UserGroupMappingDto userGroupMapping = null;

            UseReaderDataContext(ctx =>
            {
                var foundUserGroupMapping = ctx.UserGroupMapping.AsNoTracking()
                                               .Where(w => w.UserId == userId && w.GroupdId == groupId && !w.IsDeleted)
                                               .FirstOrDefault();

                if (foundUserGroupMapping != null)
                {
                    userGroupMapping = _mapper.Map<UserGroupMappingDto>(foundUserGroupMapping);
                }
            });

            return userGroupMapping;
        }

        public IEnumerable<GroupRolesDto> GetGroupRolesByUserId(long userId)
        {
            IEnumerable<GroupRolesDto> groupRoles = Enumerable.Empty<GroupRolesDto>();

            UseReaderDataContext(ctx =>
            {
                groupRoles = (from ugm in ctx.UserGroupMapping.AsNoTracking()
                              join u in ctx.User.AsNoTracking()
                              on ugm.UserId equals u.Id
                              join g in ctx.Group.AsNoTracking()
                              on ugm.GroupdId equals g.Id

                              let grm = ctx.GroupRoleMapping.AsNoTracking().Where(w => w.UserGroupMappingId == ugm.Id).Select(s => s.RoleId).ToList()

                              where

                              u.Id == userId &&
                              !u.IsDeleted && u.IsActive &&
                              !g.IsDeleted && g.IsActive &&
                              !ugm.IsDeleted

                              select new GroupRolesDto()
                              {
                                  GroupId = g.Id,
                                  GroupName = g.GroupName,
                                  RoleIds = grm,
                                  UserGroupId = ugm.UserId

                              }).ToList();

                foreach (var group in groupRoles)
                {
                    var roles = ctx.Role.AsNoTracking().Where(w => w.IsActive && !w.IsDeleted && group.RoleIds.Distinct().Any(a => a == w.Id)).ToList();

                    if (roles != null && roles.Count > 0)
                    {
                        group.Roles = _mapper.Map<IEnumerable<RoleDto>>(roles);
                    }
                }

            });

            return groupRoles;
        }
    }
}
