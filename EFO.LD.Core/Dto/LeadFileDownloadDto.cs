using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class LeadFileDownloadDto
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Id { get; set; }
        public string Label { get; set; }
        public string GSI1PK { get; set; }
        public string GSI2PK { get; set; }
        public string TenantId { get; set; }
        public short Status { get; set; }
        public int CampaignId { get; set; }      
        public int FormId { get; set; }      
        public string FileName { get; set; }
        public string DateRange { get; set; }
        public string S3Filename { get; set; }
        public string CreatedBy { get; set; }  
        public string Extension { get; set; }
        public string ContentType { get; set; }
        public DateTime CreatedOn { get; set; }       
        public DateTime UpdatedOn { get; set; }      
    }
}
