using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.AutoUploadMockData
{
    public class AutoUploadMockDataRequestModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public IFormFile File { get; set; }
    }
}
