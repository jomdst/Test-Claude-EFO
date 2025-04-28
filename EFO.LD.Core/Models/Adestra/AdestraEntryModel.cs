using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraEntryModel
    {
        public string Email { get; set; }
        public int ContactId { get; set; }
        public int LaunchId { get; set; }
        public string LinkUrl { get; set; }
        public int WorkspaceId { get; set; }
        public string WordpressEndpoint { get; set; }
    }
}
