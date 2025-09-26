using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Repositories.EntityFramework.Mappings;
using Microsoft.EntityFrameworkCore;
using System;

namespace EFO.LD.Repositories.EntityFramework
{
    public class EFOContext : BaseDataContext
    {
        private readonly string _connectionString;
        private readonly int _databaseMajorVersion;
        private readonly int _databaseMinorVersion;
        private readonly int _databaseBuild;
        private readonly int _databaseMaxRetryCount;
        private readonly int _databaseMaxRetryDelayInSeconds;

        public EFOContext(string connectionString,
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

        public DbSet<CID70523> CID70523 { get; set; }
        public DbSet<AdestraConfiguration> AdestraConfiguration { get; set; }
        public DbSet<AdestraWorkspace> AdestraWorkspace { get; set; }
        public DbSet<WPSetting> WPSetting { get; set; }
        public DbSet<LeadReprocessing> LeadReprocessing { get; set; }
        public DbSet<AdestraLeadsListHeader> AdestraLeadsListHeader { get; set; }
        public DbSet<AdestraList> AdestraList { get; set; }
        public DbSet<AdestraLeadsListItem> AdestraLeadsListItem { get; set; }
        public DbSet<AdestraEvent> AdestraEvents { get; set; }
        public DbSet<LeadsListCrawler> LeadsListCrawler { get; set; }
        public DbSet<ReprocessLeads> ReprocessLeads { get; set; }
        public DbSet<Whitepaper> Whitepapers { get; set; }
        public DbSet<ConvertrPublisherField> ConvertrPublisherField { get; set; }
        public DbSet<UploadedConvertrFiles> UploadedConvertrFiles { get; set; }
        public DbSet<UploadedConvertrFileRecords> UploadedConvertrFileRecords { get; set; }
        public DbSet<LeadDownloadDetails> LeadDownloadDetails { get; set; }
        public DbSet<User> User { get; set; } 
		public DbSet<LeadAutoUploadRecords> LeadAutoUploadRecords { get; set; }
        public DbSet<LeadAutoUpload> LeadAutoUpload { get; set; }
        
        public DbSet<InvalidLeadsBatchJobLog> InvalidLeadsBatchJobLogs { get; set; }
        public DbSet<InvalidLead> InvalidLeads { get; set; }
        public DbSet<InvalidProcessorJobLead> InvalidProcessorJobLeads { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CID70523Map());
            modelBuilder.ApplyConfiguration(new AdestraConfigurationMap());
            modelBuilder.ApplyConfiguration(new AdestraWorkspaceMap());
            modelBuilder.ApplyConfiguration(new WPSettingMap());
            modelBuilder.ApplyConfiguration(new LeadReprocessingMap());
            modelBuilder.ApplyConfiguration(new AdestraLeadsListHeaderMap());
            modelBuilder.ApplyConfiguration(new AdestraListMap());
            modelBuilder.ApplyConfiguration(new AdestraLeadsListItemMap());
            modelBuilder.ApplyConfiguration(new AdestraEventMap());
            modelBuilder.ApplyConfiguration(new LeadsListCrawlerMap());
            modelBuilder.ApplyConfiguration(new ReprocessLeadsMap());
            modelBuilder.ApplyConfiguration(new WhitepaperMap());
            modelBuilder.ApplyConfiguration(new ConvertrPublisherFieldMap());
            modelBuilder.ApplyConfiguration(new UploadedConvertrFilesMap());
            modelBuilder.ApplyConfiguration(new UploadedConvertrFileRecordsMap());
            modelBuilder.ApplyConfiguration(new LeadDownloadDetailsMap());
            modelBuilder.ApplyConfiguration(new UserMap());
			modelBuilder.ApplyConfiguration(new LeadAutoUploadMap());
            modelBuilder.ApplyConfiguration(new LeadAutoUploadRecordsMap());
            modelBuilder.ApplyConfiguration(new InvalidLeadsBatchJobLogMap());
            modelBuilder.ApplyConfiguration(new InvalidLeadMap());
            modelBuilder.ApplyConfiguration(new InvalidProcessorJobLeadMap());
        }
    }
}
