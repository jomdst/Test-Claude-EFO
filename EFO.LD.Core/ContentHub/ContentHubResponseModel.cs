using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.ContentHub
{
    public class GetCampaignSyncLogsResponseModel : BaseResponseModel<ListResponseData<CampaignSyncLogDto>>
    {
        public string LastPaginationToken { get; set; }
    }

    public class GetWhitePaperSyncLogSummaryResponseModel : BaseResponseModel<ListResponseData<WhitePaperSyncLogSummaryDto>>
    {
        public string LastPaginationToken { get; set; }
    }

    public class GetWhitePapersResponseModel : BaseResponseModel<ListResponseData<WhitePaperListingModel>>
    {
    }

    public class GetCompaniesResponseModel: BaseResponseModel<ListResponseData<Company>>
    {
    }

    public class GetCampaignResponseModel : BaseResponseModel<ListResponseData<Campaign>>
    {
    }

    public class GetFormsResponseModel : BaseResponseModel<ListResponseData<FormDto>>
    {
        public string LastPaginationToken { get; set; }
    }
}
