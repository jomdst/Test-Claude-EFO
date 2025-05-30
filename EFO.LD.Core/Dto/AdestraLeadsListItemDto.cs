using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class AdestraLeadsListItemDto : BaseTrackedDto
    {
        public Int64 LeadsListHeaderId { get; set; }
        public int ListId { get; set; }
        public int ContactId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public int LaunchId { get; set; }
    }
}
