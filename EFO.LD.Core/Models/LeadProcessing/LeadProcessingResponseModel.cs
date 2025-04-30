using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EFO.LD.Core.Models.LeadProcessing
{
    public class LeadProcessingResponseModel : BaseResponseModel<LeadProcessingResponseDataModel>
    {
        public LeadProcessingResponseModel()
        {
            Data = new LeadProcessingResponseDataModel();
        }
    }

    public class LeadProcessingResponseDataModel
    {
        public LeadProcessingModel Items { get; set; }
        public bool Success { get; set; } = true;
    }
}
