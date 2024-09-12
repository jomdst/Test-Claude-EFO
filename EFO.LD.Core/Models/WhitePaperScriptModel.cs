using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class WhitePaperScriptModel
    {
        public int LandingPageId { get; set; }
        public int CampaignId { get; set; }
        public string? ScriptName { get; set; }
        public bool Revert { get; set; }
        public string AuthToken { get; set; }
        public string BatchId{ get; set; }      
    }
}
