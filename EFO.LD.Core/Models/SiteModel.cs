using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class SiteModel
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public int SiteId { get; set; }
        public string SiteName { get; set; }
        public string BaseApiUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public int Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
