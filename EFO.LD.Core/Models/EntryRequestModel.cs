using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class EntryRequestModel
    {
        public int Site { get; set; }
        public int TimeInSeconds { get; set; }
        public int? CampaignId { get; set; }
    }
}
