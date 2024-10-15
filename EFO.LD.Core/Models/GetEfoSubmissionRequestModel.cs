using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class GetEfoSubmissionRequestModel
    {
        public int CampaignId { get; set; }
        public string Email { get; set; }
        public int FormId { get; set; }
        public bool? IsDeserialized { get; set; }
    }

    public class GetLeadFileTemplateRequestModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public bool? IsDeserialized { get; set; }
    }
}
