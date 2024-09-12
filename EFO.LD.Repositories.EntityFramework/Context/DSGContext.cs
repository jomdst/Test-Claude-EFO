using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Data;

namespace EFO.LD.Repositories.EntityFramework
{
    public class DSGContext : BaseDataContext
    {
        private readonly string _connectionString;
        private readonly int _databaseMajorVersion;
        private readonly int _databaseMinorVersion;
        private readonly int _databaseBuild;
        private readonly int _databaseMaxRetryCount;
        private readonly int _databaseMaxRetryDelayInSeconds;

        public DSGContext(string connectionString,
            int databaseMajorVersion,
            int databaseMinorVersion,
            int databaseBuild,
            int databaseMaxRetryCount,
            int databaseMaxRetryDelayInSeconds) : base(connectionString)
        {
            _connectionString = connectionString;
            _databaseMajorVersion = databaseMajorVersion;
            _databaseMinorVersion = databaseMinorVersion;
            _databaseBuild = databaseBuild;
            _databaseMaxRetryCount = databaseMaxRetryCount;
            _databaseMaxRetryDelayInSeconds = databaseMaxRetryDelayInSeconds;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseMySql(_connectionString, new MySqlServerVersion(new Version(_databaseMajorVersion, _databaseMinorVersion, _databaseBuild)),
                options =>
                {
                    options
                        .EnableRetryOnFailure(
                            maxRetryCount: _databaseMaxRetryCount,
                            maxRetryDelay: TimeSpan.FromSeconds(_databaseMaxRetryDelayInSeconds),
                            errorNumbersToAdd: null);
                });

        }

        public DbSet<User> User { get; set; }
        public DbSet<Group> Group { get; set; }
        public DbSet<UserGroupMapping> UserGroupMapping { get; set; }
        public DbSet<Organization> Organization { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<Permission> Permission { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<GroupRoleMapping> GroupRoleMapping { get; set; }
        public DbSet<RolePermissionMapping> RolePermissionMapping { get; set; }
        public DbSet<UserOrganizationMapping> UserOrganizationMapping { get; set; }
        public DbSet<SAI_User> SAI_User { get; set; }
        public DbSet<SAI_SiteUrl> SAI_SiteUrl { get; set; }
        public DbSet<SAI_Product> SAI_Product { get; set; }
        public DbSet<SAI_MemberPressMembership> SAI_MemberPressMembership { get; set; }
        public DbSet<SAI_MemberPressMember> SAI_MemberPressMember { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserMap());
            modelBuilder.ApplyConfiguration(new GroupMap());
            modelBuilder.ApplyConfiguration(new UserGroupMappingMap());
            modelBuilder.ApplyConfiguration(new OrganizationMap());
            modelBuilder.ApplyConfiguration(new RoleMap());
            modelBuilder.ApplyConfiguration(new PermissionMap());
            modelBuilder.ApplyConfiguration(new ProductMap());
            modelBuilder.ApplyConfiguration(new GroupRoleMappingMap());
            modelBuilder.ApplyConfiguration(new RolePermissionMappingMap());
            modelBuilder.ApplyConfiguration(new UserOrganizationMappingMap());
            modelBuilder.ApplyConfiguration(new SAI_UserMap());
            modelBuilder.ApplyConfiguration(new SAI_SiteUrlMap());
            modelBuilder.ApplyConfiguration(new SAI_ProductMap());
            modelBuilder.ApplyConfiguration(new SAI_MemberPressMembershipMap());
            modelBuilder.ApplyConfiguration(new SAI_MemberPressMemberMap());
        }
    }
}
