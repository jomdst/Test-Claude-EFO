using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Contact
{
    public class CampaignContactResponseModel
    {
        public CID70523Model Contact { get; set; }
    }

    public class CIDContactResponseModel
    {
        public Dictionary<string, string> Contact { get; set; }
    }
}
