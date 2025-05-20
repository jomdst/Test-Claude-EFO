using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class AdestraEventDto : BaseTrackedDto
    {
        public long LeadListItemId { get; set; }
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public int LaunchId { get; set; }
        public int ContactId { get; set; }
        public string EventType { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string LinkUrl { get; set; }
    }
}
