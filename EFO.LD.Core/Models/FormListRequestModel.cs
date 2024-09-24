using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class FormListRequestModel : BaseListRequestModel
    {
        public int SiteId { get; set; }
        public int CampaignId { get; set; }
        public int WhitePaperId { get; set; }
        public int LandingPageId { get; set; }
    }
}
