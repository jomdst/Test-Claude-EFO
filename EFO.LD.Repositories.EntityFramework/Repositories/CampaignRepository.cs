using AutoMapper;
using EFO.LD.Core.Contants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Loaders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public class CampaignRepository : BaseRepository<EFOContext>, ICampaignRepository
    {
        IMapper _mapper;
        private readonly EfoSettings _settings;
        private string _connectionStringReader;
        private string _connectionStringWriter;

        public CampaignRepository(EfoSettings settings)
        {
            this._settings = settings;
            this._connectionStringReader = CryptographyHelper.Decrypt(settings.ConnectionStringReader, DatabaseConstants.ConnectionStringKey);
            this._connectionStringWriter = CryptographyHelper.Decrypt(settings.ConnectionStringWriter, DatabaseConstants.ConnectionStringKey);
            _mapper = AutoMapperLoader.Load();
        }

        public override EFOContext CreateNewReadDataContext()
        {
            return new EFOContext(this._connectionStringReader, _settings.DatabaseMajorVersion,
            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public override EFOContext CreateNewWriteDataContext()
        {
            return new EFOContext(this._connectionStringWriter, _settings.DatabaseMajorVersion,
                            _settings.DatabaseMinorVersion,
                            _settings.DatabaseBuild,
                            _settings.DatabaseMaxRetryCount,
                            _settings.DatabaseMaxRetryDelayInSeconds);
        }

        public CID70251Dto GetCampaignByEmail(string email)
        {
            CID70251Dto campaignDetails = null;

            UseReaderDataContext(ctx =>
            {
                var foundCampaign = ctx.CID70523
                                       .AsNoTracking()
                                       .Where(w => w.Email.ToLower() == email.ToLower())
                                       .FirstOrDefault();

                if (foundCampaign != null)
                {
                    campaignDetails = _mapper.Map<CID70251Dto>(foundCampaign);
                }
            });

            return campaignDetails;
        }

        public bool TableExists(string tableName)
        {
            bool response = false;

            UseReaderDataContext(ctx =>
            {
                string cidTableName = $"cid_{tableName}";

                var conn = ctx.Database.GetDbConnection();
                conn.Open();
                var command = conn.CreateCommand();
                string query = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'email_marketing' AND TABLE_NAME = '" + cidTableName + "'";

                command.CommandText = query;
                command.ExecuteNonQuery();

                var sqlDataReader = command.ExecuteReader();

                if (sqlDataReader.HasRows)
                {
                    while (sqlDataReader.Read())
                    {
                        var sqlData = sqlDataReader["TABLE_NAME"].ToString();

                        if(sqlData == cidTableName)
                        {
                            response = true;
                        }
                    }
                }

                conn.Close();
            });

            return response;
        }

        public Dictionary<string, string> GetContactByCIDAndEmail(string campaignId, string email)
        {
            Dictionary<string, string> response = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            UseReaderDataContext(ctx =>
            {
                string cidTableName = $"cid_{campaignId}";

                var conn = ctx.Database.GetDbConnection();
                conn.Open();
                var command = conn.CreateCommand();

                var leadEmail = this.EmailSpecialCharacter(email);

                string query = $"SELECT * FROM email_marketing.{cidTableName} WHERE email = '" + leadEmail + "' order by id desc limit 1";

                command.CommandText = query;
                command.ExecuteNonQuery();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        //var columns = Enumerable.Range(0, reader.FieldCount)
                        //                        .Select(reader.GetName)
                        //                        .ToList();

                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        foreach (DataRow row in dt.Rows)
                        {
                            foreach (DataColumn column in dt.Columns)
                            {
                                if(response.ContainsKey(column.ToString()))
                                {
                                    Console.WriteLine($"Column name already exist: {column}");
                                }
                                else
                                {
                                    response.Add(column.ColumnName, row[column].ToString());
                                }   
                            }
                        }
                    }
                }

                conn.Close();
            });

            return response;
        }

        private string EmailSpecialCharacter(string email)
        {
            string response = string.Empty;

            if (!string.IsNullOrWhiteSpace(email))
            {

                if (email.Contains("'"))
                {
                    // add backslash if email contains '
                    response = email.Replace("'", @"\'");
                }
                else
                {
                    response = email;
                }
            }

            return response;
        }
    }
}
