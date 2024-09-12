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
    public class SAI_MemberPressMembershipRepository : BaseRepository<DSGContext>, ISAI_MemberPressMembershipRepository
    { 
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public SAI_MemberPressMembershipRepository(IContentHubSettings settings)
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

        public SAI_MemberPressMembershipDto GetMembership(long membershipId)
        {
            SAI_MemberPressMembershipDto membership = null;

            UseReaderDataContext(ctx =>
            {
                membership = ctx.SAI_MemberPressMembership
                                .AsNoTracking()
                                .Where(w => w.MembershipId == membershipId && !w.IsDeleted)
                                .Select(s => _mapper.Map<SAI_MemberPressMembershipDto>(s))
                                .FirstOrDefault();

            });

            return membership;
        }

        public SAI_MemberPressMembershipDto GetMembershipForBulkUpload()
        {
            SAI_MemberPressMembershipDto membership = null;

            UseReaderDataContext(ctx =>
            {
                membership = ctx.SAI_MemberPressMembership
                                .AsNoTracking()
                                .Where(w => w.IsBulkUpload.HasValue && w.IsBulkUpload.Value && !w.IsDeleted)
                                .Select(s => _mapper.Map<SAI_MemberPressMembershipDto>(s))
                                .FirstOrDefault();

            });

            return membership;
        }

        public IEnumerable<SAI_MemberPressMembershipDto> GetAllMembership()
        {
            IEnumerable<SAI_MemberPressMembershipDto> memberships = Enumerable.Empty<SAI_MemberPressMembershipDto>();

            UseReaderDataContext(ctx =>
            {
                var foundMemberships = ctx.SAI_MemberPressMembership
                                          .AsNoTracking()
                                          .Where(w => !w.IsDeleted)
                                          .ToList();

                if (foundMemberships.Any())
                {
                    memberships = _mapper.Map<IEnumerable<SAI_MemberPressMembershipDto>>(foundMemberships);
                }
            });

            return memberships;
        }

        public SAI_MemberPressMembershipDto CreateMembership(SAI_MemberPressMembershipDto membership)
        {
            long createdBy = membership.CreatedBy == 0 ? 1 : membership.CreatedBy;
            SAI_MemberPressMembershipDto createdMembership = null;

            var newMembership = _mapper.Map<SAI_MemberPressMembership>(membership);

            UseWriterDataContext(ctx =>
            {
                var foundMembership = ctx.SAI_MemberPressMembership
                                         .AsNoTracking()
                                         .Where(w => w.MembershipId == membership.MembershipId && !w.IsDeleted)
                                         .FirstOrDefault();

                // No existing membership
                if (foundMembership == null)
                {
                    ctx.SAI_MemberPressMembership.Add(newMembership);
                    newMembership.FillCreated(createdBy);
                    newMembership.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdMembership = _mapper.Map<SAI_MemberPressMembershipDto>(newMembership);
                }
            });

            return createdMembership;
        }

        public SAI_MemberPressMembershipDto UpdateMembership(SAI_MemberPressMembershipDto membership)
        {
            long createdBy = membership.CreatedBy == 0 ? 1 : membership.CreatedBy;
            SAI_MemberPressMembershipDto updatedMembership = null;

            UseWriterDataContext(ctx =>
            {
                var foundMembership = ctx.SAI_MemberPressMembership
                                         .AsNoTracking()
                                         .Where(w => w.MembershipId == membership.MembershipId && !w.IsDeleted)
                                         .FirstOrDefault();

                if (foundMembership != null)
                {
                    foundMembership.MembershipId = membership.MembershipId;
                    foundMembership.MembershipTitle = membership.MembershipTitle;
                    foundMembership.MembershipStatus = membership.MembershipStatus;
                    foundMembership.IsFreeTrial = membership.IsFreeTrial;
                    foundMembership.IsDeleted = membership.IsDeleted;
                    foundMembership.IsBulkUpload = membership.IsBulkUpload;

                    ctx.SAI_MemberPressMembership.Update(foundMembership);

                    foundMembership.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    updatedMembership = _mapper.Map<SAI_MemberPressMembershipDto>(foundMembership);
                }
            });

            return updatedMembership;
        }
    }
}
