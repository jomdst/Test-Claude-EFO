using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CompanyModel
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Id { get; set; }
        public string TenantId { get; set; }
        public string Type { get; set; }
        public int SiteId { get; set; }
        public int CompanyId { get; set; }
        public int CmsId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyWebsite { get; set; }
        public string CompanyDescription { get; set; }
        public int ParentId { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int? Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
