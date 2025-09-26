using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class InvalidLeadsBatchJobLogDto : BaseTrackedDto
    {
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedTsStart { get; set; }
        public DateTime CreatedTsEnd { get; set; }
        public int LeadCount { get; set; }
        public string Status { get; set; }
    }

    public class InvalidLeadDto : BaseTrackedDto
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

    public class InvalidProcessorJobLeadDto : BaseTrackedDto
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
