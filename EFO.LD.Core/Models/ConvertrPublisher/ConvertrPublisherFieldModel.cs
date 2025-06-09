using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ConvertrPublisher
{
    public  class ConvertrPublisherFieldModel : BaseTrackedModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string FormName { get; set; }
        public string FormFields { get; set; }
    }
}
