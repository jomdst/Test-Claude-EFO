using AutoMapper;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Extensions;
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
    public class GroupRepository : BaseRepository<DSGContext>, IGroupRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public GroupRepository(IContentHubSettings settings)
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

        public GroupDto GetGroupById(long groupId)
        {
            GroupDto group = null;

            UseReaderDataContext(ctx =>
            {
                var foundGroup = ctx.Group.AsNoTracking()
                                   .Where(w => w.Id == groupId && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundGroup != null)
                {
                    group = _mapper.Map<GroupDto>(foundGroup);
                }
            });

            return group;
        }

        public GroupDto GetGroupByName(string groupName)
        {
            GroupDto group = null;

            UseReaderDataContext(ctx =>
            {
                var foundGroup = ctx.Group.AsNoTracking()
                                   .Where(w => w.GroupName.ToLower() == groupName.ToLower() && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundGroup != null)
                {
                    group = _mapper.Map<GroupDto>(foundGroup);
                }
            });

            return group;
        }

        public GroupDto CreateGroup(GroupDto group)
        {
            long createdBy = group.CreatedBy == 0 ? 1 : group.CreatedBy;
            GroupDto createdGroup = null;

            var newGroup = _mapper.Map<Group>(group);

            UseWriterDataContext(ctx =>
            {
                var getGroup = ctx.Group.AsNoTracking()
                                 .Where(u => u.GroupName.ToLower() == group.GroupName.ToLower() && !u.IsDeleted)
                                 .FirstOrDefault();

                // No existing group
                if (getGroup == null)
                {
                    ctx.Group.Add(newGroup);
                    newGroup.FillCreated(createdBy);
                    newGroup.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdGroup = _mapper.Map<GroupDto>(newGroup);
                }
            });

            return createdGroup;
        }

        public IEnumerable<GroupDto> GetGroupByUserId(long userId)
        {
            IEnumerable<GroupDto> userGroup = Enumerable.Empty<GroupDto>();

            UseReaderDataContext(ctx =>
            {
                userGroup = (from g in ctx.Group.AsNoTracking()
                             join ugm in ctx.UserGroupMapping.AsNoTracking()
                             on g.Id equals ugm.GroupdId
                             join u in ctx.User.AsNoTracking()
                             on ugm.UserId equals u.Id

                             where
                             u.Id == userId
                             && u.IsActive && !u.IsDeleted
                             && g.IsActive && !g.IsDeleted
                             && !ugm.IsDeleted

                             select new GroupDto()
                             {
                                 Id = g.Id,
                                 GroupName = g.GroupName,
                                 IsActive = g.IsActive,
                                 IsDeleted = g.IsDeleted,
                                 CreatedOn = g.CreatedOn,
                                 CreatedBy = g.CreatedBy,
                                 UpdatedBy = g.UpdatedBy,
                                 UpdatedOn = g.UpdatedOn
                             }).Distinct().ToList();



            });

            return userGroup;
        }

        public PaginatedResultDto<GroupDto> GetGroupList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto)
        {
            var searchGroups = new List<GroupDto>();
            var sortedGroups = new List<GroupDto>();
            var response = new PaginatedResultDto<GroupDto>();

            UseReaderDataContext(ctx =>
            {
                var foundGroups = ctx.Group.AsNoTracking();

                // For Search Feature
                var getSearchFilter = criteriaDto.Where(w => w.Type != nameof(FilterTypeEnum.Array)).Count();

                if (getSearchFilter > 0)
                {
                    searchGroups = ApplySearchGroup(ctx, foundGroups, criteriaDto).ToList();
                }
                if (sortColumnDto.Count() > 0)
                {

                    if (getSearchFilter > 0)
                    {
                        // Sort the search users results
                        sortedGroups = searchGroups.MultipleSort<GroupDto>(SortFieldEnum.Group, sortColumnDto.ToList()).ToList();
                    }
                    else
                    {
                        // Sort the default found users results
                        var groups = foundGroups.Select(g => _mapper.Map<GroupDto>(g)).ToList();

                        sortedGroups = groups.MultipleSort<GroupDto>(SortFieldEnum.Group, sortColumnDto.ToList()).ToList();
                    }

                    response = sortedGroups.AsQueryable().PageQuery(paginationDto);
                }
                else
                {
                    response = foundGroups.PageQuery(paginationDto).Select(g => _mapper.Map<GroupDto>(g));
                }
            });

            return response;
        }

        private IQueryable<GroupDto> ApplySearchGroup(DSGContext ctx, IQueryable<Group> filteredGroups, IEnumerable<FilterCriteriaDto> criteriaDto)
        {

            var searchResult = new List<GroupDto>();
            searchResult.AddRange(_mapper.Map<IEnumerable<GroupDto>>(filteredGroups));

            foreach (var criteriaItem in criteriaDto)
            {
                // For EnumValues
                var searchEnumValue = new List<string>();

                if (criteriaItem.EnumValue.Count() > 0)
                {
                    foreach (var enumVal in criteriaItem.EnumValue)
                    {
                        searchEnumValue.Add(enumVal.Text.ToLower());
                        //criteriaItem.Value = enumVal.Text.ToString().ToLower();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(criteriaItem.Value))
                    {
                        criteriaItem.Value = criteriaItem.Value.ToLower();
                    }
                }

                switch (criteriaItem.FieldCode)
                {
                    case GroupFields.Id:
                        {
                            searchResult = searchResult.Where(w => w.Id.ToString().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case GroupFields.GroupName:
                        {
                            searchResult = searchResult.Where(w =>
                                                                (w.GroupName != null &&
                                                                w.GroupName.ToLower().Contains(criteriaItem.Value))).ToList();
                            break;
                        }
                    case GroupFields.IsActive:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsActive.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case GroupFields.IsDeleted:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsDeleted.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case GroupFields.CreatedOn:
                        {
                            searchResult = searchResult.Where(w => w.CreatedOn != null && w.CreatedOn >= criteriaItem.DateFrom.Value && w.CreatedOn <= criteriaItem.DateTo.Value).ToList();
                            break;
                        }
                    case GroupFields.UpdatedOn:
                        {
                            searchResult = searchResult = searchResult.Where(w => w.UpdatedOn != null && w.UpdatedOn >= criteriaItem.DateFrom.Value && w.UpdatedOn <= criteriaItem.DateTo.Value).ToList();
                            break;
                        }

                }
            }

            return searchResult.AsQueryable();
        }
    }
}
