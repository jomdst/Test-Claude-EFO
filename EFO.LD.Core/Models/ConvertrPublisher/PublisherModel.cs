using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ConvertrPublisher
{
    public class UploadFileRequestModel
    {
        public int CreatedByUserId { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string FileName { get; set; }
        public int Tag { get; set; }
        public IFormFile File { get; set; }
    }

    public class PublisherModel
    {
        public int CreatedByUserId { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string FileName { get; set; }
        public int Tag { get; set; }
        //public bool UploadedToConvertr { get; set; }
        //public DateTime? DateFrom { get; set; }
        //public DateTime? DateTo { get; set; }
    }

    public class PublisherResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public dynamic Data { get; set; }
        public string Error { get; set; }
    }
}
