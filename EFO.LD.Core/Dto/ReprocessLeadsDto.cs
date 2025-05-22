using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class ReprocessLeadsDto : BaseTrackedDto
    {
        public Int64 LeadsListHeaderId { get; set; }
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public int TableId { get; set; }
        public int ListId { get; set; }
        public string ListName { get; set; }
        public int ListCount { get; set; }
    }
}
