using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LeadFileRequestModel
    {
        public Guid Id { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public string UserId { get; set; }
    }
}
