using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class FormModel
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Type { get; set; }
        public string TenantId { get; set; }
        public string Id { get; set; }
        public int SiteId { get; set; }
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public int LandingPageId { get; set; }
        public int FormId { get; set; }
        public string FormFields { get; set; }
        public string Url { get; set; }
        public string GSI1PK { get; set; }
        public string Checksum { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public IEnumerable<FormField> FormFieldData { get; set; }
    }
}
