using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class UploadedConvertrFileRecords : BaseTracked
    {
        public Int64 UploadedConvertrFileId { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string Email { get; set; }
        public string JsonResult { get; set; }
        public int RecordStatus { get; set; }
        public string Remarks { get; set; }
        public string UploadedByEmail { get; set; }
    }
}
