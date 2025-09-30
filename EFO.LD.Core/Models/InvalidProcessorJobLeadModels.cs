using EFO.LD.Core.Models.Base;
using System;

namespace EFO.LD.Core.Models.Convertr
{
    public class LeadModel
    {
        public long LeadId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Publisher { get; set; }
        public int PublisherId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PostCode { get; set; }
        public string Advertiser { get; set; }
        public int AdvertiserId { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public string QAFlags { get; set; }
        public string InvalidReasons { get; set; }
    }

    public class ProcessorJobLeadModel
    {
        public long ProcessorJobLeadId { get; set; }
        public DateTime CreatedTs { get; set; }
        public long LeadId { get; set; }
        public long CampaignId { get; set; }
        public string Message { get; set; }
        public int ProcessorJobId { get; set; }
        public string CampaignJobLabel { get; set; }
    }

    public class LeadsListRequestModel : BaseListRequestModel
    {
        public int CampaignId { get; set; }
        public int LeadStatusId { get; set; }
    }

    public class LeadsListResponseModel : BaseResponseModel<ListResponseData<LeadModel>>
    {
    }
}
