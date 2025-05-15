using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public  class ProcessLeadsListModel
    {
        public long LeadsListHeaderId { get; set; }
        public int TableId { get; set; }
        public int ListId { get; set; }
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public string ListName { get; set; }
        public int ListCount { get; set; }
        public bool IsReprocessed { get; set; }
    }
}
