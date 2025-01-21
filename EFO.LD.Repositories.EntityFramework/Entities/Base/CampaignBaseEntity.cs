using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities.Base
{
    public abstract class CampaignBaseEntity : ICampaignBaseEntity
    {
        public long Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string PostCode { get; set; }
        //public string Province { get; set; }
        public string Telephone { get; set; }
        public string CompanyName { get; set; }
        public string CompanySize { get; set; }
        public string CompanyRevenue { get; set; }
        public string Industry { get; set; }
        public string JobTitle { get; set; }
    }
}
