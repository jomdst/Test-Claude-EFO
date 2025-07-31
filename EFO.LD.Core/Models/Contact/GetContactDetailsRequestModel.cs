using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Contact
{
    public class GetContactDetailsRequestModel
    {
        public string Email { get; set; }
        public string IPAddress { get; set; }
        public DateTime? DownloadedDate { get;set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string AssetDownload { get; set; }
        public string Url { get; set; }
    }
}
