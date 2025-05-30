using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraEventPublishModel
    {
        public long LeadsListItemId { get; set; }
        public int ContactId { get; set; }
        public string Email { get; set; }
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public int LaunchId { get; set; }
    }
}
