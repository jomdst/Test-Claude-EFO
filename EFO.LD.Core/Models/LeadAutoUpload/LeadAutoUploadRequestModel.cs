using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.ConvertrLeadUpload;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LeadAutoUploadRequestModel
    {
        public LeadAutoUploadDto LeadAutoUploadInfo { get; set; }
        public ConvertrLeadUploadModel ConvertrLeadUpload { get; set; }
        public LeadAutoUploadActions Action { get; set; }
    }
}
