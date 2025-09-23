using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class InvalidLeadsBatchJobLog : BaseTracked
    {
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int LeadCount { get; set; }
        public string Status { get; set; }
    }

    public class InvalidLead : BaseTracked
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
}
