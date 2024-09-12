using AutoMapper;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class RoleRepository : BaseRepository<DSGContext>, IRoleRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public RoleRepository(IContentHubSettings settings)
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

        public RoleDto GetRoleById(long roleId)
        {
            RoleDto role = null;

            UseReaderDataContext(ctx =>
            {
                var foundRole = ctx.Role.AsNoTracking()
                                    .Where(w => w.Id == roleId && !w.IsDeleted)
                                    .FirstOrDefault();

                if (foundRole != null)
                {
                    role = _mapper.Map<RoleDto>(foundRole);
                }
            });

            return role;
        }

        public RoleDto GetRoleByName(string roleName)
        {
            RoleDto role = null;

            UseReaderDataContext(ctx =>
            {
                var foundRole = ctx.Role.AsNoTracking()
                                  .Where(w => w.RoleName.ToLower() == roleName.ToLower() && !w.IsDeleted)
                                  .FirstOrDefault();

                if (foundRole != null)
                {
                    role = _mapper.Map<RoleDto>(foundRole);
                }
            });

            return role;
        }

        public RoleDto CreateRole(RoleDto role)
        {
            long createdBy = role.CreatedBy == 0 ? 1 : role.CreatedBy;
            RoleDto createdRole = null;

            var newRole = _mapper.Map<Role>(role);

            UseWriterDataContext(ctx =>
            {
                var foundRole = ctx.Role.AsNoTracking()
                                  .Where(w => w.RoleName.ToLower() == role.RoleName.ToLower() && !w.IsDeleted)
                                  .FirstOrDefault();

                // No existing role
                if (foundRole == null)
                {
                    ctx.Role.Add(newRole);
                    newRole.FillCreated(createdBy);
                    newRole.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdRole = _mapper.Map<RoleDto>(newRole);
                }
            });

            return createdRole;
        }

        public PaginatedResultDto<RoleDto> GetRoleList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto)
        {
            var searchRoles = new List<RoleDto>();
            var sortedRoles = new List<RoleDto>();
            var response = new PaginatedResultDto<RoleDto>();

            UseReaderDataContext(ctx =>
            {
                var foundRoles = ctx.Role.AsNoTracking();

                // For Search Feature
                var getSearchFilter = criteriaDto.Where(w => w.Type != nameof(FilterTypeEnum.Array)).Count();

                if (getSearchFilter > 0)
                {
                    searchRoles = ApplySearchRole(ctx, foundRoles, criteriaDto).ToList();
                }
                if (sortColumnDto.Count() > 0)
                {

                    if (getSearchFilter > 0)
                    {
                        // Sort the search users results
                        sortedRoles = searchRoles.MultipleSort<RoleDto>(SortFieldEnum.Role, sortColumnDto.ToList()).ToList();
                    }
                    else
                    {
                        // Sort the default found users results
                        var roles = foundRoles.Select(r => _mapper.Map<RoleDto>(r)).ToList();

                        sortedRoles = roles.MultipleSort<RoleDto>(SortFieldEnum.Role, sortColumnDto.ToList()).ToList();
                    }

                    response = sortedRoles.AsQueryable().PageQuery(paginationDto);
                }
                else
                {
                    response = foundRoles.PageQuery(paginationDto).Select(r => _mapper.Map<RoleDto>(r));
                }
            });

            return response;
        }

        private IQueryable<RoleDto> ApplySearchRole(DSGContext ctx, IQueryable<Role> filteredRoles, IEnumerable<FilterCriteriaDto> criteriaDto)
        {

            var searchResult = new List<RoleDto>();
            searchResult.AddRange(_mapper.Map<IEnumerable<RoleDto>>(filteredRoles));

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
                    case RoleFields.Id:
                        {
                            searchResult = searchResult.Where(w => w.Id.ToString().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case RoleFields.RoleName:
                        {
                            searchResult = searchResult.Where(w =>
                                                                (w.RoleName != null &&
                                                                w.RoleName.ToLower().Contains(criteriaItem.Value))).ToList();
                            break;
                        }
                    case RoleFields.IsActive:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsActive.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case RoleFields.IsDeleted:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsDeleted.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case RoleFields.CreatedOn:
                        {
                            searchResult = searchResult.Where(w => w.CreatedOn != null && w.CreatedOn >= criteriaItem.DateFrom.Value && w.CreatedOn <= criteriaItem.DateTo.Value).ToList();
                            break;
                        }
                    case RoleFields.UpdatedOn:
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
