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
    public class SAI_MemberPressMemberRepository : BaseRepository<DSGContext>, ISAI_MemberPressMemberRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public SAI_MemberPressMemberRepository(IContentHubSettings settings)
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

        public SAI_MemberPressMemberDto GetMember(long memberId)
        {
            SAI_MemberPressMemberDto member = null;

            UseReaderDataContext(ctx =>
            {
                member = ctx.SAI_MemberPressMember
                                .AsNoTracking()
                                .Where(w => w.MemberId == memberId && !w.IsDeleted)
                                .Select(s => _mapper.Map<SAI_MemberPressMemberDto>(s))
                                .FirstOrDefault();

            });

            return member;
        }

        public SAI_MemberPressMemberDto GetMemberByEmail(string email)
        {
            SAI_MemberPressMemberDto member = null;

            UseReaderDataContext(ctx =>
            {
                member = ctx.SAI_MemberPressMember
                                .AsNoTracking()
                                .Where(w => w.Email.ToLower() == email.ToLower() && !w.IsDeleted)
                                .Select(s => _mapper.Map<SAI_MemberPressMemberDto>(s))
                                .FirstOrDefault();

            });

            return member;
        }

        public SAI_MemberPressMemberDto CreateMember(SAI_MemberPressMemberDto member)
        {
            long createdBy = member.CreatedBy == 0 ? 1 : member.CreatedBy;
            SAI_MemberPressMemberDto createdMember = null;

            var newMember = _mapper.Map<SAI_MemberPressMember>(member);

            UseWriterDataContext(ctx =>
            {
                var foundMember = ctx.SAI_MemberPressMember
                                         .AsNoTracking()
                                         .Where(w => w.MemberId == member.MemberId && !w.IsDeleted)
                                         .FirstOrDefault();

                // No existing member
                if (foundMember == null)
                {
                    ctx.SAI_MemberPressMember.Add(newMember);
                    newMember.FillCreated(createdBy);
                    newMember.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdMember = _mapper.Map<SAI_MemberPressMemberDto>(newMember);
                }
            });

            return createdMember;
        }

        public SAI_MemberPressMemberDto UpdateMember(SAI_MemberPressMemberDto member)
        {
            long createdBy = member.CreatedBy == 0 ? 1 : member.CreatedBy;
            SAI_MemberPressMemberDto updatedMember = null;

            UseWriterDataContext(ctx =>
            {
                var foundMember = ctx.SAI_MemberPressMember
                                         .AsNoTracking()
                                         .Where(w => w.MemberId == member.MemberId && !w.IsDeleted)
                                         .FirstOrDefault();

                if (foundMember != null)
                {
                    foundMember.MembershipId = member.MembershipId;
                    foundMember.MembershipTitle = member.MembershipTitle;
                    foundMember.MemberId = member.MemberId;
                    foundMember.FirstName = member.FirstName;
                    foundMember.LastName = member.LastName;
                    foundMember.EventType = member.EventType;
                    foundMember.MemberSubscriptionId = member.MemberSubscriptionId;
                    foundMember.SubscriptionKey = member.SubscriptionKey;
                    foundMember.HivebriteUserId = member.HivebriteUserId;
                    foundMember.HivebriteRoleId = member.HivebriteRoleId;
                    foundMember.HivebriteGroupId = member.HivebriteGroupId;
                    foundMember.IsDeleted = member.IsDeleted;

                    ctx.SAI_MemberPressMember.Update(foundMember);

                    foundMember.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    updatedMember = _mapper.Map<SAI_MemberPressMemberDto>(foundMember);
                }
            });

            return updatedMember;
        }
    }
}
