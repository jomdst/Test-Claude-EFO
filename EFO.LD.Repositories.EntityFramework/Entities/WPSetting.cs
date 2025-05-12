using EFO.LD.Repositories.EntityFramework.Entities.Base;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class WPSetting : BaseTracked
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
