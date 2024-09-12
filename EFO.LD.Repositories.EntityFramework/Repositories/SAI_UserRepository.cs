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
    public class SAI_UserRepository : BaseRepository<DSGContext>, ISAI_UserRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public SAI_UserRepository(IContentHubSettings settings)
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

        public SAI_UserDto GetUserByEmail(string email)
        {
            SAI_UserDto user = null;

            UseReaderDataContext(ctx =>
            {
                var foundUser = ctx.SAI_User.AsNoTracking()
                                            .Where(w => w.Email.ToLower() == email.ToLower() && !w.IsDeleted)
                                            .FirstOrDefault();

                if (foundUser != null)
                {
                    user = _mapper.Map<SAI_UserDto>(foundUser);
                }
            });

            return user;
        }

        public SAI_UserDto CreateUser(SAI_UserDto user)
        {
            long createdBy = user.CreatedBy == 0 ? 1 : user.CreatedBy;
            SAI_UserDto createdUser = null;

            var newUser = _mapper.Map<SAI_User>(user);

            UseWriterDataContext(ctx =>
            {
                var foundUser = ctx.SAI_User.AsNoTracking()
                                            .Where(w => w.Email.ToLower() == user.Email.ToLower() && !w.IsDeleted)
                                            .FirstOrDefault();

                // No existing user
                if (foundUser == null)
                {
                    ctx.SAI_User.Add(newUser);
                    newUser.FillCreated(createdBy);
                    newUser.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdUser = _mapper.Map<SAI_UserDto>(newUser);
                }
            });

            return createdUser;
        }

        public SAI_UserDto UpdateUser(SAI_UserDto user)
        {
            long createdBy = user.CreatedBy == 0 ? 1 : user.CreatedBy;
            SAI_UserDto updatedUser = null;

            UseWriterDataContext(ctx =>
            {
                var foundUser = ctx.SAI_User.AsNoTracking()
                                             .Where(w => w.Email.ToLower() == user.Email.ToLower() && !w.IsDeleted)
                                             .FirstOrDefault();

                if (foundUser != null)
                {
                    foundUser.FirstName = user.FirstName;
                    foundUser.MiddleName = user.MiddleName;
                    foundUser.LastName = user.LastName;
                    foundUser.StripeCustomerId = user.StripeCustomerId;
                    foundUser.StripeProductId = user.StripeProductId;
                    foundUser.StripeSubscriptionId = user.StripeSubscriptionId;
                    foundUser.StripeSubscriptionStatus = user.StripeSubscriptionStatus;
                    foundUser.StripeInvoiceId = user.StripeInvoiceId;
                    foundUser.StripeEvent = user.StripeEvent;
                    foundUser.HivebriteUserId = user.HivebriteUserId;
                    foundUser.HivebriteRoleId = user.HivebriteRoleId;
                    foundUser.HivebriteGroupId = user.HivebriteGroupId;
                    foundUser.IsDeleted = user.IsDeleted;

                    ctx.SAI_User.Update(foundUser);

                    foundUser.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    updatedUser = _mapper.Map<SAI_UserDto>(foundUser);
                }
            });

            return updatedUser;
        }
    }
}
