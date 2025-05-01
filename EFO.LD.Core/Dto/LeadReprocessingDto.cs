using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class LeadReprocessingDto : BaseTrackedDto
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
