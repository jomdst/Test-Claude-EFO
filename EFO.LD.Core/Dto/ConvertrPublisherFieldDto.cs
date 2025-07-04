using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class ConvertrPublisherFieldDto : BaseTrackedDto
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string FormName { get; set; }
        public string FormFields { get; set; }
    }
}
