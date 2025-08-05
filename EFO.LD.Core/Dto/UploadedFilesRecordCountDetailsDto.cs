using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class UploadedFilesRecordCountDetailsDto
    {
        public int TotalLeadCount { get; set; }
        public int SuccessfullLeadCount { get; set; }
        public int FailedLeadCount { get; set; }
    }
}
