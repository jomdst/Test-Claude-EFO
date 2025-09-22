using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class LeadAutoUpload : BaseTracked
    {
        public int? FormId { get; set; }
        public int CampaignId { get; set; }
        /// <summary>
        /// CRON expression for scheduling the upload
        /// </summary>
        public string CronSchedule { get; set; }
        public bool Active { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        public int? TotalOrder { get; set; }
        public string PublishedBy { get; set; }
        public int? CampaignDomainLimit { get; set; }

        public ICollection<LeadAutoUploadRecords> LeadAutoUploadRecords { get; set; } = [];
    }

    public class LeadAutoUploadRecords : BaseTracked
    {
        public Int64? LeadAutoUploadId { get; set; }
        public LeadAutoUpload LeadAutoUpload { get; set; }

        /// <summary>
        /// can be "1- Activate", "2- Deactivate", "3 - publish run","4-Init"
        /// </summary>
        public ushort Action { get; set; }
       
        public bool Result { get; set; }
        public string Remarks { get; set; }

        public int LeadsInQueue { get; set; }
        public int Valid { get; set; }
        public int Invalid { get; set; }
        public int TotalPublished { get; set; }
        public int TotalOrder { get; set; }
        public string UpdatedByUser { get; set; }
    }
}
