using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Loaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using EFO.LD.Core.Extensions;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class GroupRoleMappingRepository : BaseRepository<DSGContext>, IGroupRoleMappingRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;
        public GroupRoleMappingRepository(IContentHubSettings settings)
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

        public GroupRoleMappingDto GetGroupRoleMappingById(long id)
        {
            GroupRoleMappingDto groupRoleMapping = null;

            UseReaderDataContext(ctx =>
            {
                var foundGroupRoleMapping = ctx.GroupRoleMapping.AsNoTracking()
                                               .Where(w => w.Id == id && !w.IsDeleted)
                                               .FirstOrDefault();

                if (foundGroupRoleMapping != null)
                {
                    groupRoleMapping = _mapper.Map<GroupRoleMappingDto>(foundGroupRoleMapping);
                }
            });

            return groupRoleMapping;
        }

        public IEnumerable<GroupRoleMappingDto> GetGroupRoleMappingListByGroupId(long groupId)
        {
            IEnumerable<GroupRoleMappingDto> groupRoleMappingList = Enumerable.Empty<GroupRoleMappingDto>();

            UseReaderDataContext(ctx =>
            {
                groupRoleMappingList = (from grm in ctx.GroupRoleMapping.AsNoTracking()
                                        join ugm in ctx.UserGroupMapping.AsNoTracking()
                                        on grm.UserGroupMappingId equals ugm.Id
                                        join r in ctx.Role.AsNoTracking()
                                        on grm.RoleId equals r.Id
                                        join g in ctx.Group.AsNoTracking()
                                        on ugm.GroupdId equals g.Id

                                        where
                                        g.Id == groupId &&
                                        !g.IsDeleted && g.IsActive &&
                                        !r.IsDeleted && r.IsActive &&
                                        !ugm.IsDeleted &&
                                        !grm.IsDeleted

                                        select new GroupRoleMappingDto()
                                        {
                                            Id = grm.Id,
                                            UserGroupMappingId = ugm.Id,
                                            RoleId = r.Id,
                                            IsDeleted = grm.IsDeleted

                                        }).ToList();
            });

            return groupRoleMappingList;
        }

        public IEnumerable<GroupRoleMappingDto> GetGroupRoleMappingListByUserId(long userId)
        {
            IEnumerable<GroupRoleMappingDto> groupRoleMappingList = Enumerable.Empty<GroupRoleMappingDto>();

            UseReaderDataContext(ctx =>
            {
                groupRoleMappingList = (from grm in ctx.GroupRoleMapping.AsNoTracking()
                                        join ugm in ctx.UserGroupMapping.AsNoTracking()
                                        on grm.UserGroupMappingId equals ugm.Id
                                        join r in ctx.Role.AsNoTracking()
                                        on grm.RoleId equals r.Id
                                        join g in ctx.Group.AsNoTracking()
                                        on ugm.GroupdId equals g.Id
                                        join u in ctx.User.AsNoTracking()
                                        on ugm.UserId equals u.Id

                                        where
                                        u.Id == userId &&
                                        !u.IsDeleted && u.IsActive &&
                                        !g.IsDeleted && g.IsActive &&
                                        !r.IsDeleted && r.IsActive &&
                                        !ugm.IsDeleted &&
                                        !grm.IsDeleted

                                        select new GroupRoleMappingDto()
                                        {
                                            Id = grm.Id,
                                            UserGroupMappingId = ugm.Id,
                                            RoleId = r.Id,
                                            IsDeleted = grm.IsDeleted

                                        }).ToList();
            });

            return groupRoleMappingList;
        }

        public GroupRoleMappingDto CreateGroupRoleMapping(GroupRoleMappingDto groupRoleMapping)
        {
            GroupRoleMappingDto createdGroupRoleMapping = null;

            var newGroupRoleMapping = _mapper.Map<GroupRoleMapping>(groupRoleMapping);

            UseWriterDataContext(ctx =>
            {
                var getGroupRoleMapping = ctx.GroupRoleMapping.AsNoTracking()
                                             .Where(w => w.UserGroupMappingId == groupRoleMapping.UserGroupMappingId && w.RoleId == groupRoleMapping.RoleId && !w.IsDeleted)
                                             .FirstOrDefault();

                // No existing group role mapping
                if (getGroupRoleMapping == null)
                {
                    ctx.GroupRoleMapping.Add(newGroupRoleMapping);
                    ctx.SaveChanges();

                    createdGroupRoleMapping = _mapper.Map<GroupRoleMappingDto>(newGroupRoleMapping);
                }
            });

            return createdGroupRoleMapping;
        }

        public GroupRoleMappingDto GetGroupRoleMappingByUserMappingAndRoleId(long ugmId, long roleId)
        {
            GroupRoleMappingDto getGroupRoleMapping = null;

            UseWriterDataContext(ctx =>
            {
                var foundGroupRoleMapping = ctx.GroupRoleMapping.AsNoTracking()
                                             .Where(w => w.UserGroupMappingId == ugmId && w.RoleId == roleId && !w.IsDeleted)
                                             .FirstOrDefault();

                // No existing group role mapping
                if (foundGroupRoleMapping != null)
                {
                    getGroupRoleMapping = _mapper.Map<GroupRoleMappingDto>(foundGroupRoleMapping);
                }

            });

            return getGroupRoleMapping;
        }

        public PaginatedResultDto<RoleDto> GetGroupRoleMappingList(long groupId, PaginationDto paginationDto)
        {
            var response = new PaginatedResultDto<RoleDto>();

            UseReaderDataContext(ctx =>
            {
                var roleList = (from g in ctx.Group.AsNoTracking()
                                join ugm in ctx.UserGroupMapping.AsNoTracking()
                                 on g.Id equals ugm.GroupdId
                                join grm in ctx.GroupRoleMapping.AsNoTracking()
                                on ugm.Id equals grm.UserGroupMappingId
                                join r in ctx.Role.AsNoTracking()
                                on grm.RoleId equals r.Id

                                where
                                g.Id == groupId
                                && g.IsActive && !g.IsDeleted
                                && !ugm.IsDeleted
                                && !grm.IsDeleted

                                select new RoleDto()
                                {
                                    Id = r.Id,
                                    RoleName = r.RoleName,
                                    IsActive = r.IsActive,
                                    IsDeleted = r.IsDeleted,
                                    CreatedOn = r.CreatedOn,
                                    CreatedBy = r.CreatedBy,
                                    UpdatedBy = r.UpdatedBy,
                                    UpdatedOn = r.UpdatedOn
                                }).Distinct().ToList();

                response = roleList.AsQueryable().PageQuery(paginationDto);

            });

            return response;
        }
    }
}
