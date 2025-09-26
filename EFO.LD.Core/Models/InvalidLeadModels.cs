using EFO.LD.Core.Models.Base;
using System;

namespace EFO.LD.Core.Models
{
    public class InvalidLeadsBatchJobLogModel : BaseTrackedModel
    {
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedTsStart { get; set; }
        public DateTime CreatedTsEnd { get; set; }
        public int LeadCount { get; set; }
        public string Status { get; set; }
    }

    public class InvalidLeadModel : BaseTrackedModel
    {
        public long LeadId { get; set; }
        public DateTime LeadCreatedAt { get; set; }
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
        public long InvalidLeadsBatchJobLogId { get; set; }
        public int Version { get; set; }
        public int CurrentVersion { get; set; }
    }

    public class InvalidProcessorJobLeadModel : BaseTrackedModel
    {
        public long ProcessorJobLeadId { get; set; }
        public DateTime CreatedTs { get; set; }
        public long LeadId { get; set; }
        public long CampaignId { get; set; }
        public string Message { get; set; }
        public int ProcessorJobId { get; set; }
        public string CampaignJobLabel { get; set; }
        public long InvalidLeadsBatchJobLogId { get; set; }
    }
}
