using EFO.LD.Core.Dto;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.LeadFile
{
    public class LeadFileListResponseModel : BaseResponseModel<ListResponseData<LeadFileDownloadDto>>
    {
        public string LastPaginationToken { get; set; }
    }
}

