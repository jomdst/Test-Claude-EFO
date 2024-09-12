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
    public class OrganizationRepository : BaseRepository<DSGContext>, IOrganizationRepository
    {
        IMapper _mapper;
        private readonly IContentHubSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public OrganizationRepository(IContentHubSettings settings)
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

        public OrganizationDto GetOrgById(long orgId)
        {
            OrganizationDto org = null;

            UseReaderDataContext(ctx =>
            {
                var foundOrg = ctx.Organization.AsNoTracking()
                                  .Where(w => w.Id == orgId && !w.IsDeleted)
                                  .FirstOrDefault();

                if (foundOrg != null)
                {
                    org = _mapper.Map<OrganizationDto>(foundOrg);
                }
            });

            return org;
        }

        public OrganizationDto GetOrgByName(string orgName)
        {
            OrganizationDto org = null;

            UseReaderDataContext(ctx =>
            {
                var foundOrg = ctx.Organization.AsNoTracking()
                                  .Where(w => w.OrgName.ToLower() == orgName.ToLower() && !w.IsDeleted)
                                  .FirstOrDefault();

                if (foundOrg != null)
                {
                    org = _mapper.Map<OrganizationDto>(foundOrg);
                }
            });

            return org;
        }

        public OrganizationDto CreateOrg(OrganizationDto org)
        {
            long createdBy = org.CreatedBy == 0 ? 1 : org.CreatedBy;
            OrganizationDto createdOrg = null;

            var newOrg = _mapper.Map<Organization>(org);

            UseWriterDataContext(ctx =>
            {
                var foundOrg = ctx.Organization.AsNoTracking()
                                .Where(u => u.OrgName.ToLower() == org.OrgName.ToLower() && !u.IsDeleted)
                                .FirstOrDefault();

                // No existing org
                if (foundOrg == null)
                {
                    ctx.Organization.Add(newOrg);
                    newOrg.FillCreated(createdBy);
                    newOrg.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    createdOrg = _mapper.Map<OrganizationDto>(newOrg);
                }
            });

            return createdOrg;
        }

        public IEnumerable<OrganizationDto> GetOrgByUserId(long userId)
        {
            IEnumerable<OrganizationDto> userOrg = Enumerable.Empty<OrganizationDto>();

            UseReaderDataContext(ctx =>
            {
                userOrg = (from org in ctx.Organization.AsNoTracking()
                           join uom in ctx.UserOrganizationMapping.AsNoTracking()
                           on org.Id equals uom.OrgId
                           join u in ctx.User.AsNoTracking()
                           on uom.UserId equals u.Id

                           where
                           u.Id == userId
                           && u.IsActive && !u.IsDeleted
                           && org.IsActive && !org.IsDeleted
                           && !uom.IsDeleted

                           select new OrganizationDto()
                           {
                               Id = org.Id,
                               OrgName = org.OrgName,
                               IsActive = org.IsActive,
                               IsDeleted = org.IsDeleted,
                               CreatedOn = org.CreatedOn,
                               CreatedBy = org.CreatedBy,
                               UpdatedBy = org.UpdatedBy,
                               UpdatedOn = org.UpdatedOn
                           }).Distinct().ToList();

            });

            return userOrg;
        }

        public IEnumerable<OrganizationDto> GetOrgByUserEmail(string email)
        {
            IEnumerable<OrganizationDto> userOrg = Enumerable.Empty<OrganizationDto>();

            UseReaderDataContext(ctx =>
            {
                userOrg = (from org in ctx.Organization.AsNoTracking()
                           join uom in ctx.UserOrganizationMapping.AsNoTracking()
                           on org.Id equals uom.OrgId
                           join u in ctx.User.AsNoTracking()
                           on uom.UserId equals u.Id

                           where
                           u.Email.ToLower() == email.ToLower()
                           && u.IsActive && !u.IsDeleted
                           && org.IsActive && !org.IsDeleted
                           && !uom.IsDeleted

                           select new OrganizationDto()
                           {
                               Id = org.Id,
                               OrgName = org.OrgName,
                               IsActive = org.IsActive,
                               IsDeleted = org.IsDeleted,
                               CreatedOn = org.CreatedOn,
                               CreatedBy = org.CreatedBy,
                               UpdatedBy = org.UpdatedBy,
                               UpdatedOn = org.UpdatedOn
                           }).Distinct().ToList();

            });

            return userOrg;
        }

        public OrganizationDto GetUserOrgByEmailAndOrgId(string email, long orgId)
        {
            OrganizationDto userOrg = null;

            UseReaderDataContext(ctx =>
            {
                userOrg = (from org in ctx.Organization.AsNoTracking()
                           join uom in ctx.UserOrganizationMapping.AsNoTracking()
                           on org.Id equals uom.OrgId
                           join u in ctx.User.AsNoTracking()
                           on uom.UserId equals u.Id

                           where
                           u.Email.ToLower() == email.ToLower()
                           && org.Id == orgId
                           && u.IsActive && !u.IsDeleted
                           && org.IsActive && !org.IsDeleted
                           && !uom.IsDeleted

                           select new OrganizationDto()
                           {
                               Id = org.Id,
                               OrgName = org.OrgName,
                               IsActive = org.IsActive,
                               IsDeleted = org.IsDeleted,
                               CreatedOn = org.CreatedOn,
                               CreatedBy = org.CreatedBy,
                               UpdatedBy = org.UpdatedBy,
                               UpdatedOn = org.UpdatedOn
                           }).FirstOrDefault();

            });

            return userOrg;
        }
    }
}
