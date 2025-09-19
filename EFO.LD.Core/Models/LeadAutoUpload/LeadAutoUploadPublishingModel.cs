using EFO.LD.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.LeadAutoUpload
{
    public class LeadAutoUploadPublishingModel
    {
        public LeadAutoUploadActions Actions { get; set; }
        public int CampaignId { get; set; }
        public string Email { get; set; }
        public int FormId { get; set; }
        public string PublishedBy { get; set; }
        public bool Success { get; set; }
        public string Remarks { get; set; }
    }

    public class LeadAutoUploadCheckerModel
    {
        public bool Check { get; set; }
    }
}
