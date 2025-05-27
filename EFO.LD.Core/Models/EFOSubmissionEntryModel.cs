using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class EFOSubmissionEntryModel
    {
        public int WorkspaceId { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string Email { get; set; }
    }
}
