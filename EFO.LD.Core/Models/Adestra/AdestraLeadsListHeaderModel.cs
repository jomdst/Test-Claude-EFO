using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraLeadsListHeaderModel : BaseTrackedModel
    {
        public int TableId { get; set; }
        public int ListId { get; set; }
        public string ListName { get; set; }
        public string ListDescription { get; set; }
        public int? ListCount { get; set; }
        public string ListType { get; set; }
        public string ExpiryPeriod { get; set; }
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public int? OwnerUserId { get; set; }
    }
}
