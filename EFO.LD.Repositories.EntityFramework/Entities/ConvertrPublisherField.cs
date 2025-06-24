using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class ConvertrPublisherField : BaseTracked
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string FormName { get; set; }
        public string FormFields { get; set; }
    }
}
