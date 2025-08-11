using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ReprocessLeads
{
    public class ReprocessLeadsRequestModel
    {
        public int ListId { get; set; }
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public string ListName { get; set; }
    }
}
