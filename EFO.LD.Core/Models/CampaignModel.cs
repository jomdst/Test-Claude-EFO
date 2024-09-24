using System;
using System.Collections.Generic;

namespace EFO.LD.Core.Models
{
    public class CampaignModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Status { get; set; }
        public DateTime EndDate { get; set; }
        public List<int> Sites { get; set; } = new List<int>();
        public List<int> WhitePaperIds { get; set;} = new List<int>();
        public string BatchId { get; set; }
        public string WpStatusQuery { get; set; } = string.Empty;
        public string ScriptName { get; set; }
        public string AccessToken { get; set; }
        /// <summary>
        /// UTC date epoch time
        /// </summary>
        public long ExpiresIn { get; set; }

        /// <summary>
        /// the user initiated sync.
        /// </summary>
        public string UserName { get; set; } 
    }
}
