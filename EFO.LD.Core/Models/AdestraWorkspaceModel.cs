using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class AdestraWorkspaceModel : BaseTrackedModel
    {
        public int WorkspaceId { get; set; }
        public string SiteName { get; set; }
        public string WorkspaceName { get; set; }
        public string WorkspaceDescription { get; set; }
        public int? OwnerUserId { get; set; }
        public bool? IsActive { get; set; }
    }
}
