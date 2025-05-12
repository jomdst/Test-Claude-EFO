using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class WPSettingDto : BaseTrackedDto
    {
        public int? CampaignId { get; set; }
        public int? EntryPayloadInSeconds { get; set; }
        public bool? STEnabled { get; set; }
        public bool? EGEnabled { get; set; }
        public bool? TTIEnabled { get; set; }
        public bool? IsConvertrEnabled { get; set; }
        public bool? IsReprocessedEnabled { get; set; }
        public int? ReprocessedFetchSize { get; set; }
        public int? ReprocessedMaxSize { get; set; }
        public int? ApproximateReceiveCount { get; set; }
    }
}
