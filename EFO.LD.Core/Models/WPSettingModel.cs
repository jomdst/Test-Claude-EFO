using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class WPSettingModel : BaseTrackedModel
    {
        public int? CampaignId { get; set; }
        public int? EntryPayloadInSeconds { get; set; }
        public bool? STEnabled { get; set; }
        public bool? EGEnabled { get; set; }
        public bool? TTIEnabled { get; set; }
    }
}
