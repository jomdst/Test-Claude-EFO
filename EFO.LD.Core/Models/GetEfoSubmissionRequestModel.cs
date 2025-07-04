using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Models.Base;

namespace EFO.LD.Core.Models
{
    public class GetEfoSubmissionRequestModel
    {
        public int CampaignId { get; set; }
        public string Email { get; set; }
        public int FormId { get; set; }
    }

    public class GetLeadFileTemplateRequestModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
    }

    public class EfoSubmissionListRequestModel : BaseListRequestModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool? IsProcessed { get; set; }
    }

    public class EfoRecordsListRequestModel : BaseListRequestModel
    {
        public int? CampaignId { get; set; }
        public int FormId { get; set; }
        public bool? IsUploadedToConvertr { get; set; }
        public string Remarks { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

    }

    public class UpdateEfoConvertrUpload
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public string Email { get; set; }
        public bool? IsUploadedToConvertr { get; set; }
        public string Remarks { get; set; }
    }

    public class EfoRecordsByCampaignAndFormIdRequestModel : BaseListRequestModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }

    }
    public class UpdateRecordsByCampaignAndFormIdRequestModel : BaseListRequestModel
    {
        public int CampaignId { get; set; }
        public int FormId { get; set; }
        public int UploadedFormId { get; set; }

    }

}
