using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ConvertrPublisher
{
    public class PublisherModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string FileName { get; set; }
        public int Tag { get; set; }
        public bool UploadedToConvertr { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }

    public class PublisherResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public dynamic Data { get; set; }
    }
}
