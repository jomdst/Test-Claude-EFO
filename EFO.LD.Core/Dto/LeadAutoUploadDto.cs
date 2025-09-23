using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class LeadAutoUploadDto : BaseTrackedDto
    {      
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public int FormId { get; set; }
        public string CronSchedule { get; set; }
        public bool? Active { get; set; }
        public DateTime? CampaignStartDate { get; set; }
        public DateTime? CampaignEndDate { get; set; }
        public int TotalOrder { get; set; }
        public int TotalPublished { get; set; }
        public int LeadsInQueue { get; set; }
        public int Valid { get; set; }
        public int InValid { get; set; }
        public int Failed { get; set; }
        public int CampaignDomainLimit { get; set; }
        public string PublishedBy { get; set; }
        public DateTime? PublisheStart { get; set; }
        public DateTime? PublisheEnd { get; set; }
        public List<LeadAutoUploadRecordsDto> LeadAutoUploadRecords { get; set; }


        public HashSet<string> ModifiedProperties { get; } = new();
        public void SetProperty<T>(string propertyName, T value)
        {
            var property = GetType().GetProperty(propertyName);
            if (property != null)
            {
                property.SetValue(this, value);
                ModifiedProperties.Add(propertyName);
            }
        }
    }

    public class LeadAutoUploadRecordsDto : BaseTrackedDto
    {
        public Int64 LeadAutoUploadId { get; set; }
        public LeadAutoUploadDto LeadAutoUploadDto { get; set; }
        public ushort Action { get; set; }
        public bool Result { get; set; }
        public string Remarks { get; set; }
        public int LeadsInQueue { get; set; }
        public int Valid { get; set; }
        public int InValid { get; set; }
        public int TotalPublished { get; set; }
        public int TotalOrder { get; set; }
        public int CampaignDomainLimit { get; set; }
        public string UpdatedByUser { get; set; }
    }
}
