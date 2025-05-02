using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LeadReprocessingModel : BaseTrackedModel
    {
        public string Email { get; set; }
        public int? CampaignId { get; set; }
        public int? FormId { get; set; }
        public string Cq1Response { get; set; }
        public string Cq2Response { get; set; }
        public string FilePath { get; set; }
        public bool? IsWordpressRecord { get; set; }
        public bool? IsReprocessed { get; set; }
        public DateTime? PublisherCreatedDate { get; set; }
        public string LinkUrl { get; set; }
    }
}
