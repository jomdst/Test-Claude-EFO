using EFO.LD.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LeadFileResponseModel
    {
       public List<FileInfoModel> LeadFileList { get; set; }        
        public string Username { get; set; }
    }

    public class FileInfoModel
    {
        public string Id { get; set; }
        public string Label { get; set; }
        public string FileName { get; set; }
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public DateTime DateInitiated { get; set; }
        public string Extension { get; set; }
        public string ContentType { get; set; }
        /// <summary>
        /// 0 - initiated , 1 - processing, 2 - complete
        /// </summary>
        public LeadFileEnum Status { get; set; }
    }
}
