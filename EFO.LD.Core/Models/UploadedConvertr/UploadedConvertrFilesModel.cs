using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.UploadedConvertr
{
    public class UploadedConvertrFilesModel : BaseTrackedModel
    {
        public string FileName { get; set; }
        public string Label { get; set; }
        public int Tag { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string Email { get; set; }
        public int UploadedStatus { get; set; }
        public int TotalLeadsCount { get; set; }
        public int SuccessfulLeadsCount { get; set; }
        public string SuccessfulLeadsFileName { get; set; }
        public int FailedLeadsCount { get; set; }
        public string FailedLeadsFileName { get; set; }
        public string UploadedByUser { get; set; }
    }
}
