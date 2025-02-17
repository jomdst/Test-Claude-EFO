using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class AdestraWorkspaceDto : BaseTrackedDto
    {
        public Int64 WorkspaceId { get; set; }
        public string SiteName { get; set; }
        public string WorkspaceName { get; set; }
        public string WorkspaceDescription { get; set; }
        public Int64? OwnerUserId { get; set; }
        public bool? IsActive { get; set; }
    }
}
