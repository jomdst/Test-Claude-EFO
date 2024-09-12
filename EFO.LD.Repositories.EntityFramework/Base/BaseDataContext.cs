using EFO.LD.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Base
{
    public abstract class BaseDataContext : DbContext
    {
        private readonly string _connectionString;

        protected string ConnectionString { get => _connectionString; }

        protected BaseDataContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                //optionsBuilder.UseSqlServer(_connectionString);
                optionsBuilder.UseMySql(_connectionString, new MySqlServerVersion(new Version()),
                opt =>
                {
                    // for external apps that uses BRREDbModel, when optionsBuidler is not yet configured
                    opt.EnableRetryOnFailure(
                            maxRetryCount: ResiliencyConstants.DBRetryCount,
                            maxRetryDelay: TimeSpan.FromSeconds(ResiliencyConstants.DBRetryDelay),
                            errorNumbersToAdd: null);

                });


                optionsBuilder.EnableSensitiveDataLogging();
            }
        }
    }
}
