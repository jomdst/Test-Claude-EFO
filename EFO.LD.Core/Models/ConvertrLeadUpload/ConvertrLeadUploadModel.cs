using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ConvertrLeadUpload
{
    public class ConvertrLeadUploadModel
    {
        public string Email { get; set; }
        public int Tag { get; set; }
        public int CreatedByUserId { get; set; }
        public Int64 UploadedConvertrFileId { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public EFOSubmissionModel ExtractedLead { get; set; }
        public string CustomLead { get; set; }
        public string UploadedByEmail { get; set; }

    }
}
