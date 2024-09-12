using AutoMapper;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Utils;
using EFO.LD.Entites;
using EFO.LD.Repositories.Core;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class UserRepository : BaseRepository<DSGContext>, IUserRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public UserRepository(IContentHubSettings settings)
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

        public UserDto GetUserByEmail(string email)
        {
            UserDto user = null;

            UseReaderDataContext(ctx =>
            {
                var foundUser = ctx.User.AsNoTracking()
                                   .Where(w => w.Email.ToLower() == email.ToLower() && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundUser != null)
                {
                    user = _mapper.Map<UserDto>(foundUser);
                }
            });

            return user;
        }

        public UserDto CreateUser(UserDto user)
        {
            long createdBy = user.CreatedBy == 0 ? 1 : user.CreatedBy;
            UserDto createdUser = null;

            var newUser = _mapper.Map<User>(user);

            UseWriterDataContext(ctx =>
            {
                var foundUser = ctx.User.AsNoTracking()
                                 .Where(w => w.Email.ToLower() == user.Email.ToLower() && !w.IsDeleted)
                                 .FirstOrDefault();

                // No existing user
                if (foundUser == null)
                {
                    ctx.User.Add(newUser);
                    newUser.FillCreated(createdBy);
                    newUser.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdUser = _mapper.Map<UserDto>(newUser);
                }
            });

            return createdUser;
        }

        public UserDto UpdateUser(UserDto user)
        {
            long createdBy = user.CreatedBy == 0 ? 1 : user.CreatedBy;
            UserDto updatedUser = null;

            UseWriterDataContext(ctx =>
            {
                var foundUser = ctx.User.AsNoTracking()
                                 .Where(w => w.Email.ToLower() == user.Email.ToLower() && !w.IsDeleted)
                                 .FirstOrDefault();

                if (foundUser != null)
                {
                    foundUser.FirstName = user.FirstName ?? foundUser.FirstName;
                    foundUser.LastName = user.LastName ?? foundUser.LastName;
                    foundUser.MobileNumber = user.MobileNumber ?? foundUser.MobileNumber;
                    foundUser.IsPasswordResetRequired = user.IsPasswordResetRequired;
                    foundUser.IsActive = user.IsActive;
                    foundUser.IsLocked = user.IsLocked;
                    foundUser.IsDeleted = user.IsDeleted;

                    ctx.User.Update(foundUser);

                    foundUser.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    updatedUser = _mapper.Map<UserDto>(foundUser);
                }
            });

            return updatedUser;
        }

        public PaginatedResultDto<UserDto> GetUserList(PaginationDto paginationDto, IEnumerable<FilterCriteriaDto> criteriaDto, IEnumerable<SortColumnDto> sortColumnDto)
        {
            var searchUsers = new List<UserDto>();
            var sortedUsers = new List<UserDto>();
            var response = new PaginatedResultDto<UserDto>();

            UseReaderDataContext(ctx =>
            {

                var foundUsers = ctx.User.AsNoTracking();

                // For Search Feature
                var getSearchFilter = criteriaDto.Where(w => w.Type != nameof(FilterTypeEnum.Array)).Count();

                if (getSearchFilter > 0)
                {
                    searchUsers = ApplySearchUser(ctx, foundUsers, criteriaDto).ToList();
                }
                if (sortColumnDto.Count() > 0)
                {

                    if (getSearchFilter > 0)
                    {
                        // Sort the search users results
                        sortedUsers = searchUsers.MultipleSort<UserDto>(SortFieldEnum.User, sortColumnDto.ToList()).ToList();
                    }
                    else
                    {
                        // Sort the default found users results
                        var users = foundUsers.Select(u => _mapper.Map<UserDto>(u)).ToList();

                        sortedUsers = users.MultipleSort<UserDto>(SortFieldEnum.User, sortColumnDto.ToList()).ToList();
                    }

                    response = sortedUsers.AsQueryable().PageQuery(paginationDto);
                }
                else
                {
                    response = foundUsers.PageQuery(paginationDto).Select(u => _mapper.Map<UserDto>(u));
                }

            });

            return response;
        }

        private IQueryable<UserDto> ApplySearchUser(DSGContext ctx, IQueryable<User> filteredUsers, IEnumerable<FilterCriteriaDto> criteriaDto)
        {

            var searchResult = new List<UserDto>();
            searchResult.AddRange(_mapper.Map<IEnumerable<UserDto>>(filteredUsers));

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
                    case UserFields.Id:
                        {
                            searchResult = searchResult.Where(w => w.Id.ToString().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case UserFields.FirstName:
                        {
                            searchResult = searchResult.Where(w =>
                                                                (w.FirstName != null &&
                                                                w.FirstName.ToLower().Contains(criteriaItem.Value))).ToList();
                            break;
                        }
                    case UserFields.LastName:
                        {
                            searchResult = searchResult.Where(w =>
                                                                (w.LastName != null &&
                                                                w.LastName.ToLower().Contains(criteriaItem.Value))).ToList();
                            break;
                        }
                    case UserFields.Email:
                        {
                            searchResult = searchResult.Where(w => w.Email != null && w.Email.ToLower().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case UserFields.ProviderType:
                        {
                            searchResult = searchResult.Where(w => w.ProviderType != null && w.ProviderType.ToString().ToLower().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case UserFields.ProviderTypeName:
                        {
                            searchResult = searchResult.Where(w => w.ProviderType != null && w.ProviderType.ToString().ToLower().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case UserFields.MobileNumber:
                        {
                            searchResult = searchResult.Where(w => w.MobileNumber != null && w.MobileNumber.ToLower().Contains(criteriaItem.Value)).ToList();
                            break;
                        }
                    case UserFields.IsPasswordResetRequired:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsPasswordResetRequired.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case UserFields.IsActive:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsActive.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case UserFields.IsLocked:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsLocked.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case UserFields.IsDeleted:
                        {
                            searchResult = searchResult.Where(w => searchEnumValue.Any(a => w.IsDeleted.ToString().ToLower() == a)).ToList();
                            break;
                        }
                    case UserFields.CreatedOn:
                        {
                            searchResult = searchResult.Where(w => w.CreatedOn != null && w.CreatedOn >= criteriaItem.DateFrom.Value && w.CreatedOn <= criteriaItem.DateTo.Value).ToList();
                            break;
                        }
                    case UserFields.UpdatedOn:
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
