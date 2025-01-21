using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface ICampaignRepository : IBaseRepository<EFOContext>
    {
        CID70251Dto GetCampaignByEmail(string email);
        bool TableExists(string tableName);
        Dictionary<string, string> GetContactByCIDAndEmail(string campaignId, string email);
    }
}
