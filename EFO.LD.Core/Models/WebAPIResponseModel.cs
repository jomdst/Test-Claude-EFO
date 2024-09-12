using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Models
{
    public class WebAPIResponseModel<T>
    {
        //public List<WhitePaperResult> Result { get; set; } = new List<WhitePaperResult>();
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public T Content { get; set; }

    }

    public class WhitePaperResult
    {
        public string WhitePaperLandingPageId { get; set; }
        public string ExtractStatus { get; set; }
        public string PostStatus { get; set; }
        public string Result { get; set; }
        public string LandingPagePostStatus { get; set; }
        public string LandingPageResult { get; set; }
    }

    public class WhitePaperDownloadResponseModel
    {
        public string Url { get; set; }
        public string Filename { get; set; }
    }
}
