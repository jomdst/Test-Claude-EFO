using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Repositories.EntityFramework.Entities.Base;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class AdestraEvent : BaseTracked
    {
        public long LeadListItemId {get;set;}
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public int LaunchId { get; set; }
        public int ContactId { get; set; }
        public string EventType { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string LinkUrl { get; set; }
    }
}
