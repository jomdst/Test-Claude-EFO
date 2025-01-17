using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities.Base
{
    public interface ICampaignBaseEntity
    {
        long Id { get; set; }
        string Email { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string Address { get; set; }
        string City { get; set; }
        string Country { get; set; }
        string State { get; set; }
        string PostCode { get; set; }
        //string Province { get; set; }
        string Telephone { get; set; }
        string CompanyName { get; set; }
        string CompanySize { get; set; }
        string CompanyRevenue { get; set; }
        string Industry { get; set; }
        string JobTitle { get; set; }
    }
}
